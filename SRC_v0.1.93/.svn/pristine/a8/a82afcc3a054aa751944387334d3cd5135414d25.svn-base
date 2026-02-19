using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;


namespace ForeSite.Designer.Drawing
{
    public enum SnappingMode : int
    {
        CenterlinePriority = 1,     //Yingz: Silly names - check with Dan on some better naming!
        TolerancePriority = 2
    }


    class SnapOffset
    {
        private double _minCatchPos;
        private double _snapPos;
        private double _maxCatchPos;
        private Object _data;

        public double MinCatchPos
        {
            get { return _minCatchPos; }
        }

        public double SnapPos
        {
            get { return _snapPos; }
        }

        public double MaxCatchPos
        {
            get { return _maxCatchPos; }
        }

        public Object Data
        {
            get { return _data; }
        }

        public SnapOffset(double snapPos, double minCatchPos, double maxCatchPos)
            : this (null, snapPos, minCatchPos, maxCatchPos)
        {

        }

        public SnapOffset(Object data, double snapPos, double minCatchPos, double maxCatchPos)
        {
            if (minCatchPos == maxCatchPos)
                throw new InvalidOperationException("minCatchPos and maxCatchPos must not be equal!");

            _data = data;
            _snapPos = snapPos;
            _minCatchPos = Math.Min(minCatchPos, maxCatchPos);
            _maxCatchPos = Math.Max(minCatchPos, maxCatchPos);
        }

        public bool IsSnapOffsetOverlapped(SnapOffset snapOffset)
        {
            return ((snapOffset._minCatchPos < this._maxCatchPos) && (snapOffset._maxCatchPos > this._minCatchPos));
        }

        public bool IsPosInCatchArea(double pos)
        {
            //TODO" Check to see if this will make the resolution too low?
            //Rounding off the fraction all together.
            return ((Math.Round(pos) >= Math.Round(this.MinCatchPos)) && (Math.Round(pos) <= Math.Round(this._maxCatchPos)));
        }

        //I wrote these methods rather than made the property settable deliberately in order for the user to
        //pause and think they actually want to do this.
        public void SetMinCatchPos(double pos)
        {
            _minCatchPos = pos;
        }

        public void SetMaxCatchPos(double pos)
        {
            _maxCatchPos = pos;
        }
    }

    class DrawingAxisSnapOffsets
    {
        private const double DEFAULT_MIN_SCREEN_TOLERANCE = 10;
        private const double DEFAULT_MAX_SCREEN_TOLERANCE = 100;

        private List<SnapOffset> _snapOffsets;
        private double _minScreenTolerance = DEFAULT_MIN_SCREEN_TOLERANCE;
        private double _maxScreenTolerance = DEFAULT_MAX_SCREEN_TOLERANCE;

        public DrawingAxisSnapOffsets()
        {
            _snapOffsets = new List<SnapOffset>();
        }

        public double MinScreenTolerance
        {
            get { return _minScreenTolerance; }
            set { _minScreenTolerance = value; }
        }

        public double MaxScreenTolerance
        {
            get { return _maxScreenTolerance; }
            set { _maxScreenTolerance = value; }
        }


        public void AddSnapOffset(SnapOffset snapOffset, bool ignorIfOverlapWithExisting)
        {
            foreach (SnapOffset snapOffsetCurr in _snapOffsets)
            {
                //validation against exsisting grid lines to detect any existing ones on the same position
                if (snapOffsetCurr.SnapPos == snapOffset.SnapPos)
                {
                    if (ignorIfOverlapWithExisting)
                        return;
                    else
                        throw new ArgumentException("SnapOffset overlaps existing one.");
                }

                if (snapOffsetCurr.IsSnapOffsetOverlapped(snapOffset))
                    AdjustCatchPos(snapOffsetCurr, snapOffset);
            }

            _snapOffsets.Add(snapOffset);
        }

        public void AddSnapOffset(SnapOffset snapOffset)
        {
            AddSnapOffset(snapOffset, false);
        }

        private void AdjustCatchPos(SnapOffset snapOffset1, SnapOffset snapOffset2)
        {
            if (snapOffset1.SnapPos < snapOffset2.SnapPos)
            {
                double diff = (snapOffset2.SnapPos - snapOffset1.SnapPos) / 2;
                snapOffset1.SetMaxCatchPos(snapOffset1.SnapPos + diff);
                snapOffset2.SetMinCatchPos(snapOffset2.SnapPos - diff);
            }
            else if (snapOffset1.SnapPos > snapOffset2.SnapPos)
            {
                double diff = (snapOffset1.SnapPos - snapOffset2.SnapPos) / 2;
                snapOffset2.SetMaxCatchPos(snapOffset2.SnapPos + diff);
                snapOffset1.SetMinCatchPos(snapOffset1.SnapPos - diff);
            }
        }

