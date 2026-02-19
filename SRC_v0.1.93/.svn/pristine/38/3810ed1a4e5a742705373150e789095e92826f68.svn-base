using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Drawing
{
    /// <summary>
    /// The PlaneStack is a collection of planes, arranged into "tiers" based on their 
    /// "depth". Planes at the same depth are grouped into a single tier.
    /// </summary>
    public class PlaneStack : SortedList<int, List<Plane>>
    {
        private int planeCount;

        public PlaneStack()
            : base()
        {
        }

        public PlaneStack(int capacity)
            : base(capacity)
        {
        }

        /// <summary>
        /// Gets the total number of planes in the stack, across all depth tiers
        /// </summary>
        public int PlaneCount { get { return planeCount; } }

        /// <summary>
        /// Add a plane to the collection
        /// </summary>
        /// <param name="plane"></param>
        public void AddPlane(Plane plane)
        {
            // STEP 1: Check input and abort if there is nothing to do
            if (plane == null)
                return;

            // STEP 2: Get, or create a depth-based "tier" for the new plane.
            List<Plane> planesAtDepth = null;

            if (!this.TryGetValue(plane.Depth, out planesAtDepth))
            {
                // There are no existing planes at the same depth as the one being 
                // added. We'll need to create a "tier" for our new plane.
                planesAtDepth = new List<Plane>();
                this.Add(plane.Depth, planesAtDepth);
            }

            // STEP 3: Add the new plane to the tier
            planesAtDepth.Add(plane);
            planeCount++;
        }

        /// <summary>
        /// Gets the specified plane, in the specified "tier"
        /// </summary>
        /// <param name="depth"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public Plane GetPlane(int depth, int index)
        {
            List<Plane> planesAtDepth = null;

            if (this.TryGetValue(depth, out planesAtDepth))
            {
                return planesAtDepth[index];
            }
            
            return null;
        }

        /// <summary>
        /// Adds every plane in this collection to the specified DrawingCanvas
        /// </summary>
        /// <param name="drawingController"></param>
        public void AppendAllPlanesToDrawing(DrawingController drawingController)
        {
            foreach (KeyValuePair<int, List<Plane>> tierKeyValue in this)
            {
                foreach (Plane plane in tierKeyValue.Value)
                {
                    if(plane.AddToDrawing)
                        drawingController.AddDrawingElement(plane);
                }
            }
        }
    }
}
