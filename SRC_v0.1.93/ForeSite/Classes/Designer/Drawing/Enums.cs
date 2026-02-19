using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Drawing
{
    [Flags]
    public enum DrawingAxis
    {
        NONE = 0,
        X = 1,
        Y = 2,

        /// <summary>
        /// Equivalent of a Z-axis (i.e. could be used to determine stacking order of overlapping elements)
        /// </summary>
        ZOrder = 4
    }

    [Flags]
    public enum DrawingViewAlignment
    {
        UNDEFINED = 0x0,

        Top = 0x1,
        Bottom = 0x2,
        VerticalCenter = 0x4,

        Left = 0x8,
        Right = 0x10,
        HorizontalCenter = 0x20,
    }


    [Flags]
    public enum DrawingAxisDirection
    {
        NONE = 0x0,
        Top = 0x1,
        Bottom = 0x2,
        Left = 0x4,
        Right = 0x8,
        ZOrderUp = 0x10,
        ZOrderDown = 0x20
    }

    [Flags]
    public enum DrawingElementState
    {
        ALL = -1,
        UNDEFINED = 0,
        Inactive = 1,
        Active = 2,
        Selected = 4,
        MouseOver = 8,
        SelectedOrange = 16,  //These additional ones are used by layers such as the all layer to mark a selection that when upon changed will also affect other joined walls
        MouseOverOrange = 32
    }

    public enum DrawingLineStyle
    {
        NONE = 0,
        Outline = 1,
        HiddenDetail = 2,
        RoofOutline = 3,
        CenterLine = 4,
        ThickOutline = 5,
        ThickRoofOutline = 6,
        SectionBoundary = 7,
        FineDetail = 8,
    }


    public enum DrawingMode
    {
        /// <summary>
        /// Specifies that the drawing should be rendered as a "wireframe", where 
        /// the outlines of obscured planes show through planes in front
        /// </summary>
        Wireframe = 1,

        /// <summary>
        /// Specifies that the drawing should be rendered as a line drawing with 
        /// no fill colours shown
        /// </summary>
        LineDrawing = 2,

        /// <summary>
        /// Specifies that the drawing should be rendered as a line drawing with 
        /// solid colour shading applied in selected areas. This is different to a 
        /// "FilledDrawing" which will render the actual material colours throughout 
        /// the drawing.
        /// </summary>
        LineDrawingWithShading = 3,

        /// <summary>
        /// Specifies that the planes in the drawing should be rendered shaded 
        /// according to their FillColor property.
        /// </summary>
        FilledDrawing = 4
    }

    public enum DrawingOutputMode
    {
        OutputModeInteractive = 1,
        OutputModePrinting = 2
    }

}
