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
    public class DrawingSnapGrid
    {
        private DrawingAxisSnapOffsets _xOffsets = new DrawingAxisSnapOffsets();
        private DrawingAxisSnapOffsets _yOffsets = new DrawingAxisSnapOffsets();

        private Dictionary<Point, Object> _intersectionData = new Dictionary<Point, Object>();

        public DrawingSnapGrid()
        {
        }

        public void AddSnapIntersection(Point point, Rect snapRegion, Object data)
        {
            SnapOffset snapOffset;
            bool ignorIfOverlapWithExisting = true;

            //Check for double entries, eg, the middle of the building
            if (_intersectionData.ContainsKey(point))
            {
                Object existingData = null;
                _intersectionData.TryGetValue(point, out existingData);
                if (existingData == data)
                    return;
                else if (existingData != null)
                    throw new Exception("Key already exist in the snap dictionary but the value is different!");
                else //it was null, delete the old key value pair
                    _intersectionData.Remove(point);
            }

            //For X Axis
            snapOffset = new SnapOffset(point.X, snapRegion.Left, snapRegion.Right);
            _xOffsets.AddSnapOffset(snapOffset, ignorIfOverlapWithExisting);

            //For Y Axis
            snapOffset = new SnapOffset(point.Y, snapRegion.Top, snapRegion.Bottom);
            _yOffsets.AddSnapOffset(snapOffset, ignorIfOverlapWithExisting);

            //Dictionary
            _intersectionData.Add(point, data);
        }


        public Point GetSnappedPoint(Point mousePoint, out Object data, out bool xSnapped, out bool ySnapped)
        {
            data = null;
            Point snappedPoint = mousePoint;

            snappedPoint.X = _xOffsets.GetSnappedCoord(snappedPoint.X, out xSnapped);
            snappedPoint.Y = _yOffsets.GetSnappedCoord(snappedPoint.Y, out ySnapped);

            _intersectionData.TryGetValue(snappedPoint, out data);

            return snappedPoint;
        }

        public Point GetSnappedPoint(Point mousePos)
        {
            Object dummydata;
            bool dummyBoolX;
            bool dummyBoolY;
            return GetSnappedPoint(mousePos, out dummydata, out dummyBoolX, out dummyBoolY);
        }
    }
}
