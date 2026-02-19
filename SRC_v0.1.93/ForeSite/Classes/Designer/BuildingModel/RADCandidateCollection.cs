using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.Commanding;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public sealed class RADCandidateCollection : KeyedCollection<Guid,RADCandidate>
    {
        #region Constructors

        public RADCandidateCollection() : base()
        {
        }

        public RADCandidateCollection(RADArgs args)
            : this(args, args.RadDefinitionEffectiveCandidates)
        {
        }

        public RADCandidateCollection(RADArgs args, IEnumerable<RadSupplierPart> radDefinitionsAllowable)
        {
            if (args == null)
                throw new ArgumentNullException("args");

            if (radDefinitionsAllowable == null)
                throw new ArgumentNullException("radDefinitionsAllowable");

            foreach (var radDefinition in radDefinitionsAllowable)
            {
                if (radDefinition == null)
                    continue;

                if (this.Contains(radDefinition.Id))
                    continue;

                this.Add(new RADCandidate(args, radDefinition));
            }
        }

        #endregion // Constructors


        #region Public Methods

        /// <summary>
        /// Ensures that all candidates have their Horizontal position, horizontal offset and Width
        /// </summary>
        public void SetCandidatesHPosition(bool removeInvalidCandidates = true)
        {
            foreach (RADCandidate radCandidate in this)
            {
                radCandidate.SetHPosition();
            }

            if (removeInvalidCandidates)
            {
                this.RemoveInvalidCandidates();
            }
        }


        /// <summary>
        /// Removes candidates from this collection which are not within a specified amount 
        /// of the maximum possible width achievable by any candidate in the collection. 
        /// 
        /// The result is that the collection will contain only candidates that can be used 
        /// to achieve the widest door in the space specified in the args.
        /// </summary>
        /// <param name="optimumWidthTolerance"></param>
        /// <param name="removeInvalidCandidates"> </param>
        /// <param name="removeNonOptimalCandidates"> </param>
        /// <returns></returns>
        public RADCandidate SetCandidatesMaximumWidth(double optimumWidthTolerance = 10.0, bool removeInvalidCandidates = true, bool removeNonOptimalCandidates = false)
        {
            // STEP 1: Validate arguments / init working values
                RADCandidate result = null;
                double maxWidth = 0.0;

                RADCandidate[] originalCandidates = this.ToArray();

            // STEP 2: Select RAD definition that will provide the largest door
                foreach (RADCandidate radCandidate in originalCandidates)
                {
                    // 2a) Determine maximum size door opening possible with this Rad definition in the selected space
                    radCandidate.SetMaximumWidth();

                    // 2b) Determine widest width achievable
                    if (radCandidate.Width > maxWidth)
                    {
                        if (!removeInvalidCandidates || radCandidate.IsValid)
                        {
                            result = radCandidate;
                            maxWidth = radCandidate.Width;
                        }
                    }

                }

            // STEP 3: Prune candidates that are not within tolerable range of widest width
                foreach (RADCandidate radCandidate in originalCandidates)
                {
                    if (removeInvalidCandidates && !radCandidate.IsValid)
                    {
                        this.Remove(radCandidate.RadDefinition.Id);
                        continue;
                    }

                    if (removeNonOptimalCandidates)
                    {
                        double openingWidth = radCandidate.Width;
                        if (openingWidth.IsLT(maxWidth, optimumWidthTolerance))
                        {
                            this.Remove(radCandidate.RadDefinition.Id);
                        }                        
                    }
                }

            // RETURN: The widest possible RAD
            return result;
        }


        /// <summary>
        /// Ensures that all candidates have their Horizontal position, horizontal offset and Width
        /// </summary>
        public void SetCandidatesYPosition(bool removeInvalidCandidates = true)
        {
            foreach (RADCandidate radCandidate in this)
            {
                radCandidate.SetYPosition();
            }

            if (removeInvalidCandidates)
            {
                this.RemoveInvalidCandidates();    
            }
        }


        public RADCandidate SetCandidatesMaximumHeight(double? maximumHeadHeightConstraint = null, double optimumHeightTolerance = 10.0, bool removeInvalidCandidates = true, bool removeNonOptimalCandidates = false)
        {
            // STEP 1: Validate arguments / init working values
                RADCandidate result = null;
                double maxHeight = 0.0;

                RADCandidate[] originalCandidates = this.ToArray();

            // STEP 2: Select RAD definition that will provide the largest door
                foreach (RADCandidate radCandidate in originalCandidates)
                {
                    // 2a) Determine maximum size door opening possible with this Rad definition in the selected space
                        radCandidate.SetMaximumHeight(maximumHeadHeightConstraint);

                    // 2b) Determine widest width achievable
                        if (radCandidate.Height > maxHeight)
                        {
                            if (!removeInvalidCandidates || radCandidate.IsValid)
                            {
                                result = radCandidate;
                                maxHeight = radCandidate.Height;
                            }
                        }
                }

            // STEP 3: Prune candidates that are not within tolerable range of widest width
                foreach (RADCandidate radCandidate in originalCandidates)
                {
                    if (removeInvalidCandidates && !radCandidate.IsValid)
                    {
                        this.Remove(radCandidate.RadDefinition.Id);
                        continue;
                    }

                    if (removeNonOptimalCandidates)
                    {
                        double openingHeight = radCandidate.Height;
                        if (openingHeight.IsLT(maxHeight, optimumHeightTolerance))
                        {
                            this.Remove(radCandidate.RadDefinition.Id);
                        }
                    }
                }

            // RETURN: The Tallest possible RAD height
            return result;
        }


        private void GetMaxDimensions(out double maxWidth, out double maxHeight)
        {
            maxWidth = double.MinValue;
            maxHeight = double.MinValue;

            foreach (var candidate in this)
            {
                maxWidth = Math.Max(maxWidth, candidate.Width);
                maxHeight = Math.Max(maxHeight, candidate.Height);
            }
        }


        public void FilterCandidates(double optimumWidthTolerance = double.NaN, double optimumHeightTolerance = double.NaN, double optimumHeightWidthSacrifice = 150.0)
        {
            int i;
            
            // STEP 1: Calculate maximum width and height achievable 
                double maxWidth;double maxHeight;
                this.GetMaxDimensions(out maxWidth, out maxHeight);
            
            // STEP 2: Prioritise Heights
                if (!double.IsNaN(optimumHeightTolerance))
                {
                    i = 0;
                    while (i < this.Count)
                    {
                        RADCandidate candidate = this[i];

                        if (
                            (candidate.Height >= maxHeight - optimumHeightTolerance)
                            && (
                                double.IsNaN(optimumWidthTolerance)         // optimum width not sought
                                || (candidate.Width >= maxWidth - optimumHeightWidthSacrifice)      // width is within allowable sacrifice from maximum width
                               )
                            )
                        {
                            i++;
                            continue;
                        }

                        if (this.Count == 1)
                        {
                            // Don't eliminate last candidate
                            i++;
                            continue;
                        }

                        this.Remove(candidate.RadDefinition.Id);
                        this.GetMaxDimensions(out maxWidth, out maxHeight);
                        i = 0;
                    }
                }

            // STEP 3: Prioritise widths
                if (!double.IsNaN(optimumWidthTolerance))
                {
                    i = 0;
                    while (i < this.Count)
                    {
                        RADCandidate candidate = this[i];
                        if (candidate.Width >= maxWidth - optimumWidthTolerance)
                        {
                            // Door is within tolerance of the maximum width achievable
                            i++;
                            continue;
                        }

                        if (!double.IsNaN(optimumHeightTolerance) && (candidate.Width >= maxWidth - optimumHeightWidthSacrifice))
                        {
                            // Door is narrower than tolerance allows, but it's height advantage 
                            // outweighs the loss in width.
                            i++;
                            continue;
                        }

                        if (this.Count == 1)
                        {
                            // Don't eliminate last candidate
                            i++;
                            continue;
                        }

                        // Door is too narrow. Eliminate it
                        this.Remove(candidate.RadDefinition.Id);
                        this.GetMaxDimensions(out maxWidth, out maxHeight);
                        i = 0;
                    }
                }
                
        }



        public RadSupplierPart[] GetRadDefinitions()
        {
            var result = new RadSupplierPart[this.Count];
            for (int i = 0; i < this.Count; i++)
            {
                result[i] = this[i].RadDefinition;
            }

            return result;
        }

        public int RemoveInvalidCandidates()
        {
            // STEP 1: Validate arguments / init working values
                int removedCount = 0;
                RADCandidate[] originalCandidates = this.ToArray();

            // STEP 2: Select RAD definition that will provide the largest door
                foreach (RADCandidate radCandidate in originalCandidates)
                {
                    if (radCandidate.IsValid) 
                        continue;

                    if (this.Remove(radCandidate.RadDefinition.Id))
                    {
                        removedCount++;    
                    }
                }

            // RETURN: Number of candidates removed
            return removedCount;
        }

        #endregion // Public Methods


        #region Overrides of KeyedCollection<Guid,RadSupplierPartConstraints>

        /// <summary>
        /// When implemented in a derived class, extracts the key from the specified element.
        /// </summary>
        /// <returns>
        /// The key for the specified element.
        /// </returns>
        /// <param name="item">The element from which to extract the key.</param>
        protected override Guid GetKeyForItem(RADCandidate item)
        {
            return item.RadDefinition.Id;
        }

        #endregion
    }
}
