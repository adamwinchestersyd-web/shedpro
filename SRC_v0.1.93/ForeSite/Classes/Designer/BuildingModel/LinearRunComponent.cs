using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Resolv.Extensions.System.NumberSystems;

namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types

    public struct LinearRunInfo
    {
        public LinearRunInfo(LinearRunComponent component, int runIdx) 
            : this()
        {
            this.Component = component;
            this.RunIdx = runIdx;
        }

        public string RunDetailsFormatted
        {
            get { return this.Component.GetRunDetailsFormatted(this.RunIdx); }
        }

        public string RunLengthFormatted
        {
            get { return this.Component.GetRunLengthFormatted(this.RunIdx); }
        }

        public ModelSpan RunCoordinates
        {
            get { return this.Component.GetRunCoordinates(this.RunIdx, 1.0, allowUnbounded: false); }
        }

        public LinearRunComponent Component { get; private set; }

        public int RunIdx { get; private set; }

        public string RunId { get { return this.Component.GetRunId(this.RunIdx, includeLineLabel: true, includePrefix: true); } }

        public bool IsFixedFraming
        {
            get
            {
                bool? value;
                if (this.Component.RunsIsFixedFramingOverride.TryGetValueAs<bool?>(this.RunIdx.ToString(), out value))
                {
                    if (value.HasValue)
                    {
                        return value.Value;
                    }
                }

                return this.Component.IsFixedFraming;
            }
        }

        public Part Material
        {
            get
            {
                Part value;
                if (this.Component.RunsMaterialOverride.TryGetValueAs<Part>(this.RunIdx.ToString(), out value))
                {
                    if (value != null)
                    {
                        return value;
                    }
                }

                return this.Component.Material;
            }
        }
    }


    #endregion


    public abstract class LinearRunComponent : DimensionedComponent
    {
        #region Constants

        private const string C_PROPNAME_PreviousItem = "LinearRunComponent.PreviousItem";
        private const string C_PROPNAME_NextItem = "LinearRunComponent.NextItem";

        private const string C_PROPNAME_Index = "LinearRunComponent.Index";
        private const string C_PROPNAME_PositionCenterOffset = "LinearRunComponent.PositionCenterOffset";
        private const string C_PROPNAME_Runs = "LinearRunComponent.Runs";

        private const string C_PROPNAME_RunsMaterialOverride = "LinearRunComponent.RunsMaterialOverride";
        private const string C_PROPNAME_RunsIsFixedFramingOverride = "LinearRunComponent.RunsIsFixedFramingOverride";
        private const string C_PROPNAME_RunsAdditionalInformation = "LinearRunComponent.RunsAdditionalInformation";

        private const string C_PROPNAME_PositionCenterCoordinate = "LinearRunComponent.PositionCenterCoordinate";
        private const string C_CLRPROPNAME_PositionCenterCoordinate = "PositionCenterCoordinate";

        protected const string C_PROPNAME_IsFixedFraming = "LinearRunComponent.IsFixedFraming";

        private const string C_PROPNAME_Material = "LinearRunComponent.Material";
        

        #endregion


        #region Static Helper Methods


        public static Dictionary<ModelSpan, List<LinearRunInfo>> GetParallelRuns(IEnumerable<LinearRunComponent> components)
        {
            Dictionary<ModelSpan, List<LinearRunInfo>> result = new Dictionary<ModelSpan, List<LinearRunInfo>>();

            foreach (LinearRunComponent component in components)
            {
                for (int runIdx = 0; runIdx < component.Runs.Count; runIdx++)
                {
                    ModelSpan runSpan = component.GetRunCoordinates(runIdx, 1.0, allowUnbounded:false);
                    if (runSpan.IsEmpty)
                        continue;

                    List<LinearRunInfo> groupedRuns;
                    if (!result.TryGetValue(runSpan, out groupedRuns))
                    {
                        groupedRuns = new List<LinearRunInfo>();
                        result.Add(runSpan, groupedRuns);
                    }

                    groupedRuns.Add(new LinearRunInfo(component, runIdx));
                }
            }

            return result;
        }


        /// <summary>
        /// Returns lists of parallel runs, sorted in order along the components' axis.
        /// </summary>
        /// <param name="components"></param>
        /// <returns></returns>
        public static List<LinearRunInfo>[] GetParallelRunsByOrder(IEnumerable<LinearRunComponent> components)
        {
            Dictionary<ModelSpan, List<LinearRunInfo>> groupedRuns;
            return GetParallelRunsByOrder(components, out groupedRuns);
        }



        /// <summary>
        /// Returns lists of parallel runs, sorted in order along the components' axis.
        /// </summary>
        /// <param name="components"></param>
        /// <returns></returns>
        public static List<LinearRunInfo>[] GetParallelRunsByOrder(IEnumerable<LinearRunComponent> components, out Dictionary<ModelSpan, List<LinearRunInfo>> groupedRuns)
        {
            // STEP 1: Group runs into dictionary
                groupedRuns = GetParallelRuns(components);

            // STEP 2: Sort keys
                List<ModelSpan> keys = new List<ModelSpan>(groupedRuns.Keys);
                keys.Sort();

            // STEP 3: Get keys in order
                List<LinearRunInfo>[] result = new List<LinearRunInfo>[keys.Count];
                for (int index = 0; index < keys.Count; index++)
                {
                    result[index] = groupedRuns[keys[index]];
                }

            return result;
        }


        /// <summary>
        /// Calculates minimum structural laps required for a list of join candidates, based on a 
        /// fraction of the distance between join candidates.
        /// </summary>
        /// <param name="joinCandidates"></param>
        /// <param name="overlapSpanFraction"></param>
        /// <param name="minOverlap"></param>
        /// <param name="maxOverlap"></param>
        /// <returns></returns>
        public static IList<double> GetJoinCandidatesOverlaps(IList<NumericBounds> joinCandidates, double overlapSpanFraction, double minOverlap, double maxOverlap = double.MaxValue)
        {
            // STEP 1: ABORT if nothing to do
            if (joinCandidates == null)
            {
                return null;
            }

            // STEP 2: Calculate minimum required overlap for each join candidate 
            //         (based on distance to neighbouring join candidates)
            double[] result = new double[joinCandidates.Count];
            for (int i = 0; i < joinCandidates.Count; i++)
            {
                double overlap1 = minOverlap;
                double overlap2 = minOverlap;

                // Establish span "below" current join candidate & min overlap
                if (i < (joinCandidates.Count - 1))
                {
                    overlap2 = Math.Max(
                        (joinCandidates[i + 1].LowerValue - joinCandidates[i].UpperValue) * overlapSpanFraction, 
                        minOverlap
                    );
                }

                // Establish span "above" current join candidate & min overlap
                if (i > 0)
                {
                    overlap1 = Math.Max(
                        (joinCandidates[i].LowerValue - joinCandidates[i - 1].UpperValue) * overlapSpanFraction,
                        minOverlap
                    );
                }

                // APPEND: Larger of the two minimum overlaps
                result[i] = Math.Min(Math.Max(overlap1, overlap2), maxOverlap);
            }

            return result;
        }


        /// <summary>
        /// Gets the quantity and length of equal-length members required to cover the 
        /// specified span, ensuring no member is over a certain length, and that a 
        /// minimum overlap is ensured between each member.
        /// </summary>
        /// <param name="overallLength"></param>
        /// <param name="maxMemberLength"></param>
        /// <param name="overlap"></param>
        /// <param name="resultQuantity"></param>
        /// <param name="resultLength"></param>
        /// <returns></returns>
        public static void GetRunsLengthsDistributed(double overallLength, double maxMemberLength, double overlap, out int resultQuantity, out double resultLength)
        {
            // STEP 1: Determine whether multiple runs are required and RETURN overall 
            //         length x 1 if the overall length can be achieved in a single run
                if (overallLength <= maxMemberLength)
                {
                    resultQuantity = 1;
                    resultLength = overallLength;
                    return;
                }

            // STEP 2: Determine maximum member length (taking into account overlaps required)
                double maxMemberLengthEffective = maxMemberLength - overlap;        // subtract full overlap from 

                // 2a) Determine number of runs
                resultQuantity = (int)Math.Ceiling(overallLength / maxMemberLengthEffective);

                // 2b) Determine run lengths, calculated to produce even length members, allowing for the fact 
                //     that the two end members will only have an overlap at one end (whereas intermediate members will overlap at two ends).
                resultLength = Math.Ceiling(
                    (overallLength + (overlap * (resultQuantity - 1))) // Increase overall length by the number of overlaps (one less than number of members)
                    / resultQuantity        // divide extended length into even members
                );
        }

        /// <summary>
        /// Generates a set of runs that are an equal length, ensuring that no runs are over 
        /// a specified maximum member length and that all runs are the same length.
        /// </summary>
        /// <param name="overallSpan"></param>
        /// <param name="maxMemberLength"></param>
        /// <param name="overlap"></param>
        /// <param name="spanCuttingTolerance">Specifies a length to be added to the overall span prior to runs being calculated</param>
        /// <returns></returns>
        public static List<NumericRange> GetRunsDistributed(NumericBounds overallSpan, double maxMemberLength, double overlap = 0.0, double spanCuttingTolerance = 0.0)
        {
            // STEP 1: Validate overall Span
                if (!overallSpan.IsFiniteRange)
                {
                    throw new ArgumentException("Overall Span must be a finite range");
                }

                if (overallSpan.IsZeroRange)
                {
                    return new List<NumericRange>(0);
                }

            // STEP 2: Adjust overall span to allow for cutting tolerance
                if (!spanCuttingTolerance.IsEqualToModelDimension(0.0))
                {
                    overallSpan = overallSpan.Grow(spanCuttingTolerance);
                }

            // STEP 3: Get runs quantity and individual length
                double runLength;
                int runsQuantity;
                GetRunsLengthsDistributed(overallSpan.Range, maxMemberLength, overlap, out runsQuantity, out runLength);

            // STEP 4: Iterate over the overall span, creating run spans
                List<NumericRange> result = new List<NumericRange>(runsQuantity);
                double lowerPoint = overallSpan.LowerValue;
                for (int i = 0; i < runsQuantity; i++)
                {
                    result.Add(new NumericRange(ComparisonOperator.GTE, lowerPoint, ComparisonOperator.LTE, lowerPoint + runLength));
                    lowerPoint += runLength - overlap;
                }

            return result;
        }


        public static List<NumericRange> GetRunsDistributed(IList<NumericBounds> spansSorted, double maxMemberLength, double overlap = 0.0, double spanCuttingTolerance = 0.0)
        {
            // STEP 1: Abort if nothing to do
                if (spansSorted == null || spansSorted.Count == 0)
                {
                    return new List<NumericRange>();
                }

            // STEP 2: Get runs for each span
                List<NumericRange>[] results = new List<NumericRange>[spansSorted.Count];
                int resultCount = 0;
                for (int index = 0; index < spansSorted.Count; index++)
                {
                    results[index] = GetRunsDistributed(spansSorted[index], maxMemberLength, overlap, spanCuttingTolerance);
                    resultCount += results[index].Count;
                }

            // RETURN: First and only Span runs (where input contains single span)
            if (spansSorted.Count == 1)
            {
                // Skip concatenation for single-range input
                return results[0];
            }

            // RETURN: Runs for all spans (where input contains multiple spans)
            List<NumericRange> result = new List<NumericRange>(resultCount);
            for (int index = 0; index < spansSorted.Count; index++)
            {
                result.AddRange(results[index]);
            }
            return result;
        }


        /// <summary>
        /// Generates a set of numeric ranges that overlap with a specified frequency, avoid specified regions, and 
        /// enforce structural joins where spans are over a certain threshold.
        /// </summary>
        /// <returns></returns>
        public static List<NumericRange> GetRuns(NumericBounds overallSpan, double maxMemberLength = double.PositiveInfinity, double mandatoryLapSpanLengthThreshold = double.PositiveInfinity, double mandatoryLapOvershootAllowance = 0.0, double minOverlap = 0.0, IList<NumericBounds> joinCandidates = null, IList<double> joinCandidatesOverlaps = null, double minLength = 1.0)
        {
            var spansSorted = new NumericBounds[] {overallSpan};
            return GetRuns(spansSorted, maxMemberLength, mandatoryLapSpanLengthThreshold, mandatoryLapOvershootAllowance, minOverlap, joinCandidates, joinCandidatesOverlaps, minLength);
        }


        /// <summary>
        /// Generates a set of numeric ranges that overlap with a specified frequency, avoid specified regions, and 
        /// enforce structural joins where spans are over a certain threshold.
        /// </summary>
        /// 
        /// <param name="spansSorted">Collection of numeric ranges indicating the spans to be included in 
        /// the runs. If there are no gaps in the runs then a single span should be provided here containing the 
        /// minimum and maximum range of the entire collection of runs.</param>
        /// 
        /// <param name="maxMemberLength">Hard limit for the maximum length allowable for a run member (including any overlap)</param>
        /// 
        /// <param name="mandatoryLapSpanLengthThreshold">If set (i.e. not double.PositiveInfinity) then any span over this 
        /// threshold will be joined at each end with the specified overlap(s) for added structural strength.</param>
        /// 
        /// <param name="mandatoryLapOvershootAllowance">If set (i.e. not double.PositiveInfinity) then structural laps will not 
        /// be forced where the end of a run would fall within this distance of the structural lap location. This can be used 
        /// (for example) to prevent structural laps over mullions or columns that are within a few hundred millimetres of 
        /// a roll-a-door jamb (at which point the girt run would end anyway)</param>
        /// 
        /// <param name="minOverlap">Global minimum overlap. Can be set independently of joinCandidatesOverlaps</param>
        /// 
        /// <param name="joinCandidates">Ranges where joins may occur. NOTE: These must be provided sorted in ascending order</param>
        /// 
        /// <param name="joinCandidatesOverlaps">Per join overlaps. The length of this collection must match the joinCandidates 
        /// collection. Use the GetJoinCandidatesOverlaps() method to populate a joinCandidates collection with overlaps 
        /// proportionate to the distance between join locations (e.g. a 20% overlap)</param>
        /// 
        /// <param name="minLength">Minimum length for a run. Runs smaller than this will be excluded (potentially 
        /// creating gaps)</param>
        /// 
        /// <returns></returns>
        public static List<NumericRange> GetRuns(IList<NumericBounds> spansSorted, double maxMemberLength = double.PositiveInfinity, double mandatoryLapSpanLengthThreshold = double.PositiveInfinity, double mandatoryLapOvershootAllowance = 0.0, double minOverlap = 0.0, IList<NumericBounds> joinCandidates = null, IList<double> joinCandidatesOverlaps = null, double minLength = 1.0) 
        {
            // STEP 1: Validate Arguments
                if (spansSorted == null)
                {
                    throw new ArgumentNullException("spansSorted");
                }
                if (spansSorted.Count == 0)
                {
                    //throw new ArgumentException("spans argument must contain at least one valid (finite) span");
                    return new List<NumericRange>();
                }

            // STEP 2: Initialise Working Variables
                // 2a) Initialise result
                    List<NumericRange> result = new List<NumericRange>();

                // 2b) Establish overall range
                    NumericBounds overallSpan = new NumericBounds(
                        (double) spansSorted[0].LowerValue,
                        (double) spansSorted[spansSorted.Count - 1].UpperValue, ModelPoint.Precision);

                    if (!overallSpan.IsFiniteRange)
                    {
                        throw new ArgumentException("Spans must not contain any open ranges", "spansSorted");
                    }

                    if (overallSpan.IsZeroRange)
                    {
                        return result;
                    }

                // 2c) Provide default value for joinCandidates that allows join anywhere
                    if (joinCandidates == null)
                    {
                        if (!double.IsInfinity(mandatoryLapSpanLengthThreshold))
                        {
                            throw new ArgumentNullException("joinCandidates", "Join candidates must be provided when specifying a mandatory lap span threshold");
                        }

                        // Allow joins anywhere
                        joinCandidates = new NumericBounds[] { overallSpan };
                    }

            // STEP 3: Create overlapping members
                double pEnd1 = double.MinValue;
                double pEnd1SpanPos = double.MinValue;

                double pEnd2 = double.MinValue;

                int currentSpanIdx = 0;
                int nextJoinCandidateIdx = 0;

                bool lastJoinFailed = false;

                while (pEnd2 < overallSpan.UpperValue)
                {
                    var currentSpan = spansSorted[currentSpanIdx];

                    // 3a) If pEnd1 is too close to the end of the current included span, then skip to the next 
                    //     span. This will cause pEnd1 to be moved forward in the next step.
                        if ((currentSpan.UpperValue - minLength - ModelPoint.Precision) < pEnd1)
                        {
                            // End 1 is within this span and there is at least minLength "above" End1 until the end of the span
                            currentSpanIdx++;
                            if (currentSpanIdx >= spansSorted.Count)
                            {
                                // We are at the end of all spans - END
                                break;
                            }

                            // Move to next span
                            currentSpan = spansSorted[currentSpanIdx];
                        }

                    // 3b) Ensure that we start inside of an included range by moving pEnd1 
                    //     forward if needed.
                        if (!currentSpan.Contains(pEnd1))
                        {
                            if (pEnd1 < currentSpan.LowerValue)
                            {
                                pEnd1 = currentSpan.LowerValue;
                                pEnd1SpanPos = currentSpan.LowerValue;     // TODO: Implement method to get span position from join candidates
                                lastJoinFailed = false;

                                continue;   // Run all span tests again
                            }
                            
                            // pEnd1 > currentSpan.UpperValueEffective (since currentSpan does not contain pEnd1)
                            // ERROR: This should never happen
                            throw new Exception("Unexpected internal error during LinearRunComponent runs generation. pEnd1 past all included ranges!");
                        }

                    // 3c) Determine maximum end2 position
                        double pEnd2MaxByLength = (!double.IsNaN(maxMemberLength) && !double.IsInfinity(maxMemberLength)) 
                            ? pEnd1 + maxMemberLength 
                            : double.MaxValue;

                        double pEnd2MaxBySpan = (!double.IsNaN(mandatoryLapSpanLengthThreshold) && !double.IsInfinity(mandatoryLapSpanLengthThreshold))
                            ? pEnd1SpanPos + mandatoryLapSpanLengthThreshold
                            : double.MaxValue;

                        double pEnd2Max = Math.Min(pEnd2MaxByLength, pEnd2MaxBySpan);
                    
                    // 3d) If all constraints will allow a run to the end of the current span, then add one.
                        if (lastJoinFailed || pEnd2Max >= currentSpan.UpperValue)
                        {
                            // We have a natural place for a break. Append a run and continue
                            pEnd2 = currentSpan.UpperValue;

                            if (pEnd2 - pEnd1 > minLength)
                            {
                                // APPEND: Run that ends before next required overlap due to excluded range
                                result.Add(new NumericRange(ComparisonOperator.GTE, pEnd1, ComparisonOperator.LTE, pEnd2));
                            }

                            pEnd1 = pEnd2;
                            lastJoinFailed = false;
                            continue;       // This will cause currentSpanIdx to be incremented
                        }


                    // 3e) The maximum length falls short of the full range. Look for a place to join/overlap
                        int end2NextJoinCandidateIdx = -1;
                        double pEnd1SpanPosCandidate = double.NaN;
                        double pEnd2Candidate = double.NaN;
                        double pEnd1NextCandidate = double.NaN;

                        // Iterate over appropriate join candidates, looking for suitable joins
                        for (int idx = nextJoinCandidateIdx; idx < joinCandidates.Count; idx++)
                        {
                            NumericBounds joinCandidateRange = joinCandidates[idx];

                            // Skip join candidates below our range
                            if (joinCandidateRange.UpperValue <= pEnd1)
                            {
                                continue; 
                            }

                            // ABORT if we are past the end of the current span and need to finish the girt
                            if (joinCandidateRange.LowerValue > currentSpan.UpperValue)
                            {
                                if (currentSpan.UpperValue <= pEnd2MaxByLength)
                                {
                                    // This is ok - we have simply not required a join as these inner loops 
                                    // have determined all spans meet the criteria for structural lap 
                                    // thresholds.
                                    pEnd2Candidate = currentSpan.UpperValue;
                                    pEnd1NextCandidate = pEnd2Candidate;
                                    pEnd1SpanPosCandidate = pEnd2Candidate;
                                }

                                // If the end of the current span can't be reached within the max 
                                // length constraint then this may exit with join candidate as NaN, however 
                                // the next main iteration will force the completion of the girt to 
                                // the end of the 
                                break;
                            }

                            // Get required overlap, using either: minimum overlap, or specified 
                            // per-overlap-candidate value
                            double overlap = minOverlap;
                            if (joinCandidatesOverlaps != null && joinCandidatesOverlaps.Count > idx)
                            {
                                overlap = Math.Max(joinCandidatesOverlaps[idx], minOverlap);
                            }

                            // Adjust maximum join position to take into account required overlap. 
                            // Maximum member length must include overlap, so the actual join position 
                            // for the second end must be overlap/2 closer to end1 to satisfy max-length 
                            // requirement.
                            double pEnd2JoinPosMaxByLength = pEnd2MaxByLength - (overlap / 2.0);

                            // STOP searching if this join candidate is too far from end1 (i.e. we have 
                            // run out of length)
                            if (pEnd2JoinPosMaxByLength < joinCandidateRange.LowerValue)
                            {
                                // ABORT loop, leaving last candidate join position flagged. If no 
                                //       join positions were flagged, then pEnd2Candidate will be 
                                //       NaN and the join will be flagged as failed.
                                break;
                            }

                            // Current join candidate is a suitable candidate. FLAG details of possible join
                                // Calculate furthest possible point for join
                                double pEnd2JoinPos = Math.Min(joinCandidateRange.UpperValue, pEnd2JoinPosMaxByLength);

                                // FLAG: Possible end1 and end2 coordinates for this overlapped member
                                pEnd2Candidate = Math.Min(pEnd2JoinPos + (overlap / 2.0), overallSpan.UpperValue);
                                pEnd1NextCandidate = Math.Max(pEnd2JoinPos - (overlap / 2.0), overallSpan.LowerValue);

                                // FLAG: Position of this join for enforcement of maximum span length
                                pEnd1SpanPosCandidate = joinCandidateRange.UpperValue;

                                // FLAG: Start position for join candidate searches in future main iterations. This 
                                //       may be either: the same join candidate (if it is still useful), or the next 
                                //       join candidate
                                end2NextJoinCandidateIdx = (joinCandidateRange.UpperValue - pEnd2JoinPos) >= minLength
                                                                ? idx
                                                                : idx + 1;

                            // Force a join at this candidate if the span before or after the join candidate is over 
                            // the mandatory-lap threshold.
                            if (!double.IsNaN(mandatoryLapSpanLengthThreshold) && !double.IsInfinity(mandatoryLapSpanLengthThreshold))
                            {
                                // Force a join at the calculated join candidate if the span to before this join 
                                // candidate past the threshhold for a mandatory structural lap.
                                if (pEnd2MaxBySpan <= joinCandidateRange.LowerValue)
                                {
                                    // The span before this join candidate is over the threshold. Test whether 
                                    // we should force a join
                                    if (
                                        (currentSpan.UpperValue > pEnd2MaxByLength)
                                        ||
                                        ((currentSpan.UpperValue - mandatoryLapOvershootAllowance) > joinCandidateRange.LowerValue)
                                        )
                                    {
                                        // The (maximum) end of the current span is not within the forced join 
                                        // threshold allowance. We must force a join at this candidate.
                                        break;
                                    }
                                }

                                // Force a join at the current join candidate if the next span is greater to/equal 
                                // to the threshold for a structural lap
                                if (idx < (joinCandidates.Count - 1))
                                {
                                    var nextJoinCandidateRange = joinCandidates[idx + 1];
                                    var nextSpanEnd = Math.Min(currentSpan.UpperValue, nextJoinCandidateRange.LowerValue);

                                    if (
                                        ((nextSpanEnd - joinCandidateRange.UpperValue) > mandatoryLapSpanLengthThreshold)
                                        &&
                                        ((pEnd2JoinPos - pEnd1) > minLength)
                                        )
                                    {
                                        // The span after this join candidate is over the threshold. Test whether we 
                                        // should force a join
                                        if ((currentSpan.LowerValue + mandatoryLapOvershootAllowance) < joinCandidateRange.LowerValue)
                                        {
                                            // Next span is over the threshold for a structural lap, and this join candidate 
                                            // is not too close to the start of the run. Force a join NOW!
                                            break;                                                
                                        }
                                    }
                                }

                                // Increment pEnd2MaxBySpan to take into account the next span from the current 
                                // join candidate (which we are about to pass with the next iteration)
                                pEnd2MaxBySpan = joinCandidateRange.UpperValue + mandatoryLapSpanLengthThreshold;

                                // If the current join candidate is within the structural lap threshold of the end of the 
                                // current span, then we do not need a lap at this candidate
                                if (Math.Min(pEnd2MaxByLength, pEnd2MaxBySpan) >= currentSpan.UpperValue)
                                {
                                    pEnd2Candidate = currentSpan.UpperValue;
                                    pEnd1NextCandidate = pEnd2Candidate;
                                    pEnd1SpanPosCandidate = pEnd2Candidate;
                                    break;
                                }
                            }
                        }

                    // 3e (Cont'd). Act on join candidate found in iterations
                        // If a suitable join candidate could not be found, then try the current iteration again, this 
                        // time forcing a stop at end of the current, or overall span.
                        if (double.IsNaN(pEnd2Candidate))
                        {
                            lastJoinFailed = true;
                            continue;
                        }

                        // Constrain end2 to the current span
                        pEnd2 = Math.Min(pEnd2Candidate, currentSpan.UpperValue);
                        if (pEnd2 - pEnd1 > minLength)
                        {
                            result.Add(new NumericRange(ComparisonOperator.GTE, pEnd1, ComparisonOperator.LTE, pEnd2));
                        }

                        // FLAG: Details for nect iteration
                        if (end2NextJoinCandidateIdx > -1)
                        {
                            nextJoinCandidateIdx = end2NextJoinCandidateIdx;
                        }
                        pEnd1 = pEnd1NextCandidate;
                        pEnd1SpanPos = pEnd1SpanPosCandidate;
                }


            // RETURN: List of numeric ranges
            return result;
        }


        #endregion // Static Helper Methods


        #region Instance Members

        #region Field Declarations

        private EntityPropertyValueStatus _centerOffsetStatus;
        private double _centerOffset;

        private EntityPropertyValueStatus _indexStatus;
        private int _index;

        private EntityPropertyValueStatus _nextItemStatus;
        private LinearRunComponent _nextItem;

        private EntityPropertyValueStatus _previousItemStatus;
        private LinearRunComponent _previousItem;

        private EntityPropertyValueStatus _runsStatus;
        private OrderedCollectionPropertyValue _runs;

        private EntityPropertyValueStatus _runsMaterialOverrideStatus;
        private AssociativeCollectionPropertyValue _runsMaterialOverride;

        private EntityPropertyValueStatus _runsIsFixedFramingOverrideStatus;
        private AssociativeCollectionPropertyValue _runsIsFixedFramingOverride;

        private EntityPropertyValueStatus _runsAdditionalInformationStatus;
        private AssociativeCollectionPropertyValue _runsAdditionalInformation;

        private EntityPropertyValueStatus _materialStatus;
        private Part _material;

        private EntityPropertyValueStatus _isFixedFramingStatus;
        private bool _isFixedFraming;

        #endregion // Field Declarations

        protected LinearRunComponent(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args) 
            : base(environment, domainId, className, args)
        {
        }

        #region CMF Properties

        /// <summary>
        /// Index in parent collection
        /// </summary>
        public int Index
        {
            get { return GetValue(EntityType.PROPNAME_Index, _indexStatus, ref _index); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Index, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public LinearRunComponent NextItem
        {
            get { return GetValue(EntityType.PROPNAME_NextItem, _nextItemStatus, ref _nextItem); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_NextItem, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public LinearRunComponent PreviousItem
        {
            get { return GetValue(EntityType.PROPNAME_PreviousItem, _previousItemStatus, ref _previousItem); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_PreviousItem, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// </summary>
        public double? PositionCenterOffset
        {
            get { return GetValue(EntityType.PROPNAME_PositionCenterOffset, _centerOffsetStatus, ref _centerOffset); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_PositionCenterOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Collection of "runs" (un-broken lengths of specified material).
        /// </summary>
        public virtual OrderedCollectionPropertyValue Runs
        {
            get { return GetValue(EntityType.PROPNAME_Runs, _runsStatus, ref _runs); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Runs, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        public virtual AssociativeCollectionPropertyValue RunsMaterialOverride
        {
            get { return GetValue(EntityType.PROPNAME_RunsMaterialOverride, _runsMaterialOverrideStatus, ref _runsMaterialOverride); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_RunsMaterialOverride, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public virtual AssociativeCollectionPropertyValue RunsIsFixedFramingOverride
        {
            get { return GetValue(EntityType.PROPNAME_RunsIsFixedFramingOverride, _runsIsFixedFramingOverrideStatus, ref _runsIsFixedFramingOverride); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_RunsIsFixedFramingOverride, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public virtual AssociativeCollectionPropertyValue RunsAdditionalInformation
        {
            get { return GetValue(EntityType.PROPNAME_RunsAdditionalInformation, _runsAdditionalInformationStatus, ref _runsAdditionalInformation); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_RunsAdditionalInformation, value, PropertySetArgs.SystemSpecifiedValue); }
        }




        /// <summary>
        /// Reference to LinearMetal part that makes up this linear component.
        /// </summary>
        public virtual Part Material
        {
            get { return GetValue(EntityType.PROPNAME_Material, _materialStatus, ref _material); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Material, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Set to true if this linear run represents some fixed framing that is modelled 
        /// elsewhere in the building model. No materials will be added to the parts list 
        /// for such "virtual" linear runs.
        /// </summary>
        public virtual bool IsFixedFraming
        {
            get { return GetValue(EntityType.PROPNAME_IsFixedFraming, _isFixedFramingStatus, ref _isFixedFraming); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_IsFixedFraming, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public void SetRunUpperCoordinate(int runIdx, double coordinate)
        {
            NumericRange run = this.Runs.GetValueAs<NumericRange>(runIdx);
            this.SetRunCoordinates(runIdx, run.LowerBoundValue, coordinate);
        }

        public void SetRunLowerCoordinate(int runIdx, double coordinate)
        {
            NumericRange run = this.Runs.GetValueAs<NumericRange>(runIdx);
            this.SetRunCoordinates(runIdx, coordinate, run.UpperBoundValue);
        }

        public void SetRunCoordinates(int runIdx, double lowerCoordinate, double upperCoordinate)
        {
            this.Runs.SetValue(
                key: runIdx, 
                value: new NumericRange(ComparisonOperator.GTE, lowerCoordinate, ComparisonOperator.LTE, upperCoordinate),
                propertySetArgs: PropertySetArgs.SystemSpecifiedValue
            );
        }


        #endregion // CMF Properties





        #region Derived Properties


        /// <summary>
        /// Returns a string key that uniquely identifies the start and finish positions of all runs
        /// </summary>
        /// <returns></returns>
        public string GetRunsKey()
        {
            StringBuilder result = new StringBuilder(this.Runs.Count * 12);     // 12 chars per run allowed


            for (int i = 0; i < this.Runs.Count; i++ )
            {
                NumericRange range = this.Runs.GetValueAs<NumericRange>(i);

                NumericBounds rangeEffective = range.ToNumericBounds(1.0);

                if (i > 0)
                {
                    result.Append('|');
                }

                result.Append(rangeEffective.LowerValue.ToString(CultureInfo.InvariantCulture));
                result.Append(':');
                result.Append(rangeEffective.UpperValue.ToString(CultureInfo.InvariantCulture));
            }


            return result.ToString();
        }

        public ModelSpan GetRunCoordinates(int runIdx, double precision, bool allowUnbounded = false)
        {
            var run = this.Runs.GetValueAs<NumericRange>(runIdx);
            NumericBounds runValues = run.ToNumericBounds(1.0);

            if (runValues.IsUnboundedRange && !allowUnbounded)
            {
                // Return empty model span
                return new ModelSpan();
            }

            return new ModelSpan(this.RunsAxis, runValues.LowerValue, runValues.UpperValue);
        }

        public virtual double PositionCenterCoordinate
        {
            get { return this.PositionCenterOffset != null ? this.PositionCenterOffset.Value : double.NaN; }
        }

        public LinearRunInfo[] GetRunsInfo()
        {
            var result = new LinearRunInfo[this.Runs.Count];

            for (int i = 0; i < this.Runs.Count; i++)
            {
                result[i] = new LinearRunInfo(this, i);
            }

            return result;
        }

        #endregion // Derived Properties





        #region LinearRunComponent Public Members

        public static string GetDetailsFormatted(LinearRunComponent target, bool includeUnits = true)
        {
            StringBuilder textBuilder = new StringBuilder(target.GetLineLabel(includePrefix: true));
            textBuilder.Append("\r\n");

            for (int i = 0; i < target.Runs.Count; i++)
            {
                if (target.Runs.Count > 1)
                {
                    textBuilder.Append(target.GetRunId(i, includeLineLabel: true, includePrefix: false));
                    textBuilder.Append(": ");
                }

                textBuilder.AppendLine(target.GetRunLengthFormatted(i, includeUnits));
            }

            return textBuilder.ToString();
        }

        /// <summary>
        /// Gets details of a single run (it's ID and length). e.g. "#1a: 3,455mm"
        /// </summary>
        /// <param name="runIdx"></param>
        /// <param name="includeLineLabel">Prepends the line label (e.g. #1) to the run id (e.g. A)</param>
        /// <param name="includePrefix"> </param>
        /// <param name="includeUnits"> </param>
        /// <returns></returns>
        public string GetRunDetailsFormatted(int runIdx, bool includeLineLabel = true, bool includePrefix = true, bool includeUnits = true)
        {
            return String.Concat(this.GetRunId(runIdx, includeLineLabel, includePrefix), ": ", this.GetRunLengthFormatted(runIdx, includeUnits));
        }

        /// <summary>
        /// Returns the length of a specified run, formatted with mm suffix and thousands separator
        /// </summary>
        /// <param name="runIdx"></param>
        /// <param name="includeUnits"> </param>
        /// <returns></returns>
        public string GetRunLengthFormatted(int runIdx, bool includeUnits = true)
        {
            return (includeUnits) 
                ? this.GetRunLength(runIdx).ToString("#,#mm", CultureInfo.InvariantCulture)
                : this.GetRunLength(runIdx).ToString("#,#", CultureInfo.InvariantCulture);
        }


        /// <summary>
        /// Gets the label for the line as a whole (e.g. #1, #2 etc, optionally without the # prefix)
        /// </summary>
        /// <param name="includePrefix"></param>
        /// <returns></returns>
        public string GetLineLabel(bool includePrefix = true)
        {
            return (includePrefix)
                ? String.Concat("#", (this.Index + 1).ToString(CultureInfo.InvariantCulture))
                : (this.Index + 1).ToString(CultureInfo.InvariantCulture);
        }


        /// <summary>
        /// Gets the whole-millimetre length of a specified run
        /// </summary>
        /// <param name="runIdx"></param>
        /// <returns></returns>
        public double GetRunLength(int runIdx)
        {
            return Math.Round(this.Runs.GetValueAs<NumericRange>(runIdx).GetRange());
        }


        /// <summary>
        /// Gets the string identifier for a specified run (e.g. A, B, C, AA etc). This may also include 
        /// the line label (e.g. #1) with or without the # prefix.
        /// </summary>
        /// <param name="runIdx"></param>
        /// <param name="includeLineLabel"></param>
        /// <param name="includePrefix"></param>
        /// <returns></returns>
        public string GetRunId(int runIdx, bool includeLineLabel = true, bool includePrefix = true)
        {
            if (runIdx >= this.Runs.Count || runIdx < 0)
            {
                throw new ArgumentOutOfRangeException("runIdx");
            }

            string result = includeLineLabel ? GetLineLabel(includePrefix) : "";

            if (this.Runs.Count <= 1)
            {
                return result;
            }

            return String.Concat(result, runIdx.ToBase26());
        }

        #endregion // LinearRunComponent Public Members


        #region LinearRunComponent Implementation

        /// <summary>
        /// Gets the axis that the "run" coordinates are placed along (e.g. for a wall 
        /// girt this could be the X or the Z axis depending on the direction of 
        /// the wall, or for a wall sheet it would be the Y axis)
        /// </summary>
        public abstract ModelAxis RunsAxis { get; }

        public virtual double RunsMinCoordinate
        {
            get
            {
                if (this.Runs == null || this.Runs.Count == 0)
                    return double.NaN;

                return this.Runs.GetValueAs<NumericRange>(0).LowerBoundValue;                
            }
        }

        public virtual double RunsMaxCoordinate
        {
            get
            {
                if (this.Runs == null || this.Runs.Count == 0)
                    return double.NaN;

                return this.Runs.GetValueAs<NumericRange>(this.Runs.Count - 1).UpperBoundValue;                
            }
        }

        /// <summary>
        /// Gets the axis that the center coordinate is placed on. (e.g. for a wall 
        /// girt this would be the Y axis, whereas for a wall sheet - which runs 
        /// vertically - the center position would be on the X or Z axis depending 
        /// on the orientation of the wall)
        /// </summary>
        public abstract ModelAxis PositionAxis { get; }

        public abstract double PositionMinCoordinate { get; }
        public abstract double PositionMaxCoordinate { get; }


        /// <summary>
        /// Third axis that is perpendicular to the CenterCoordinateAxis and the 
        /// RunsAxis. For a wall sheet or a wall girt this would be the same axis 
        /// that the wall "face direction" is on.
        /// </summary>
        public abstract ModelAxis FaceAxis { get; }

        public abstract double FaceMinCoordinate { get; }
        public abstract double FaceMaxCoordinate { get; }


        public virtual double PositionMaxOffset
        {
            get { return ((this.PositionCenterOffset != null) ? this.PositionCenterOffset.Value : 0.0) + (this.MaterialBreadth / 2.0); }
        }

        public virtual double PositionMinOffset
        {
            get { return ((this.PositionCenterOffset != null) ? this.PositionCenterOffset.Value : 0.0) - (this.MaterialBreadth / 2.0); }
        }

        public abstract double MaterialBreadth { get; }

        #endregion // LinearRunComponent Implementation



        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            if (!direction.IsSingleDirection())
            {
                throw new ArgumentOutOfRangeException("direction");
            }

            var directionAxis = direction.GetAxis();
            if (directionAxis == this.RunsAxis)
            {
                return (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                           ? this.RunsMaxCoordinate
                           : this.RunsMinCoordinate;
            } 
            
            if (directionAxis == this.PositionAxis)
            {
                return (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                           ? this.PositionMaxCoordinate
                           : this.PositionMinCoordinate;    
            }
            
            if (directionAxis == this.FaceAxis)
            {
                return (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                           ? this.FaceMaxCoordinate
                           : this.FaceMinCoordinate;                    
            }

            return double.NaN;
        }

        #endregion // Bounding Coordinate Implementation


        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        #endregion



        #region CMF Methods

        protected override void OnInitialized(CMFObjectInitializedEventArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnInitialized(e);

            // STEP 2: Migration Code: Ensure that objects without property are initialised
                // TODO: Retire this. Place these checks in standard initialisation code
                if (this._runsMaterialOverride == null)
                {
                    this._runsMaterialOverride = new AssociativeCollectionPropertyValue(this, this.Class.GetProperty(C_PROPNAME_RunsMaterialOverride));
                }
                if (this._runsIsFixedFramingOverride == null)
                {
                    this._runsIsFixedFramingOverride = new AssociativeCollectionPropertyValue(this, this.Class.GetProperty(C_PROPNAME_RunsIsFixedFramingOverride));
                }
                if (this._runsAdditionalInformation == null)
                {
                    this._runsAdditionalInformation = new AssociativeCollectionPropertyValue(this, this.Class.GetProperty(C_PROPNAME_RunsAdditionalInformation));
                }
        }

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case C_CLRPROPNAME_PositionCenterCoordinate:
                    value = this.PositionCenterCoordinate;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case C_CLRPROPNAME_PositionCenterCoordinate:
                    throw new ReadOnlyException("CenterCoordinate is Read Only");

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion


        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    return SetSimpleValue(ref this._index, property, propertyValue, previousPropertyValue, 0);

                case C_PROPNAME_NextItem:
                    return SetSimpleValue(ref this._nextItem, property, propertyValue, previousPropertyValue, (LinearRunComponent)null);

                case C_PROPNAME_PreviousItem:
                    return SetSimpleValue(ref this._previousItem, property, propertyValue, previousPropertyValue, (LinearRunComponent)null);

                case C_PROPNAME_PositionCenterOffset:
                    return SetSimpleValue(ref this._centerOffset, property, propertyValue, previousPropertyValue, 0.0);

                case C_PROPNAME_Runs:
                    return SetCollectionValue(ref this._runs, property, propertyValue, previousPropertyValue);

                case C_PROPNAME_RunsMaterialOverride:
                    return SetCollectionValue(ref this._runsMaterialOverride, property, propertyValue, previousPropertyValue);

                case C_PROPNAME_RunsIsFixedFramingOverride:
                    return SetCollectionValue(ref this._runsIsFixedFramingOverride, property, propertyValue, previousPropertyValue);

                case C_PROPNAME_RunsAdditionalInformation:
                    return SetCollectionValue(ref this._runsAdditionalInformation, property, propertyValue, previousPropertyValue);

                case C_PROPNAME_IsFixedFraming:
                    return SetSimpleValue(ref this._isFixedFraming, property, propertyValue, previousPropertyValue, false);

                case C_PROPNAME_Material:
                    return SetSimpleValue(ref this._material, property, propertyValue, previousPropertyValue, null);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    return new SimplePropertyValue(this, property, this._index);

                case C_PROPNAME_NextItem:
                    return new SimplePropertyValue(this, property, this._nextItem);

                case C_PROPNAME_PreviousItem:
                    return new SimplePropertyValue(this, property, this._previousItem);

                case C_PROPNAME_PositionCenterOffset:
                    return new SimplePropertyValue(this, property, this._centerOffset);

                case C_PROPNAME_Runs:
                    return this._runs;

                case C_PROPNAME_RunsMaterialOverride:
                    return this._runsMaterialOverride;

                case C_PROPNAME_RunsIsFixedFramingOverride:
                    return this._runsIsFixedFramingOverride;

                case C_PROPNAME_RunsAdditionalInformation:
                    return this._runsAdditionalInformation;

                case C_PROPNAME_IsFixedFraming:
                    return new SimplePropertyValue(this, property, this._isFixedFraming);

                case C_PROPNAME_Material:
                    return new SimplePropertyValue(this, property, this._material);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    return this._indexStatus;

                case C_PROPNAME_NextItem:
                    return this._nextItemStatus;

                case C_PROPNAME_PreviousItem:
                    return this._previousItemStatus;

                case C_PROPNAME_PositionCenterOffset:
                    return this._centerOffsetStatus;

                case C_PROPNAME_Runs:
                    return this._runsStatus;

                case C_PROPNAME_RunsMaterialOverride:
                    return this._runsMaterialOverrideStatus;

                case C_PROPNAME_RunsIsFixedFramingOverride:
                    return this._runsIsFixedFramingOverrideStatus;

                case C_PROPNAME_RunsAdditionalInformation:
                    return this._runsAdditionalInformationStatus;

                case C_PROPNAME_IsFixedFraming:
                    return this._isFixedFramingStatus;

                case C_PROPNAME_Material:
                    return this._materialStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    this._indexStatus = status;
                    return true;

                case C_PROPNAME_NextItem:
                    this._nextItemStatus = status;
                    return true;

                case C_PROPNAME_PreviousItem:
                    this._previousItemStatus = status;
                    return true;

                case C_PROPNAME_PositionCenterOffset:
                    this._centerOffsetStatus = status;
                    return true;

                case C_PROPNAME_Runs:
                    this._runsStatus = status;
                    return true;

                case C_PROPNAME_RunsMaterialOverride:
                    this._runsMaterialOverrideStatus = status;
                    return true;

                case C_PROPNAME_RunsIsFixedFramingOverride:
                    this._runsIsFixedFramingOverrideStatus = status;
                    return true;

                case C_PROPNAME_RunsAdditionalInformation:
                    this._runsAdditionalInformationStatus = status;
                    return true;

                case C_PROPNAME_IsFixedFraming:
                    this._isFixedFramingStatus = status;
                    return true;

                case C_PROPNAME_Material:
                    this._materialStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        #endregion


        #endregion // Instance Members




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_SCHEMANAME = "ForeSite.Designer.BuildingModel.LinearRunComponent";
            public static readonly Guid CMF_SCHEMAID = new Guid("96411F55-5A36-4EEE-B931-AEAD55C831A1");

            public const string CMF_SCHEMANAME_MaterialOverride = "ForeSite.Designer.BuildingModel.LinearRunComponent.MO";
            public static readonly Guid CMF_SCHEMAID_MaterialOverride = new Guid("CB610CEB-DB50-4A88-A48C-6BC035915A56");

            public const string CMF_CLASSNAME = "ForeSite.Designer.BuildingModel.LinearRunComponent";
            public static readonly Guid CMF_CLASSID = new Guid("3D801CBF-0E68-466F-BDFB-AADF8746AF47");



            public const string PROPNAME_PositionCenterOffset = C_PROPNAME_PositionCenterOffset;
            public static readonly Guid PROPID_PositionCenterOffset = new Guid("50A3A35C-3F19-4B40-9B13-5559C6D26678");

            public const string PROPNAME_Index = C_PROPNAME_Index;
            public static readonly Guid PROPID_Index = new Guid("FCBEB098-8F0A-47D6-BDF5-3D32E8D4B4D7");

            public const string PROPNAME_NextItem = C_PROPNAME_NextItem;
            public static readonly Guid PROPID_NextItem = new Guid("769151EC-D5D0-4129-B0DB-720F890F4BDE");

            public const string PROPNAME_PreviousItem = C_PROPNAME_PreviousItem;
            public static readonly Guid PROPID_PreviousItem = new Guid("283E4D7D-8A41-4590-B1D6-FB9885C84635");

            public const string PROPNAME_Runs = C_PROPNAME_Runs;
            public static readonly Guid PROPID_Runs = new Guid("AA311650-5274-4571-A73A-DCC23D24C646");

            public const string PROPNAME_RunsMaterialOverride = C_PROPNAME_RunsMaterialOverride;
            public static readonly Guid PROPID_RunsMaterialOverride = new Guid("8E3C60A7-2DD0-4F45-959F-1C532FE6C0CA");

            public const string PROPNAME_RunsIsFixedFramingOverride = C_PROPNAME_RunsIsFixedFramingOverride;
            public static readonly Guid PROPID_RunsIsFixedFramingOverride = new Guid("35354FC0-06DA-49B9-87E5-0DABF44D1908");

            public const string PROPNAME_RunsAdditionalInformation = C_PROPNAME_RunsAdditionalInformation;
            public static readonly Guid PROPID_RunsAdditionalInformation = new Guid("33F70716-385E-4008-8E26-E97CFDDFC880");

            public const string PROPNAME_PositionCenterCoordinate = C_PROPNAME_PositionCenterCoordinate;
            public static readonly Guid PROPID_PositionCenterCoordinate = new Guid("D9BF3EF3-DAD1-4782-8064-BC9C34D9A74D");

            public const string PROPNAME_IsFixedFraming = C_PROPNAME_IsFixedFraming;
            public static readonly Guid PROPID_IsFixedFraming = new Guid("B116378A-8A8D-4DA1-BD40-2777C8183006");

            public const string PROPNAME_Material = C_PROPNAME_Material;
            public static readonly Guid PROPID_Material = new Guid("1690B6E8-7522-4195-BBB6-055D878312C6");

            #endregion



            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Contact(environment, args);
            }



            #region Virtual Properties Implementation
            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;
                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_PositionCenterCoordinate,
                        Name = PROPNAME_PositionCenterCoordinate,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Float,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = C_CLRPROPNAME_PositionCenterCoordinate
                    }
                );
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.GetProperty(PROPNAME_PositionCenterCoordinate).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Center Coordinate",
                        Description = "Specifies the position of the linear component's center (perpendicular to the linear run axis). For girts this would be the height, for wall sheeting this would be the horizontal position of the sheet",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = false,
                        IsReadOnly = true,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                    };
            }
            #endregion // Virtual Properties Implementation



            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_Index,
                        Domain = environment.Root,
                        Name = PROPNAME_Index,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Integer,
                        StorageType = PropertyStorageType.CustomStorage

                    }.Save();


                    new Property(environment)
                    {
                        Id = PROPID_PreviousItem,
                        Domain = environment.Root,
                        Name = PROPNAME_PreviousItem,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CustomStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_NextItem,
                        Domain = environment.Root,
                        Name = PROPNAME_NextItem,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CustomStorage

                    }.Save();



                    new Property(environment)
                    {
                        Id = PROPID_PositionCenterOffset,
                        Domain = environment.Root,
                        Name = PROPNAME_PositionCenterOffset,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Float,
                        StorageType = PropertyStorageType.CustomStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Runs,
                        Domain = environment.Root,
                        Name = PROPNAME_Runs,
                        InitialState = ObjectInitState.New,

                        Type = OrderedCollectionPropertyType.Instance,
                        ValueType = ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CustomStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_IsFixedFraming,
                        Domain = environment.Root,
                        Name = PROPNAME_IsFixedFraming,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Material,
                        Domain = environment.Root,
                        Name = PROPNAME_Material,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CustomStorage
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var firstProperty = environment.Properties[PROPID_First];
                //var secondProperty = environment.Properties[PROPID_Second];

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME,
                        InitialState = ObjectInitState.New,

                        Title = "Linear-Run Component",
                        Description = "Properties common to all linear-run components, such as girts, purlins and wall sheeting",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Index],

                            environment.Properties[PROPID_PreviousItem],
                            environment.Properties[PROPID_NextItem],

                            environment.Properties[PROPID_PositionCenterOffset],
                            environment.Properties[PROPID_IsFixedFraming],
                            environment.Properties[PROPID_Material],
                            environment.Properties[PROPID_Runs],
                        }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var firstSchema = environment.Schemata[CMF_SCHEMAID_First];
                //var secondSchema = environment.Schemata[CMF_SCHEMAID_Second];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = DimensionedComponent.EntityType.CMF_CLASSID,

                        Title = "Linear-Run Component",
                        Description = "Base class for linear components, such as girts, purlins and wall sheeting. Linear run components are found in sets, with each 'line' having a series of 'runs', which are unbroken lengths along the same axis.",
                        EntityTypeClass = typeof(LinearRunComponent.EntityType),

                        SchemataList = new[]
                        {
                            environment.Schemata[CMF_SCHEMAID],
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var firstProperty= environment.Properties[PROPID_Property1];
                //var secondProperty= environment.Properties[PROPID_Property2];

                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Index,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Index",
                            Description = "Specifies this component's index in the parent collection",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_PreviousItem,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Previous Item",
                            Description = "Links to the previous neighbour of this linear run",
                            IsUserVisible = false,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_NextItem,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Next Item",
                            Description = "Links to the next neighbour of this linear run",
                            IsUserVisible = false,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_PositionCenterOffset,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Center Offset",
                            Description = "Specifies this component's center coordinate. This coordinate is along the axis at right angles to the run axis.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Runs,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Runs",
                            Description = "List of linear 'runs', which are unbroken lengths of this component. Offsets given are coordinates along the run axis.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_IsFixedFraming,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Is Fixed Framing?",
                            Description = "If set to TRUE then this linear run is considered a 'virtual' run, representing an existing piece of fixed framing (such as an eave purlin or a rafter etc). Parts will not be added for this linear run if this property is set to TRUE.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Material,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Material",
                            Description = "Specifies (or overrides) the material used for the item",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Index,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, 0)
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_PreviousItem,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = CMF_CLASSNAME,
                            IsOptional = true
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_NextItem,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = CMF_CLASSNAME,
                            IsOptional = true
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_PositionCenterOffset,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.NONE, 0),
                            IsOptional = true
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_IsFixedFraming,
                        new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            FalseValueIsAllowed = true,
                            TrueValueIsAllowed = true,
                            NullValueIsAllowed = false,
                            DefaultValueNative = false
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Material,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = LinearMetal.EntityType.CMF_CLASSNAME,
                            IsOptional = true
                        }
                    );



                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation


            #endregion // EntityType Implementation
        }

        #endregion // Entity Type Definition
    }
}