        public double GetSnappedCoord(double mouseCoord) 
        {
            Object dummyData;
            bool dummyBool;
            return GetSnappedCoord(mouseCoord, out dummyData, out dummyBool);
        }

        public double GetSnappedCoord(double mouseCoord, out bool snapped) 
        {
            Object dummyData;
            return GetSnappedCoord(mouseCoord, out dummyData, out snapped);
        }

        public double GetSnappedCoord(double mouseCoord, out Object data, out bool snapped)
        {
            data = null;
            snapped = false;
            double coord = mouseCoord;
            foreach (SnapOffset snapOffset in _snapOffsets)
            {
                if (snapOffset.IsPosInCatchArea(mouseCoord))
                {
                    data = snapOffset.Data;
                    coord = snapOffset.SnapPos;
                    snapped = true;
                    break;
                }
            }

            return coord;
        }

        public void Purge()
        {
            _snapOffsets.Clear();
        }

        public void GenerateSnappingPoints(List<double> snappingCoords, double tolerance, DrawingController controller, SnappingMode mode)
        {
            generateSnappingPoints(snappingCoords, null, tolerance, controller, mode);
        }

        public void GenerateSnappingPoints(IDictionary<double, object> collection, double tolerance, DrawingController controller, SnappingMode mode)
        {
            generateSnappingPoints(collection.Keys.ToList(), collection.Values.ToList(), tolerance, controller, mode);
        }

        private void generateSnappingPoints(List<double> snappingCoords, List<object> snappingObjects, double tolerance, DrawingController controller, SnappingMode mode)
        {
            _snapOffsets.Clear();

            double snapPos = 0;
            double minCatchPos = 0;
            double maxCatchPos = 0;
            SnapOffset snapOffset;
            double screenTolerance = controller.DrawingScalingFactor * tolerance;
            if (screenTolerance < MinScreenTolerance)
                screenTolerance = MinScreenTolerance;
            if (screenTolerance > MaxScreenTolerance)
                screenTolerance = MaxScreenTolerance;

            Object snappingObj = null;

            if (snappingCoords.Count == 1) //special case.
            {
                snapPos = snappingCoords[0];
                minCatchPos = snapPos - screenTolerance;
                maxCatchPos = snapPos + screenTolerance;

                snappingObj = snappingObjects == null ? null : snappingObjects[0];
                snapOffset = new SnapOffset(snappingObj, snapPos, minCatchPos, maxCatchPos);
                AddSnapOffset(snapOffset, true);
            }
            else
            {
                for (int i = 0; i < snappingCoords.Count; i++)
                {
                    snapPos = snappingCoords[i];
                    if (mode == SnappingMode.CenterlinePriority)
                    {
                        if (i == 0)
                        {
                            minCatchPos = snapPos - double.MaxValue;
                            maxCatchPos = snapPos + (snappingCoords[i + 1] - snappingCoords[i]) / 2;
                        }
                        else if (i == snappingCoords.Count - 1)
                        {
                            minCatchPos = snapPos - (snappingCoords[i] - snappingCoords[i - 1]) / 2;
                            maxCatchPos = snapPos + double.MaxValue;
                        }
                        else
                        {
                            minCatchPos = snapPos - (snappingCoords[i] - snappingCoords[i - 1]) / 2;
                            maxCatchPos = snapPos + (snappingCoords[i + 1] - snappingCoords[i]) / 2 + screenTolerance;
                        }
                    }
                    else
                    {
                        if (i > 0 && i < snappingCoords.Count - 1 && Math.Abs(snappingCoords[i + 1] - snapPos) < screenTolerance)
                        {
                            minCatchPos = snapPos - (snappingCoords[i] - snappingCoords[i - 1]) / 2;
                            maxCatchPos = snapPos + (snappingCoords[i + 1] - snappingCoords[i]) / 2;
                        }
                        else
                        {
                            minCatchPos = snapPos - screenTolerance;
                            maxCatchPos = snapPos + screenTolerance;
                        }
                    }

                    snappingObj = snappingObjects == null ? null : snappingObjects[i];
                    snapOffset = new SnapOffset(snappingObj, snapPos, minCatchPos, maxCatchPos);
                    AddSnapOffset(snapOffset, true);
                }
            }
        }
    }
}
