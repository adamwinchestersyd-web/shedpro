using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;

using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Resolv.WPF;

namespace ForeSite.Designer.ViewModel
{

    public enum DrawingView
    {
        Plan,
        Ortho
    }

    /// <summary>
    /// Apex Bracket Geometry (calculates all points for an apex bracket to suit 
    /// a specific rafter size at a given origin point)
    /// </summary>
    public sealed class ApexBracketGeometry
    {
        #region Constructors

        public ApexBracketGeometry(PortalFrame portalFrame)
        {
            // STEP 1: Validate Arguments
                if (portalFrame == null)
                    throw new ArgumentNullException("portalFrame");

                var building = portalFrame.Building;
                if (building == null)
                    throw new ArgumentException("portalFrame passed to ApexBracketGeometry constructor is not correctly initialised as part of a building model");

            // STEP 2: Get parameters for initialisation
                double rafterXOrigin = portalFrame.Offset + (building.FramingProfileBreadth / 2);
                double rafterTopYAtApex = building.RafterTopYAtApex;
                var origin = new ModelPoint(rafterXOrigin, rafterTopYAtApex, 0);

            // STEP 3: Initialise geometry using parameters
                this.DoInitialize(origin, building.RoofPitchDegrees, building.RafterProfileDepth, building.RafterProfileBreadth, portalFrame.OpenFaceDirection);
        }


        public ApexBracketGeometry(ModelPoint origin, double roofPitch, double rafterProfileDepth, double rafterProfileBreadth, ModelAxisDirection openFaceDirection)
        {
            this.DoInitialize(origin, roofPitch, rafterProfileDepth, rafterProfileBreadth, openFaceDirection);
        }

        #endregion // Constructors



        private void DoInitialize(ModelPoint origin, double roofPitch, double rafterProfileDepth, double rafterProfileBreadth, ModelAxisDirection openFaceDirection)
        {
            const double HOLE1_OFFSET = 40;
            const double HOLE2_OFFSET = 300;
            const double BRACKET_LENGTH = HOLE2_OFFSET + 25;
            const double BRACKET_OVERLAP = 1;

            const double BRACKET_BOTTOM_LIP = 40;
            const double BRACKET_TOP_LIP = 40;

            // STEP 1: Calculate offsets / useful variables

            // Calculate X translation
            double xTransform = (double)openFaceDirection.GetAxisIncrement();   // -1 or + 1

            // Calculate distance from apex to end of rafter (measured along top of this.Bracket)
            double roofPitchRadians = roofPitch * (Math.PI / 180);
            double rafterOffset = Math.Tan(roofPitchRadians) * rafterProfileDepth;
            double bracketLength = (BRACKET_LENGTH + rafterOffset);

            // Calculate Open Face and Closed Face X-coordinates
            double openFaceX = origin.X + (((rafterProfileBreadth / 2) + BRACKET_OVERLAP) * xTransform);
            double closedFaceX = origin.X - (((rafterProfileBreadth / 2) + BRACKET_OVERLAP) * xTransform);

            // STEP 2: Create "key" points
            this.BracketApex = new ModelPoint(
                    closedFaceX,
                    origin.Y,
                    origin.Z
                );

            this.BracketTopFront = new ModelPoint(
                closedFaceX,
                origin.Y - (bracketLength * Math.Sin(roofPitchRadians)),
                origin.Z + (bracketLength * Math.Cos(roofPitchRadians))
                );

            this.BracketBottomFront = new ModelPoint(
                this.BracketTopFront.X,
                this.BracketTopFront.Y - (rafterProfileDepth * Math.Cos(roofPitchRadians)),
                this.BracketTopFront.Z - (rafterProfileDepth * Math.Sin(roofPitchRadians))
                );

            this.BracketTopRear = new ModelPoint(
                this.BracketTopFront.X,
                this.BracketTopFront.Y,
                origin.Z - (this.BracketTopFront.Z - origin.Z)
                );

            this.BracketBottomRear = new ModelPoint(
                this.BracketBottomFront.X,
                this.BracketBottomFront.Y,
                origin.Z - (this.BracketBottomFront.Z - origin.Z)   // Mirrored along the Z axis around the origin
                );

            // Open face lip bottom vertices (angle of roof pitch carries on around 90 degree "fold").
            this.BracketBottomLipFrontBottom = new ModelPoint(
                openFaceX,
                this.BracketBottomFront.Y,
                this.BracketBottomFront.Z - ((rafterProfileBreadth + (2 * BRACKET_OVERLAP)) * Math.Tan(roofPitchRadians))
                );

            this.BracketBottomLipRearBottom = new ModelPoint(
                openFaceX,
                this.BracketBottomRear.Y,
                this.BracketBottomRear.Z + ((rafterProfileBreadth + (2 * BRACKET_OVERLAP)) * Math.Tan(roofPitchRadians))
                );

            // Open face lip top vertices
            this.BracketBottomLipFrontTop = new ModelPoint(
                openFaceX,
                this.BracketBottomLipFrontBottom.Y + BRACKET_BOTTOM_LIP,
                this.BracketBottomLipFrontBottom.Z - (BRACKET_BOTTOM_LIP * Math.Tan(roofPitchRadians))
                );

            this.BracketBottomLipRearTop = new ModelPoint(
                openFaceX,
                this.BracketBottomLipRearBottom.Y + BRACKET_BOTTOM_LIP,
                this.BracketBottomLipRearBottom.Z + (BRACKET_BOTTOM_LIP * Math.Tan(roofPitchRadians))
                );

            // Top Lip inner corner vertices (top lip folds have a 45 degree "chamfer")
            this.BracketTopLipFrontInner = new ModelPoint(
                closedFaceX - (BRACKET_TOP_LIP * xTransform),
                origin.Y - (Math.Sin(roofPitchRadians) * BRACKET_TOP_LIP),
                origin.Z + (Math.Cos(roofPitchRadians) * BRACKET_TOP_LIP)
                );

            this.BracketTopLipRearInner = new ModelPoint(
                this.BracketTopLipFrontInner.X,
                this.BracketTopLipFrontInner.Y,
                origin.Z - (this.BracketTopLipFrontInner.Z - origin.Z)   // Mirrored along the Z axis around the origin
                );


            this.OpenFaceDirection = openFaceDirection;
            this.Origin = origin;
            this.RafterProfileBreadth = RafterProfileBreadth;
            this.RafterProfileDepth = RafterProfileDepth;
            this.RoofPitch = roofPitch;
        }


        public ModelAxisDirection OpenFaceDirection { get; private set; }
        public ModelPoint Origin { get; private set; }
        public double RoofPitch { get; private set; }
        public double RafterProfileDepth { get; private set; }
        public double RafterProfileBreadth { get; private set; }

        public ModelPoint BracketApex { get; private set; }
        public ModelPoint BracketTopFront { get; private set; }
        public ModelPoint BracketBottomFront { get; private set; }
        public ModelPoint BracketTopRear { get; private set; }
        public ModelPoint BracketBottomRear { get; private set; }
        public ModelPoint BracketBottomLipFrontBottom { get; private set; }
        public ModelPoint BracketBottomLipRearBottom { get; private set; }
        public ModelPoint BracketBottomLipFrontTop { get; private set; }
        public ModelPoint BracketBottomLipRearTop { get; private set; }
        public ModelPoint BracketTopLipFrontInner { get; private set; }
        public ModelPoint BracketTopLipRearInner { get; private set; }
    }


    /// <summary>
    /// Helper Class for generating commonly used 3D "shapes", such as framing steel
    /// </summary>
    public static class ModelShapes
    {
        public static ModelPlane[] BuildBargeCap(Component component, LFlashing profile, ModelPoint roofInnerOutsideTop, ModelPoint roofOuterOutsideTop, ModelAxisDirection end, DrawingLayer drawingLayer, Color fillColor, DrawingLineStyle outlineStyle)
        {
            if (end.GetAxis() != ModelAxis.X)
                throw new ArgumentOutOfRangeException("end");

            if (roofInnerOutsideTop.X != roofOuterOutsideTop.X)
                throw new InvalidOperationException("Cannot call ModelShapes.BuildBargeCap with points that havbe different X components");

            //var roofEndOffset = this.Building.RoofEndOverhangSize * (double)end.GetAxisIncrement();
            var roofPitchRadians = Math.Atan2(Math.Abs(roofInnerOutsideTop.Y - roofInnerOutsideTop.Y), Math.Abs(roofInnerOutsideTop.Z - roofInnerOutsideTop.Z));
            var bargeCapYHeight = profile.ProfileDepth * Math.Cos(roofPitchRadians);

            double roofOuterOrientation = roofOuterOutsideTop.Z > roofInnerOutsideTop.Z ? 1 : -1;

            var insideXOffset = (double)end.AtHorizontalAngle(180).GetAxisIncrement() * profile.ProfileBreadth;

            var ptInnerOutsideTop = new ModelPoint(roofInnerOutsideTop.X , roofInnerOutsideTop.Y , roofInnerOutsideTop.Z);
            var ptOuterOutsideTop = new ModelPoint(roofOuterOutsideTop.X, roofOuterOutsideTop.Y, roofOuterOutsideTop.Z + (2.0 * roofOuterOrientation));

            var result = new ModelPlane[2];

            // End (Vertical) Face
            result[0] =
                new ModelPlane(
                    new ModelPoint[] {
                        ptInnerOutsideTop,
                        new ModelPoint(ptInnerOutsideTop.X, ptInnerOutsideTop.Y - bargeCapYHeight, ptInnerOutsideTop.Z), 
                        new ModelPoint(ptOuterOutsideTop.X, ptOuterOutsideTop.Y - bargeCapYHeight, ptOuterOutsideTop.Z), 
                        ptOuterOutsideTop
                    },
                    new Vector3D((double)end.GetAxisIncrement(), 0, 0),
                    ModelPlaneVisibility.VisibleAllDirections,
                    component,
                    drawingLayer, true, fillColor, outlineStyle
                );

            // Top Face
            var ptInnerInsideTop = new ModelPoint(ptInnerOutsideTop.X + insideXOffset, ptInnerOutsideTop.Y, ptInnerOutsideTop.Z);
            result[1] =
                new ModelPlane(
                    new ModelPoint[] {
                        ptOuterOutsideTop,
                        ptInnerOutsideTop,
                        ptInnerInsideTop, 
                        new ModelPoint(ptOuterOutsideTop.X + insideXOffset, ptOuterOutsideTop.Y, ptOuterOutsideTop.Z), 
                    },
                    new Vector3D(0.0, 1.0, roofOuterOrientation),
                    ModelPlaneVisibility.SingleSided,
                    component,
                    drawingLayer, true, fillColor, outlineStyle
                );

            // RETURN: Barge Cap flashing
            return result;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="component"></param>
        /// <param name="drawingLayer"></param>
        /// <param name="gutterProfile"> </param>
        /// <param name="origin"></param>
        /// <param name="orientation"></param>
        /// <param name="length"></param>
        /// <param name="fillColor"></param>
        /// <returns></returns>
        public static ModelPlane[] BuildGutter(Component component, DrawingLayer drawingLayer, Guttering gutterProfile, ModelPoint origin, ModelAxisDirection orientation, double length, Color fillColor)
        {
            if (gutterProfile == null)
                return null;

            var result = new ModelPlane[4];

            double zOffset = 0;
            int zRot = 0;
            if (orientation == ModelAxisDirection.Front)
            {
                zOffset = gutterProfile.ProfileBreadth;
                zRot = 1;
            }
            else if (orientation == ModelAxisDirection.Rear)
            {
                zOffset = -gutterProfile.ProfileBreadth;
                zRot = -1;
            }

            double gutterHeight = gutterProfile.ProfileDepthRear;
            double gutterFaceHeight = gutterProfile.ProfileDepthFront;


            // Gutter Face
            result[0] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(origin.X, origin.Y + (gutterFaceHeight - gutterHeight), origin.Z + zOffset),
                            new ModelPoint(origin.X + length, origin.Y + (gutterFaceHeight - gutterHeight), origin.Z + zOffset),
                            new ModelPoint(origin.X + length, origin.Y - gutterHeight, origin.Z + zOffset),
                            new ModelPoint(origin.X, origin.Y - gutterHeight, origin.Z + zOffset)
                        },
                        new Vector3D(0, 0, zRot),
                        ModelPlaneVisibility.DoubleSided | ModelPlaneVisibility.VisibleEdges,
                        component, drawingLayer, true, fillColor, DrawingLineStyle.Outline
                    );

            // Gutter Bottom
            result[1] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(origin.X, origin.Y - gutterHeight, origin.Z + zOffset),
                            new ModelPoint(origin.X + length, origin.Y - gutterHeight, origin.Z + zOffset),
                            new ModelPoint(origin.X + length, origin.Y - gutterHeight, origin.Z),
                            new ModelPoint(origin.X, origin.Y - gutterHeight, origin.Z)
                        },
                    new Vector3D(0, 1, 0),
                    ModelPlaneVisibility.DoubleSided,
                    component, drawingLayer, true, fillColor, DrawingLineStyle.Outline
                );

            // Gutter Left End
            result[2] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(origin.X, origin.Y - gutterHeight, origin.Z),
                            new ModelPoint(origin.X, origin.Y - gutterHeight, origin.Z + zOffset),
                            new ModelPoint(origin.X, origin.Y, origin.Z + zOffset),
                            new ModelPoint(origin.X, origin.Y, origin.Z),
                        },
                    new Vector3D(-1, 0, 0),
                    ModelPlaneVisibility.SingleSided,
                    component, drawingLayer, true, fillColor, DrawingLineStyle.Outline
                );

            // Gutter Right End
            result[3] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(origin.X + length, origin.Y - gutterHeight, origin.Z),
                            new ModelPoint(origin.X + length, origin.Y - gutterHeight, origin.Z + zOffset),
                            new ModelPoint(origin.X + length, origin.Y, origin.Z + zOffset),
                            new ModelPoint(origin.X + length, origin.Y, origin.Z),
                        },
                    new Vector3D(1, 0, 0),
                    ModelPlaneVisibility.SingleSided,
                    component, drawingLayer, true, fillColor, DrawingLineStyle.Outline
                );

            // RETURN: Array of gutter model planes
            return result;
        }



        /// <summary>
        /// Adds a rectangular pattern of lines representing corrugated sheeting. The lines may 
        /// be oriented horizontally or vertically, or on an angle by varying the topY/bottomY 
        /// and topDepth/bottomDepth parameters. However, lines are always at 90 degrees to 
        /// the specified axis (they cannot be slanted with respect to the axis they are 
        /// distributed along).
        /// </summary>
        /// <param name="target"></param>
        /// <param name="hAxis"></param>
        /// <param name="hCoordAlignment">Reference coordinate for alignment of profile with other model planes. This is a coordinate anywhere in the  </param>
        /// <param name="hCoord"></param>
        /// <param name="hMaxCoord"></param>
        /// <param name="topYCoord"></param>
        /// <param name="topDepthCoord"></param>
        /// <param name="bottomYCoord"></param>
        /// <param name="bottomDepthCoord"></param>
        /// <param name="sheetingProfileWidth"></param>
        /// <param name="sheetingCapWidth"></param>
        public static void BuildVerticalSheetingProfileLines(ModelPlane target, ModelAxis hAxis, double hCoordAlignment, ref double hCoord, double hMaxCoord, double topYCoord, double topDepthCoord, double bottomYCoord, double bottomDepthCoord, double sheetingProfileWidth, double sheetingCapWidth)
        {

            var hMinCoord = hCoord;

            // STEP 1: Determine starting coordinate
                if (!hCoordAlignment.IsEqualToModelDimension(hCoord))
                {
                    double multiple = Math.Ceiling((hMinCoord - hCoordAlignment) / sheetingProfileWidth);
                    hCoord = hCoordAlignment + (multiple * sheetingProfileWidth);
                }

            // STEP 2: Iterate between pair of H coordinates specified, adding vertical lines 
            //         at regular intervals
                while (hCoord < hMaxCoord + sheetingProfileWidth)
                {
                    // Add line for the "right" side of the sheeting profile - provided it is in-bounds
                        if (hCoord <= hMaxCoord)
                        {
                            ModelPoint line1Top = new ModelPoint(hAxis, hCoord, topYCoord, topDepthCoord);
                            ModelPoint line1Bottom = new ModelPoint(hAxis, hCoord, bottomYCoord, bottomDepthCoord);

                            // Add a pair of profile lines
                            target.AddLine(
                                    new ModelPoint[] { line1Top, line1Bottom },
                                    DrawingLineStyle.FineDetail,
                                    false
                                );                            
                        }

                    // Add second line for sheeting cap to "left" of profile line, provided it is in-bounds
                        if ((hCoord - sheetingCapWidth) >= hMinCoord)
                        {
                            ModelPoint line2Top = new ModelPoint(hAxis, hCoord - sheetingCapWidth, topYCoord, topDepthCoord);
                            ModelPoint line2Bottom = new ModelPoint(hAxis, hCoord - sheetingCapWidth, bottomYCoord, bottomDepthCoord);

                            target.AddLine(
                                    new ModelPoint[] { line2Top, line2Bottom },
                                    DrawingLineStyle.FineDetail,
                                    false
                                );
                        }

                    // Move to next "ridge" in sheet
                    hCoord += sheetingProfileWidth;
                }
        }




        public static ModelPlane[] BuildCylinder(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double radius, int faces, Color endFillColor, Color sideFillColor, double ribSpacing = 0.0)
        {
            ModelPlane[] result = new ModelPlane[2 + faces];

            // STEP 1: Calculate points around X/Y axes
                ModelPoint[] originDiscPoints = BuildDiscPoints(origin, radius, faces);

            result[0] = new ModelPlane(
                points: originDiscPoints,
                faceDirection:ModelAxisDirection.Rear, 
                visibilityOptions:ModelPlaneVisibility.SingleSided, 
                component:component,
                drawingLayer:drawingLayer,
                obscuresPlanesBehind:true,
                fillColor: endFillColor, 
                outlineStyle:DrawingLineStyle.Outline
                );


            result[1] = new ModelPlane(
                points: BuildDiscPoints(new ModelPoint(origin.X, origin.Y, origin.Z + length), radius, faces),
                faceDirection: ModelAxisDirection.Front,
                visibilityOptions: ModelPlaneVisibility.SingleSided,
                component: component,
                drawingLayer: drawingLayer,
                obscuresPlanesBehind: true,
                fillColor: endFillColor,
                outlineStyle: DrawingLineStyle.Outline
                );


            for (int i = 0; i < originDiscPoints.Length - 1; i++)
            {
                ModelPoint point1 = originDiscPoints[i];
                ModelPoint point2 = originDiscPoints[i + 1];
                ModelPoint faceDirectionTarget = originDiscPoints[i + 1];
                faceDirectionTarget.RotateOnAxis(point1, ModelAxis.Z, -90);
                Vector3D faceDirection = faceDirectionTarget.Subtract(point1);

                result[2 + i] = new ModelPlane(
                    points:new ModelPoint[]
                    {
                        point1,
                        point2,
                        new ModelPoint(point2.X, point2.Y, origin.Z + length), 
                        new ModelPoint(point1.X, point1.Y, origin.Z + length) 
                    },
                    faceDirection: faceDirection,
                    visibilityOptions:ModelPlaneVisibility.SingleSided, 
                    component:component,
                    drawingLayer:drawingLayer,
                    obscuresPlanesBehind:true,
                    fillColor: sideFillColor
                );
                result[2 + i].AddLine(
                    points:new ModelPoint[]
                    {
                        point1,
                        point2
                    },
                    lineStyle:DrawingLineStyle.Outline, 
                    closePath:false
                );

                result[2 + i].AddLine(
                    points: new ModelPoint[]
                    {
                        new ModelPoint(point2.X, point2.Y, origin.Z + length), 
                        new ModelPoint(point1.X, point1.Y, origin.Z + length) 
                    },
                    lineStyle: DrawingLineStyle.Outline,
                    closePath: false
                );

                if (ribSpacing > 0.0)
                {
                    double ribLengthFraction = faceDirection.Length / ribSpacing;
                    int ribSteps = Convert.ToInt32(Math.Truncate(ribLengthFraction));

                    for (int ribIdx = 0; ribIdx < ribSteps; ribIdx++ )
                    {
                        var ribPoint = new ModelPoint(
                            point1.X + ((point2.X - point1.X) / ribLengthFraction * ribIdx),
                            point1.Y + ((point2.Y - point1.Y) / ribLengthFraction * ribIdx),
                            point1.Z
                            );

                        result[2 + i].AddLine(
                            points: new ModelPoint[]
                            {
                                ribPoint,
                                new ModelPoint(ribPoint.X, ribPoint.Y, ribPoint.Z + length), 
                            },
                            lineStyle: DrawingLineStyle.FineDetail,
                            closePath: false
                        );

                    }
                }

            }


            return result;
        }


        public static ModelPoint[] BuildDiscPoints(ModelPoint origin, double radius, int faces)
        {
            ModelPoint[] circlePoints = new ModelPoint[faces + 1];
            double angleStep = (2 * Math.PI / faces);


            // Plot circle points, starting at "9 o'clock" from center and running clockwise
            for (int i = 0; i < circlePoints.Length; i++)
            {
                double angleRadians = angleStep * Convert.ToDouble(i);
                circlePoints[i] = new ModelPoint(
                    origin.X - (radius * Math.Cos(angleRadians)),
                    origin.Y + (radius * Math.Sin(angleRadians)),
                    origin.Z
                );
            }

            return circlePoints;
        }



        /// <summary>
        /// Builds a 2D model of a single length of Z-section steel, facing upwards and in the orientation shown 
        /// below when viewed from the top (top of 2d Y axis is Rear model direction)
        /// 
        /// <example>
        /// |--F---|     +----------origin point
        ///             /
        /// +------+   /     ---
        /// +      |  /       |
        ///        | /        |
        ///        +          Depth
        ///        |          |
        ///        |     +    |
        ///        +-----+   ---
        /// 
        ///        |--E--|
        /// </example>
        /// </summary>
        /// <param name="component"></param>
        /// <param name="drawingLayer"></param>
        /// <param name="origin"></param>
        /// <param name="length"></param>
        /// <param name="profileDepth"></param>
        /// <param name="profileE"></param>
        /// <param name="profileF"></param>
        /// <param name="profileLip"></param>
        /// <param name="fillColor"></param>
        /// <returns></returns>
        public static ModelPlane[] BuildZSectionPlan(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double profileDepth, double profileE, double profileF, double profileLip)
        {
            // STEP 1: Establish Coordinates
                double topY = origin.Y + (profileDepth / 2.0);
                double botY = origin.Y - (profileDepth / 2.0);

                double leftEdgeX = origin.X - profileF;
                double rightEdgeX = origin.X + profileE;

                double leftLipY = topY - profileLip;
                double rightLipY = botY + profileLip;

            // STEP 2: Generate Planes
                ModelPlane[] planes = new ModelPlane[1];

                planes[0] = new ModelPlane(
                    new ModelPoint[] {
                                new ModelPoint(leftEdgeX, botY, origin.Z),
                                new ModelPoint(leftEdgeX, topY, origin.Z),
                                new ModelPoint(rightEdgeX, topY, origin.Z),
                                new ModelPoint(rightEdgeX, botY, origin.Z)
                                },
                    ModelAxisDirection.Front, ModelPlaneVisibility.DoubleSided,
                    component, drawingLayer,
                    false, Colors.Transparent
                );
                planes[0].AddLine(
                    new ModelPoint[] {
                                new ModelPoint(leftEdgeX, leftLipY, origin.Z),
                                new ModelPoint(leftEdgeX, topY, origin.Z),
                                new ModelPoint(origin.X, topY, origin.Z),
                                new ModelPoint(origin.X, botY, origin.Z),
                                new ModelPoint(rightEdgeX, botY, origin.Z),
                                new ModelPoint(rightEdgeX, rightLipY, origin.Z)
                                },
                    DrawingLineStyle.Outline,
                    false
                    );

            // Lay the plane backwards "on its back"
            planes[0].RotateOnAxis(origin, ModelAxis.X, 90);

            // RETURN: Z-Section Model
            return planes;
        }




        /// <summary>
        /// Builds a 3D model of a single length of Z-section steel, horizontal from the origin point 
        /// with its length running along the Z axis. The Z section is oriented as follows (when 
        /// viewed from the Front).
        /// 
        /// The length of steel section projects forward from the origin point.
        /// 
        /// <example>
        /// |--F---|     +----------origin point
        ///             /
        /// +------+   /     ---
        /// +      |  /       |
        ///        | /        |
        ///        +          Depth
        ///        |          |
        ///        |     +    |
        ///        +-----+   ---
        /// 
        ///        |--E--|
        /// </example>
        /// </summary>
        /// <param name="component"></param>
        /// <param name="drawingLayer"></param>
        /// <param name="origin"></param>
        /// <param name="length"></param>
        /// <param name="profileDepth"></param>
        /// <param name="profileE"></param>
        /// <param name="profileF"></param>
        /// <param name="profileLip"></param>
        /// <param name="fillColor"></param>
        /// <returns></returns>
        public static ModelPlane[] BuildZSection(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double profileDepth, double profileE, double profileF, double profileLip, Color fillColor)
        {
            // STEP 1: Establish Coordinates
                double topY = origin.Y + (profileDepth / 2.0);
                double botY = origin.Y - (profileDepth / 2.0);

                double leftEdgeX = origin.X - profileF;
                double rightEdgeX = origin.X + profileE;

                double leftLipY = topY - profileLip;
                double rightLipY = botY + profileLip;

                double destZ = origin.Z + length;

            // STEP 2: Generate Planes
                ModelPlane[] planes = new ModelPlane[7];


                // 2a) Center "Spine" Face
                    planes[0] = new ModelPlane(
                        new ModelPoint[] {
                            new ModelPoint(origin.X, botY, origin.Z),
                            new ModelPoint(origin.X, topY, origin.Z),
                            new ModelPoint(origin.X, topY, destZ),
                            new ModelPoint(origin.X, botY, destZ)
                            },
                        ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                        component, drawingLayer,
                        true, fillColor, DrawingLineStyle.Outline
                    );

                // 2b) Bottom Right "E" Face
                    planes[1] = new ModelPlane(
                        new ModelPoint[] {
                        new ModelPoint(origin.X, botY, origin.Z),
                        new ModelPoint(rightEdgeX, botY, origin.Z),
                        new ModelPoint(rightEdgeX, botY, destZ),
                        new ModelPoint(origin.X, botY, destZ)
                        },
                        ModelAxisDirection.Bottom, ModelPlaneVisibility.DoubleSided,
                        component, drawingLayer,
                        true, fillColor, DrawingLineStyle.Outline
                    );

                // 2c) Right Lip
                    planes[2] = new ModelPlane(
                        new ModelPoint[] {
                        new ModelPoint(rightEdgeX, botY, origin.Z),
                        new ModelPoint(rightEdgeX, rightLipY, origin.Z),
                        new ModelPoint(rightEdgeX, rightLipY, destZ),
                        new ModelPoint(rightEdgeX, botY, destZ)
                        },
                        ModelAxisDirection.Right, ModelPlaneVisibility.DoubleSided,
                        component, drawingLayer,
                        true, fillColor, DrawingLineStyle.Outline
                    );

                // 2d) Top Left "F" Face
                    planes[3] = new ModelPlane(
                        new ModelPoint[] {
                        new ModelPoint(origin.X, topY, origin.Z),
                        new ModelPoint(leftEdgeX, topY, origin.Z),
                        new ModelPoint(leftEdgeX, topY, destZ),
                        new ModelPoint(origin.X, topY, destZ)
                        },
                        ModelAxisDirection.Top, ModelPlaneVisibility.DoubleSided,
                        component, drawingLayer,
                        true, fillColor, DrawingLineStyle.Outline
                    );
           
                // 2e) Left Lip
                    planes[4] = new ModelPlane(
                        new ModelPoint[] {
                        new ModelPoint(leftEdgeX, topY, origin.Z),
                        new ModelPoint(leftEdgeX, leftLipY, origin.Z),
                        new ModelPoint(leftEdgeX, leftLipY, destZ),
                        new ModelPoint(leftEdgeX, topY, destZ)
                        },
                        ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                        component, drawingLayer,
                        true, fillColor, DrawingLineStyle.Outline
                    );


                    planes[5] = new ModelPlane(
                        new ModelPoint[] {
                            new ModelPoint(leftEdgeX, botY, origin.Z),
                            new ModelPoint(leftEdgeX, topY, origin.Z),
                            new ModelPoint(rightEdgeX, topY, origin.Z),
                            new ModelPoint(rightEdgeX, botY, origin.Z)
                            },
                        ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                        component, drawingLayer,
                        false, Colors.Transparent
                    );
                    planes[5].AddLine(
                        new ModelPoint[] {
                            new ModelPoint(leftEdgeX, leftLipY, origin.Z),
                            new ModelPoint(leftEdgeX, topY, origin.Z),
                            new ModelPoint(origin.X, topY, origin.Z),
                            new ModelPoint(origin.X, botY, origin.Z),
                            new ModelPoint(rightEdgeX, botY, origin.Z),
                            new ModelPoint(rightEdgeX, rightLipY, origin.Z)
                            },
                        DrawingLineStyle.Outline, 
                        false
                        );

                    planes[6] = new ModelPlane(
                        new ModelPoint[] {
                            new ModelPoint(leftEdgeX, botY, destZ),
                            new ModelPoint(leftEdgeX, topY, destZ),
                            new ModelPoint(rightEdgeX, topY, destZ),
                            new ModelPoint(rightEdgeX, botY, destZ)
                            },
                        ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                        component, drawingLayer,
                        false, Colors.Transparent
                    );
                    planes[6].AddLine(
                        new ModelPoint[] {
                            new ModelPoint(leftEdgeX, leftLipY, destZ),
                            new ModelPoint(leftEdgeX, topY, destZ),
                            new ModelPoint(origin.X, topY, destZ),
                            new ModelPoint(origin.X, botY, destZ),
                            new ModelPoint(rightEdgeX, botY, destZ),
                            new ModelPoint(rightEdgeX, rightLipY, destZ)
                            },
                        DrawingLineStyle.Outline,
                        false
                        );

            // RETURN: Z-Section Model
            return planes;
        }


        /// <summary>
        /// <para>Builds a 3D model of a single length of C-section steel, horizontal from the origin point 
        /// with its length running along the Z axis. The C profile faces with the open end right.</para>
        /// <para>The length of steel section projects forward from the origin point.</para>
        /// </summary>
        /// <param name="component">Building component to link the planes to</param>
        /// <param name="drawingLayer">Drawing layer to place the planes on</param>
        /// <param name="origin">Origin point - this is taken to be one end of the length, in the exact center of the profile (i.e. breadth / 2 | depth / 2)</param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="profileDepth">Specifies the depth of the profile (i.e. the "vertical" dimension of the C)</param>
        /// <param name="profileBreadth">Specifies the breadth of the profile (i.e. the "horizontal" dimension of the C)</param>
        /// <param name="profileLip">Specifies the size of the "lip" on the open-face of the C</param>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <returns>An array of planes in the shape of a length of C-Section rolled steel</returns>
        public static ModelPlane[] BuildCSection(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double profileDepth, double profileBreadth, double profileLip, Color fillColor)
        {
            ModelPlane[] planes = new ModelPlane[7];

            // STEP 1: Establish offsets
                double closeFaceX = origin.X - (profileBreadth / 2);
                double openFaceX = origin.X + (profileBreadth / 2);

                double topY = origin.Y + (profileDepth / 2);
                double botY = origin.Y - (profileDepth / 2);

                double topLipY = topY - profileLip;
                double botLipY = botY + profileLip;

                double destZ = origin.Z + length;


            // STEP 2: Generate Planes
                // Side Closed Face
                planes[0] = new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint(closeFaceX, botY, origin.Z),
                        new ModelPoint(closeFaceX, topY, origin.Z),
                        new ModelPoint(closeFaceX, topY, destZ),
                        new ModelPoint(closeFaceX, botY, destZ)
                        },
                    ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                    component, drawingLayer, 
                    true, fillColor, DrawingLineStyle.Outline
                );

                // Top Face
                planes[1] = new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint(closeFaceX, topY, origin.Z),
                        new ModelPoint(openFaceX, topY, origin.Z),
                        new ModelPoint(openFaceX, topY, destZ),
                        new ModelPoint(closeFaceX, topY, destZ)
                        },
                    ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );

                // Bottom Face
                planes[2] = new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint(closeFaceX, botY, origin.Z),
                        new ModelPoint(openFaceX, botY, origin.Z),
                        new ModelPoint(openFaceX, botY, destZ),
                        new ModelPoint(closeFaceX, botY, destZ)
                        },
                    ModelAxisDirection.Bottom, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );


                // Open Face - Top Lip
                planes[3] = new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint(openFaceX, topY, origin.Z),
                        new ModelPoint(openFaceX, topLipY, origin.Z),
                        new ModelPoint(openFaceX, topLipY, destZ),
                        new ModelPoint(openFaceX, topY, destZ)
                        },
                    ModelAxisDirection.Right, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );

                // Open Face - Bottom Lip
                planes[4] = new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint(openFaceX, botY, origin.Z),
                        new ModelPoint(openFaceX, botLipY, origin.Z),
                        new ModelPoint(openFaceX, botLipY, destZ),
                        new ModelPoint(openFaceX, botY, destZ)
                        },
                    ModelAxisDirection.Right, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );


                // End - Source
                    planes[5] = new ModelPlane(
                        new ModelPoint[] {
                            new ModelPoint(openFaceX, topY, origin.Z),
                            new ModelPoint(openFaceX, botY, origin.Z),
                            new ModelPoint(closeFaceX, botY, origin.Z),
                            new ModelPoint(closeFaceX, topY, origin.Z)
                            },
                        ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                        component, drawingLayer,
                        false, Colors.Transparent
                    );

                    planes[5].AddLine(
                        new ModelPoint[] {
                            new ModelPoint(openFaceX, topLipY, origin.Z),
                            new ModelPoint(openFaceX, topY, origin.Z),
                            new ModelPoint(closeFaceX, topY, origin.Z),
                            new ModelPoint(closeFaceX, botY, origin.Z),
                            new ModelPoint(openFaceX, botY, origin.Z),
                            new ModelPoint(openFaceX, botLipY, origin.Z)
                        },
                        DrawingLineStyle.Outline,
                        false
                    );

                // End - Destination
                    planes[6] = new ModelPlane(
                        new ModelPoint[] {
                            new ModelPoint(openFaceX, topY, destZ),
                            new ModelPoint(openFaceX, botY, destZ),
                            new ModelPoint(closeFaceX, botY, destZ),
                            new ModelPoint(closeFaceX, topY, destZ)
                            },
                        ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                        component, drawingLayer,
                        false, Colors.Transparent
                    );

                    planes[6].AddLine(
                        new ModelPoint[] {
                            new ModelPoint(openFaceX, topLipY, destZ),
                            new ModelPoint(openFaceX, topY, destZ),
                            new ModelPoint(closeFaceX, topY, destZ),
                            new ModelPoint(closeFaceX, botY, destZ),
                            new ModelPoint(openFaceX, botY, destZ),
                            new ModelPoint(openFaceX, botLipY, destZ)
                        },
                        DrawingLineStyle.Outline,
                        false
                    );

            return planes;

            
        }

        /// <summary>
        /// Builds a 3D model of an GBP bracket
        /// </summary>
        /// <param name="Component"></param>
        /// <param name="DrawingLayer"></param>
        /// <param name="origin">Origin point - this is taken to be one end of the length, in the exact center of the profile (i.e. breadth / 2 | depth / 2)</param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="profileLength1">Specifies the depth of the profile - if viewed from side and the bracket is viewed as an 'L', this is the vertical side </param>
        /// <param name="profileLength2">Specifies the depth of the profile - if viewed from side and the bracket is viewed as an 'L', this is the horizontal side </param>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <returns>An array of planes in the shape of a length of C-Section rolled steel</returns>
        public static ModelPlane[] BuildGBPBracket(Component Component, DrawingLayer DrawingLayer, ModelPoint origin, double length, double profileLength1, double profileLength2, Color fillColor)
        {
            ModelPlane[] planes = new ModelPlane[4];

            // STEP 1: Establish offsets
            //Left and right are referenced to a side view of the bracket that makes it look like an "L"
            double LeftX = origin.X - (profileLength2 / 2); 
            double RightX = origin.X + (profileLength2 / 2);

            double topY = origin.Y + (profileLength1 / 2);
            double botY = origin.Y - (profileLength1 / 2);

            //double topLipY = topY - profileLip;
            //double botLipY = botY + profileLip;

            double destZ = origin.Z + length;


            // STEP 2: Generate Planes
            // Face 1 - this is the "|" part of the "L" profile
            planes[0] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(LeftX, botY, origin.Z),
                        new ModelPoint(LeftX, topY, origin.Z),
                        new ModelPoint(LeftX, topY, destZ),
                        new ModelPoint(LeftX, botY, destZ)
                        },
                ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                Component, DrawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // Face 2
            // Face 1 - this is the "_" part of the "L" profile
            planes[1] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(LeftX, botY, origin.Z),
                        new ModelPoint(RightX, botY, origin.Z),
                        new ModelPoint(RightX, botY, destZ),
                        new ModelPoint(LeftX, botY, destZ)
                        },
                ModelAxisDirection.Bottom, ModelPlaneVisibility.DoubleSided,
                Component, DrawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // End - Source
            planes[2] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(LeftX, topY, origin.Z),
                            new ModelPoint(LeftX, botY, origin.Z),
                            new ModelPoint(RightX, botY, origin.Z),
                            new ModelPoint(RightX, topY, origin.Z)
                            },
                ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                Component, DrawingLayer,
                false, Colors.Transparent
            );

            planes[2].AddLine(
                new ModelPoint[] {
                            new ModelPoint(LeftX, topY, origin.Z),
                            new ModelPoint(LeftX, botY, origin.Z),
                            new ModelPoint(RightX, botY, origin.Z),
                        },
                DrawingLineStyle.Outline,
                false
            );

            // End - Destination
            planes[3] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(LeftX, topY, destZ),
                            new ModelPoint(LeftX, botY, destZ),
                            new ModelPoint(RightX, botY, destZ),
                            new ModelPoint(RightX, topY, destZ)
                            },
                ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                Component, DrawingLayer,
                false, Colors.Transparent
            );

            planes[3].AddLine(
                new ModelPoint[] {
                            new ModelPoint(LeftX, topY, destZ),
                            new ModelPoint(LeftX, botY, destZ),
                            new ModelPoint(RightX, botY, destZ),
                        },
                DrawingLineStyle.Outline,
                false
            );

            return planes;


        }

        /// <summary>
        /// An AC bracket is a special GBP bracket with equal profile length
        /// </summary>
        /// <param name="Component"></param>
        /// <param name="DrawingLayer"></param>
        /// <param name="origin">Origin point - this is taken to be one end of the length, in the exact center of the profile (i.e. breadth / 2 | depth / 2)</param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="profileLength">Specifies the depth of the profile - if viewed from side and the bracket is viewed as an 'L', this is the vertical side </param>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <returns>An array of planes in the shape of a length of C-Section rolled steel</returns>
        public static ModelPlane[] BuildACBracket(Component Component, DrawingLayer DrawingLayer, ModelPoint origin, double length, double profileLength, Color fillColor)
        {
            return BuildGBPBracket(Component, DrawingLayer, origin, length, profileLength, profileLength, fillColor);
        }



        /// <summary>
        /// Creates an apex bracket.
        /// </summary>
        /// <param name="Component"></param>
        /// <param name="DrawingLayer"></param>
        /// <param name="origin">Point at the apex of the bracket (i.e. central, top vertex). X-coordinate should be in the center of the rafter profile</param>
        /// <param name="roofPitch">Roof pitch, in radians</param>
        /// <param name="openFaceDirection">Specifies whether the open face of the rafters face right, or left</param>
        /// <param name="profileDepth"></param>
        /// <param name="profileBreadth"></param>
        /// <param name="fillColor"></param>
        /// <returns>An array of planes in the shape of an Apex bracket</returns>
        public static ModelPlane[] BuildApexBracket(Component Component, DrawingLayer DrawingLayer, ModelPoint origin, double roofPitch, ModelAxisDirection openFaceDirection, double profileDepth, double profileBreadth, Color fillColor)
        {
            ApexBracketGeometry bracket = new ApexBracketGeometry(origin, roofPitch, profileDepth, profileBreadth, openFaceDirection);
            double xTransform = (double)openFaceDirection.GetAxisIncrement();   // -1 or + 1

            // STEP 3: Build Planes
                ModelPlane[] planes = new ModelPlane[5];

                // Bracket Face
                planes[0] = new ModelPlane(
                    new ModelPoint[] {
                        bracket.BracketApex,
                        bracket.BracketTopFront,
                        bracket.BracketBottomFront,
                        bracket.BracketBottomRear,
                        bracket.BracketTopRear
                    },
                    new Vector3D(xTransform * -1, 0,0), ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true, 
                    fillColor, DrawingLineStyle.Outline
                );


                // Bracket Bottom
                planes[1] = new ModelPlane(
                    new ModelPoint[] {
                        bracket.BracketBottomRear,
                        bracket.BracketBottomFront,
                        bracket.BracketBottomLipFrontBottom,
                        bracket.BracketBottomLipRearBottom
                    },
                    ModelAxisDirection.Bottom, ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );

                // Bracket Bottom Lip
                planes[2] = new ModelPlane(
                    new ModelPoint[] {
                        bracket.BracketBottomLipFrontBottom,
                        bracket.BracketBottomLipRearBottom,
                        bracket.BracketBottomLipRearTop,
                        bracket.BracketBottomLipFrontTop
                    },
                    new Vector3D(xTransform, 0,0), ModelPlaneVisibility.SingleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );


                // Bracket Top Lip - Front
                planes[3] = new ModelPlane(
                    new ModelPoint[] {
                        bracket.BracketApex,
                        bracket.BracketTopFront,
                        new ModelPoint(bracket.BracketTopLipFrontInner.X, bracket.BracketTopFront.Y, bracket.BracketTopFront.Z),
                        bracket.BracketTopLipFrontInner
                    },
                    ModelPlane.CalculateFaceDirection(bracket.BracketTopFront, bracket.BracketApex, bracket.BracketTopLipFrontInner),   // Vector pointing down/inward
                    ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );

                // Bracket Top Lip - Rear
                planes[4] = new ModelPlane(
                    new ModelPoint[] {
                        bracket.BracketApex,
                        bracket.BracketTopRear,
                        new ModelPoint(bracket.BracketTopLipRearInner.X, bracket.BracketTopRear.Y, bracket.BracketTopRear.Z),   
                        bracket.BracketTopLipRearInner
                    },
                    ModelPlane.CalculateFaceDirection(bracket.BracketTopLipRearInner, bracket.BracketApex, bracket.BracketTopRear),     // Vector pointing down/inward
                    ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );




            // RETURN: Planes representing an apex bracket.Bracket
            return planes;
        }


        /// <summary>
        /// Creates an knee bracket.
        /// </summary>
        /// <param name="Component"></param>
        /// <param name="DrawingLayer"></param>
        /// <param name="origin">Point at the intersection of inside of column and top of rafter. X-coordinate should be in the center of the rafter profile</param>
        /// <param name="columnHeight">Y position of the top of the column</param>
        /// <param name="roofPitch">Roof pitch, in degrees</param>
        /// <param name="openFaceDirection">Specifies whether the open face of the rafters face right, or left</param>
        /// <param name="position">Indicates whether the knee bracket is the front, or rear bracket</param>
        /// <param name="profileDepth"></param>
        /// <param name="profileBreadth"></param>
        /// <param name="fillColor"></param>
        /// <returns>An array of planes in the shape of a knee bracket</returns>
        public static ModelPlane[] BuildKneeBracket(Component Component, DrawingLayer DrawingLayer, ModelPoint origin, double roofPitch, double columnHeight, ModelAxisDirection openFaceDirection, ModelAxisDirection position, double profileDepth, double profileBreadth, Color fillColor)
        {
            const double RAFTER_HOLE1_OFFSET = 40;
            const double RAFTER_HOLE2_OFFSET = 300;
            const double RAFTER_BRACKET_LENGTH = RAFTER_HOLE2_OFFSET + 25;

            const double COLUMN_HOLE1_OFFSET = 77;
            const double COLUMN_HOLE2_OFFSET = (77 + 260);
            const double COLUMN_BRACKET_LENGTH = COLUMN_HOLE2_OFFSET + 25;

            const double BRACKET_OVERLAP = 1;

            const double BRACKET_BOTTOM_LIP = 40;
            const double BRACKET_TOP_LIP = 40;


            // STEP 1: Calculate offsets / useful variables
                // Convert degrees to radians
                double roofPitchRadians = roofPitch * (Math.PI / 180);

                // Calculate X translation
                double xTransform = 1;
                if (openFaceDirection == ModelAxisDirection.Left)
                {
                    xTransform = -1;
                }

                // Calculate Z translation
                double zTransform = 1;
                if (position == ModelAxisDirection.Rear)
                {
                    zTransform = -1;
                }

                // Calculate Open Face and Closed Face X-coordinates
                double openFaceX = origin.X + (((profileBreadth / 2) + BRACKET_OVERLAP) * xTransform);
                double closedFaceX = origin.X - (((profileBreadth / 2) + BRACKET_OVERLAP) * xTransform);

            // STEP 2: Calculate "key" points
                ModelPoint bracketInsideTop = new ModelPoint(
                    closedFaceX,
                    origin.Y + (RAFTER_BRACKET_LENGTH * Math.Sin(roofPitchRadians)),
                    origin.Z - (RAFTER_BRACKET_LENGTH * Math.Cos(roofPitchRadians) * zTransform)
                    );

                ModelPoint bracketInsideBottom = new ModelPoint(
                    bracketInsideTop.X,
                    bracketInsideTop.Y - (profileDepth * Math.Cos(roofPitchRadians)),
                    bracketInsideTop.Z - (profileDepth * Math.Sin(roofPitchRadians) * zTransform)
                    );

                ModelPoint bracketOutsideTop = new ModelPoint(
                    closedFaceX,
                    origin.Y - (profileDepth * Math.Sin(roofPitchRadians)),
                    origin.Z + (profileDepth * zTransform)
                    );

                ModelPoint bracketOutsideBottomOuter = new ModelPoint(
                    closedFaceX,
                    columnHeight - COLUMN_BRACKET_LENGTH,
                    origin.Z + (profileDepth * zTransform)
                    );

                ModelPoint bracketOutsideBottomInner = new ModelPoint(
                    closedFaceX,
                    columnHeight - COLUMN_BRACKET_LENGTH,
                    origin.Z
                    );

                // Calculate point for bottom corner of fold
                    double bracketBottomAngle = Math.Atan2(bracketInsideBottom.Y - bracketOutsideBottomInner.Y, Math.Abs(bracketOutsideBottomInner.Z - bracketInsideBottom.Z));
                    double bracketBottomChamfer = Math.Abs(closedFaceX - openFaceX) / Math.Tan(bracketBottomAngle);

                    ModelPoint bracketFoldOutsideBottom = new ModelPoint(
                        openFaceX,
                        bracketOutsideBottomInner.Y + Math.Sin(bracketBottomAngle) * bracketBottomChamfer,
                        bracketOutsideBottomInner.Z - (Math.Cos(bracketBottomAngle) * bracketBottomChamfer * zTransform)
                        );

                    // TODO: Need to calculate this point correctly (inside edge is not at 90 degrees to fold).
                    ModelPoint bracketFoldInsideBottom = new ModelPoint(
                        openFaceX, 
                        bracketInsideBottom.Y, 
                        bracketInsideBottom.Z
                        );

                    // Top outside corner of bottom lip
                    double bracketBottomLipOutsideChamferLength = BRACKET_BOTTOM_LIP / Math.Sin(bracketBottomAngle);    // Length of chamfer on bottom lip outside
                    ModelPoint bracketBottomLipTopOutside = new ModelPoint(
                        openFaceX,
                        bracketFoldOutsideBottom.Y + (Math.Sin(2 * bracketBottomAngle) * bracketBottomLipOutsideChamferLength),
                        bracketFoldOutsideBottom.Z - (Math.Cos(2 * bracketBottomAngle) * bracketBottomLipOutsideChamferLength * zTransform)
                        );

                    // Top inside corner of bottom lip
                    // TODO: Calculate this point correctly (inside edge is not at 90 degrees to fold)
                    double bracketBottomLipInsideAngle = (Math.PI / 2) - bracketBottomAngle - roofPitchRadians;     // 90 degrees less angle of bracket bottom - less roof pitch
                    double bracketBottomLipInsideChamferLength = BRACKET_BOTTOM_LIP / Math.Sin(bracketBottomLipInsideAngle + (2* roofPitchRadians));    // complimentary angle of bracket bottom plus roof pitch
                    ModelPoint bracketBottomLipTopInside = new ModelPoint(
                        openFaceX,
                        bracketFoldInsideBottom.Y + (Math.Sin(bracketBottomLipInsideAngle) * bracketBottomLipInsideChamferLength),
                        bracketFoldInsideBottom.Z + (Math.Cos(bracketBottomLipInsideAngle) * bracketBottomLipInsideChamferLength * zTransform) 
                        );
                    


            // STEP 3: Generate Planes
                ModelPlane[] planes = new ModelPlane[4];

                // Bracket Face
                planes[0] = new ModelPlane(
                    new ModelPoint[] {
                        bracketInsideTop,
                        bracketOutsideTop,
                        bracketOutsideBottomOuter,
                        bracketOutsideBottomInner,
                        bracketInsideBottom
                    },
                    new Vector3D(xTransform * -1, 0, 0),    // Face direction outward from frame
                    ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );

                // Bracket Bottom
                planes[1] = new ModelPlane(
                    new ModelPoint[] {
                        bracketOutsideBottomInner,
                        bracketInsideBottom,
                        bracketFoldInsideBottom,
                        bracketFoldOutsideBottom
                    },
                    ModelPlane.CalculateFaceDirection(bracketOutsideBottomInner, bracketInsideBottom, bracketFoldInsideBottom),    // Face direction downward and inward from bracket
                    ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );

                // Bracket Bottom Lip
                planes[2] = new ModelPlane(
                    new ModelPoint[] {
                        bracketBottomLipTopInside,
                        bracketBottomLipTopOutside,
                        bracketFoldOutsideBottom,
                        bracketFoldInsideBottom
                    },
                    ModelPlane.CalculateFaceDirection(bracketFoldOutsideBottom, bracketBottomLipTopOutside, bracketBottomLipTopInside),    // Face direction downward and inward from bracket
                    ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );

                // Bracket Top Lip
                ModelPoint bracketInsideTopLip = new ModelPoint(bracketInsideTop.X - (BRACKET_TOP_LIP * xTransform), bracketInsideTop.Y, bracketInsideTop.Z);
                ModelPoint bracketOutsideTopLip = new ModelPoint(bracketOutsideTop.X - (BRACKET_TOP_LIP * xTransform), bracketOutsideTop.Y, bracketOutsideTop.Z);
                planes[3] = new ModelPlane(
                    new ModelPoint[] {
                        bracketInsideTop,
                        bracketOutsideTop,
                        bracketOutsideTopLip,
                        bracketInsideTopLip
                    },
                    ModelPlane.CalculateFaceDirection(bracketInsideTop, bracketOutsideTop, bracketOutsideTopLip),    // Face direction downward and inward from bracket
                    ModelPlaneVisibility.DoubleSided,
                    Component, DrawingLayer, true,
                    fillColor, DrawingLineStyle.Outline
                );

                

           
            // RETURN: An array of planes in the shape of a knee bracket
            return planes;

        }


        /// <summary>
        /// Indices for faces generated by <seealso cref="BuildBox">BuildBox()</seealso> method
        /// </summary>
        public enum BoxFaceIndex : int
        {
            Rear = 0,
            Front = 1,
            Left = 2,
            Right = 3,
            Top = 4,
            Bottom = 5
        }

        /// <summary>
        /// Creates a box (comprised of six rectangular ModelPlanes) and appends it to this collection.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="?"></param>
        public static ModelPlane[] BuildBox(Component Component, DrawingLayer DrawingLayer, ModelPoint Corner1, ModelPoint Corner2, bool ObscuresPlanesBehind, Color FillColor, DrawingLineStyle OutlineStyle)
        {
            ModelPlane[] planes = new ModelPlane[6];

            // STEP 1: Determine minimum and maximum X, Y and Z coordinates, which can be 
            //         used to create a set of reliable vertices
                double x1 = Math.Min(Corner1.X, Corner2.X);
                double x2 = Math.Max(Corner1.X, Corner2.X);
                double y1 = Math.Min(Corner1.Y, Corner2.Y);
                double y2 = Math.Max(Corner1.Y, Corner2.Y);
                double z1 = Math.Min(Corner1.Z, Corner2.Z);
                double z2 = Math.Max(Corner1.Z, Corner2.Z);

            // STEP 2: Create model points for each of the (eight) box vertices
                ModelPoint pRearBottomLeft = new ModelPoint(x1, y1, z1);
                ModelPoint pRearTopLeft = new ModelPoint(x1, y2, z1);
                ModelPoint pRearBottomRight = new ModelPoint(x2, y1, z1);
                ModelPoint pRearTopRight = new ModelPoint(x2, y2, z1);

                ModelPoint pFrontBottomLeft = new ModelPoint(x1, y1, z2);
                ModelPoint pFrontTopLeft = new ModelPoint(x1, y2, z2);
                ModelPoint pFrontBottomRight = new ModelPoint(x2, y1, z2);
                ModelPoint pFrontTopRight = new ModelPoint(x2, y2, z2);

            // STEP 3: Add Sides
                // Rear Face
                    planes[(int)BoxFaceIndex.Rear] = new ModelPlane(
                        new ModelPoint[] {
                                    pRearBottomLeft,
                                    pRearBottomRight,
                                    pRearTopRight,
                                    pRearTopLeft
                                },
                        ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                        Component, DrawingLayer, ObscuresPlanesBehind, FillColor, OutlineStyle
                    );

                // Front Face
                    planes[(int)BoxFaceIndex.Front] = new ModelPlane(
                        new ModelPoint[] {
                                    pFrontBottomLeft,
                                    pFrontBottomRight,
                                    pFrontTopRight,
                                    pFrontTopLeft
                                },
                        ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                        Component, DrawingLayer, ObscuresPlanesBehind, FillColor, OutlineStyle
                    );

                // Left Face
                    planes[(int)BoxFaceIndex.Left] = new ModelPlane(
                        new ModelPoint[] {
                                    pFrontBottomLeft,
                                    pFrontTopLeft,
                                    pRearTopLeft,
                                    pRearBottomLeft
                                },
                        ModelAxisDirection.Left, ModelPlaneVisibility.SingleSided,
                        Component, DrawingLayer, ObscuresPlanesBehind, FillColor, OutlineStyle
                    );

                // Right Face
                    planes[(int)BoxFaceIndex.Right] = new ModelPlane(
                        new ModelPoint[] {
                                    pFrontBottomRight,
                                    pFrontTopRight,
                                    pRearTopRight,
                                    pRearBottomRight
                                },
                        ModelAxisDirection.Right, ModelPlaneVisibility.SingleSided,
                        Component, DrawingLayer, ObscuresPlanesBehind, FillColor, OutlineStyle
                    );

            // STEP 4: Add Top Face
                planes[(int)BoxFaceIndex.Top] = new ModelPlane(
                    new ModelPoint[] {
                                pFrontTopLeft,
                                pFrontTopRight,
                                pRearTopRight,
                                pRearTopLeft
                            },
                    ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                    Component, DrawingLayer, ObscuresPlanesBehind, FillColor, OutlineStyle
                );

            // STEP 5: Add Bottom Face
                planes[(int)BoxFaceIndex.Bottom] = new ModelPlane(
                    new ModelPoint[] {
                                pFrontBottomLeft,
                                pFrontBottomRight,
                                pRearBottomRight,
                                pRearBottomLeft
                            },
                    ModelAxisDirection.Bottom, ModelPlaneVisibility.SingleSided,
                    Component, DrawingLayer, ObscuresPlanesBehind, FillColor, OutlineStyle
                );

            // RETURN: Array of model planes, in the shape of a box
            return planes;
        }



        /// <summary>
        /// Builds a 3D model of a single length of TopHat steel
        /// </summary>
        /// <param name="component">Building component to link the planes to</param>
        /// <param name="drawingLayer">Drawing layer to place the planes on</param>
        /// <param name="origin">Origin point - this is taken to be one end of the length, in the exact center of the profile (i.e. breadth / 2 | depth / 2)</param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="profile">Specifies the attributes of the TopHat profile to render</param>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <returns>An array of planes in the shape of a length of C-Section rolled steel</returns>
        public static ModelPlane[] BuildTopHatSection(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, TopHatSteel profile, Color fillColor)
        {
            return BuildTopHatSection(component, drawingLayer, origin, length, profile.ProfileBreadthBase, profile.ProfileBreadthCrown, profile.ProfileLip, profile.ProfileDepth, fillColor);
        }



        /// <summary>
        /// Builds a 3D model of a single length of TopHat steel
        /// </summary>
        /// <param name="component">Building component to link the planes to</param>
        /// <param name="drawingLayer">Drawing layer to place the planes on</param>
        /// <param name="origin">Origin point - this is taken to be one end of the length, in the exact center of the profile (i.e. breadth / 2 | depth / 2)</param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="profileBreadth">Specifies the depth of the profile (i.e. the "vertical" dimension of the shape)</param>
        /// <param name="profileDepth">Specifies the breadth of the profile (i.e. the "horitontal" dimension of the shape)</param>
        /// <param name="flangeBreadth">Specifies the size of the brim, this SHOULD be less than the Profile profileDepth</param>
        /// <param name="crownBreadth">Specifies the size of the "top part" on the hat shape, this width SHOULD be less than the ProfileBrim</param>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <returns>An array of planes in the shape of a length of C-Section rolled steel</returns>
        public static ModelPlane[] BuildTopHatSection(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double profileBreadth, double crownBreadth, double flangeBreadth, double profileDepth, Color fillColor)
        {
            /*   
             *  Tophat Section Attributes
             * 
             *   | ProfileDepth
             *   +----------+
             *   |          |
             * 
             * 
             * 
             *   |                  --+-----------------------------+--
             *   |                    | FlangeBreadth               |
             *   +-----             --+---------------+--           |
             *         -----+       --+--             |             |
             *              |         |               |             |
             *              |         | CrownBreadth  | BaseBreadth | ProfileBreadth
             *              |         |               |             |
             *         -----+       --+--             |             |
             *   +-----             --+---------------+--           |
             *   |                    | FlangeBreadth               |
             *   |                  --+-----------------------------+--
             */



            if ((2 * flangeBreadth) >= profileBreadth)
                throw new ArgumentOutOfRangeException("flangeBreadth", "TopHat Flange Breadth must be smaller than half Profile Breadth");

            if (crownBreadth >= profileBreadth)
                throw new ArgumentOutOfRangeException("crownBreadth", "TopHat Crown Breadth must be smaller than Profile Breadth");

            var colorTop = fillColor.AdjustLightnessByAbsolute(0.125);
            var colorBottom = fillColor.AdjustLightnessByAbsolute(-0.125);

            var planes = new ModelPlane[9];

            // STEP 1: Establish coordinates
                double crownFaceX = origin.X - (profileDepth / 2);
                double baseFaceX = origin.X + (profileDepth / 2);

                double baseOuterTopY = origin.Y + (profileBreadth / 2);
                double baseOuterBotY = origin.Y - (profileBreadth / 2);

                double baseInnerTopY = baseOuterTopY - flangeBreadth;
                double baseInnerBotY = baseOuterBotY + flangeBreadth;

                double crownTopY = origin.Y + (crownBreadth / 2);
                double crownBotY = origin.Y - (crownBreadth / 2);

                double destZ = origin.Z + length;


            // STEP 2: Generate Planes
                // Crown face
                planes[0] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(crownFaceX, crownBotY, origin.Z),
                            new ModelPoint(crownFaceX, crownTopY, origin.Z),
                            new ModelPoint(crownFaceX, crownTopY, destZ),
                            new ModelPoint(crownFaceX, crownBotY, destZ)
                            },
                    ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                    component, drawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );

                // Top Flange Face
                planes[1] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(baseFaceX, baseInnerTopY, origin.Z),
                            new ModelPoint(baseFaceX, baseOuterTopY, origin.Z),
                            new ModelPoint(baseFaceX, baseOuterTopY, destZ),
                            new ModelPoint(baseFaceX, baseInnerTopY, destZ)
                            },
                    ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                    component, drawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );

                // Bottom Flange Face
                planes[2] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(baseFaceX, baseInnerBotY, origin.Z),
                            new ModelPoint(baseFaceX, baseOuterBotY, origin.Z),
                            new ModelPoint(baseFaceX, baseOuterBotY, destZ),
                            new ModelPoint(baseFaceX, baseInnerBotY, destZ)
                            },
                    ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                    component, drawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );


                // Top Face connecting Crown to Brim - light when viewed from "front" and dark when viewed from "rear"
                planes[3] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(crownFaceX, crownTopY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerTopY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerTopY, destZ),
                            new ModelPoint(crownFaceX, crownTopY, destZ)
                            },
                    ModelAxisDirection.Left | ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, colorTop, DrawingLineStyle.Outline
                );
                planes[4] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(crownFaceX, crownTopY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerTopY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerTopY, destZ),
                            new ModelPoint(crownFaceX, crownTopY, destZ)
                            },
                    ModelAxisDirection.Right | ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, colorBottom, DrawingLineStyle.Outline
                );

                // Bottom Face connecting Crown to Brim - dark when viewed from "front" and light when viewed from "rear"
                planes[5] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(crownFaceX, crownBotY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerBotY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerBotY, destZ),
                            new ModelPoint(crownFaceX, crownBotY, destZ)
                            },
                    ModelAxisDirection.Left | ModelAxisDirection.Bottom, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, colorBottom, DrawingLineStyle.Outline
                );
                planes[6] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(crownFaceX, crownBotY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerBotY, origin.Z),
                            new ModelPoint(baseFaceX, baseInnerBotY, destZ),
                            new ModelPoint(crownFaceX, crownBotY, destZ)
                            },
                    ModelAxisDirection.Right | ModelAxisDirection.Bottom, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    true, colorTop, DrawingLineStyle.Outline
                );


                // End - Source
                planes[7] = new ModelPlane(
                    new ModelPoint[] {
                                new ModelPoint(baseFaceX, baseOuterTopY, origin.Z),
                                new ModelPoint(baseFaceX, baseOuterBotY, origin.Z),
                                new ModelPoint(crownFaceX, baseOuterBotY, origin.Z),
                                new ModelPoint(crownFaceX, baseOuterTopY, origin.Z)
                                },
                    ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    false, Colors.Transparent
                );

                planes[7].AddLine(
                    new ModelPoint[] {
                                new ModelPoint(baseFaceX, baseOuterTopY, origin.Z),
                                new ModelPoint(baseFaceX, baseInnerTopY, origin.Z),
                                new ModelPoint(crownFaceX, crownTopY, origin.Z),
                                new ModelPoint(crownFaceX, crownBotY, origin.Z),
                                new ModelPoint(baseFaceX, baseInnerBotY, origin.Z),
                                new ModelPoint(baseFaceX, baseOuterBotY, origin.Z)
                            },
                    DrawingLineStyle.Outline,
                    false
                );

                // End - Destination
                planes[8] = new ModelPlane(
                    new ModelPoint[] {
                                new ModelPoint(baseFaceX, baseOuterTopY, destZ),
                                new ModelPoint(baseFaceX, baseOuterBotY, destZ),
                                new ModelPoint(crownFaceX, baseOuterBotY, destZ),
                                new ModelPoint(crownFaceX, baseOuterTopY, destZ)
                                },
                    ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                    component, drawingLayer,
                    false, Colors.Transparent
                );

                planes[8].AddLine(
                    new ModelPoint[] {
                                new ModelPoint(baseFaceX, baseOuterTopY, destZ),
                                new ModelPoint(baseFaceX, baseInnerTopY, destZ),
                                new ModelPoint(crownFaceX, crownTopY, destZ),
                                new ModelPoint(crownFaceX, crownBotY, destZ),
                                new ModelPoint(baseFaceX, baseInnerBotY, destZ),
                                new ModelPoint(baseFaceX, baseOuterBotY, destZ)
                            },
                    DrawingLineStyle.Outline,
                    false
                );

            return planes;


        }


        /// <summary>
        /// Builds a 3D model of a single length of L-section steel, oriented along the Z axis extending 
        /// forward from the origin - with the Breadth face facing down and the Depth face facing left.
        /// </summary>
        /// <param name="Component">Building component to link the planes to</param>
        /// <param name="DrawingLayer">Drawing layer to place the planes on</param>
        /// <param name="origin">Origin point - this is taken to be one end of the length, in the exact center of the profile</param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="profileBreadth">Specifies the breadth of the profile. This is the side of the L that will be oriented horizontally, facing downward </param>
        /// <param name="profileDepth">Specifies the depth of the profile. This is the side of the L that will be oriented vertically, facing left </param>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <param name="isDoubleSided"> </param>
        /// <returns>An array of planes in the shape of a length of L-Section rolled steel</returns>
        public static ModelPlane[] BuildOutsideLSection(Component Component, DrawingLayer DrawingLayer, ModelPoint origin, double length, double profileBreadth, double profileDepth, Color fillColor, bool isDoubleSided = false)
        {
            ModelPlane[] planes = new ModelPlane[4];

            // STEP 1: Establish offsets
            double leftX = origin.X - (profileBreadth / 2);
            double rightX = origin.X + (profileBreadth / 2);

            double topY = origin.Y + (profileDepth / 2);
            double botY = origin.Y - (profileDepth / 2);

            double destZ = origin.Z + length;

            ModelPlaneVisibility visibility = (isDoubleSided)
                ? ModelPlaneVisibility.DoubleSided 
                : ModelPlaneVisibility.SingleSided;


            // STEP 2: Generate Planes
                // Left Face
                planes[0] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(leftX, botY, origin.Z),
                            new ModelPoint(leftX, topY, origin.Z),
                            new ModelPoint(leftX, topY, destZ),
                            new ModelPoint(leftX, botY, destZ)
                            },
                    ModelAxisDirection.Left, visibility,
                    Component, DrawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );

                // Bottom Face
                planes[1] = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(leftX, botY, origin.Z),
                            new ModelPoint(rightX, botY, origin.Z),
                            new ModelPoint(rightX, botY, destZ),
                            new ModelPoint(leftX, botY, destZ)
                            },
                    ModelAxisDirection.Bottom, visibility,
                    Component, DrawingLayer,
                    true, fillColor, DrawingLineStyle.Outline
                );

                // End - Source
                planes[2] = new ModelPlane(
                    new ModelPoint[] {
                                new ModelPoint(rightX, topY, origin.Z),
                                new ModelPoint(rightX, botY, origin.Z),
                                new ModelPoint(leftX, botY, origin.Z),
                                new ModelPoint(leftX, topY, origin.Z)
                                },
                    ModelAxisDirection.Rear, visibility,
                    Component, DrawingLayer,
                    false, Colors.Transparent
                );

                planes[2].AddLine(
                    new ModelPoint[] {
                                new ModelPoint(leftX, topY, origin.Z),
                                new ModelPoint(leftX, botY, origin.Z),
                                new ModelPoint(rightX, botY, origin.Z),
                            },
                    DrawingLineStyle.Outline,
                    false
                );

                // End - Destination
                planes[3] = new ModelPlane(
                    new ModelPoint[] {
                                new ModelPoint(rightX, topY, destZ),
                                new ModelPoint(rightX, botY, destZ),
                                new ModelPoint(leftX, botY, destZ),
                                new ModelPoint(leftX, topY, destZ)
                                },
                    ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                    Component, DrawingLayer,
                    false, Colors.Transparent
                );

                planes[3].AddLine(
                    new ModelPoint[] {
                                new ModelPoint(leftX, topY, origin.Z),
                                new ModelPoint(leftX, botY, origin.Z),
                                new ModelPoint(rightX, botY, origin.Z),
                            },
                    DrawingLineStyle.Outline,
                    false
                );

            return planes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="component"></param>
        /// <param name="layer"></param>
        /// <param name="origin">A point on the outside edge of the flashing, at the horizontal minimum and the bottom 
        /// of the flashing (i.e. rearmost bottom corner of a head flashing on an end wall, or leftmost bottom 
        /// corner of a head flashing on a side wall).</param>
        /// <param name="length"></param>
        /// <param name="outsideHeight"></param>
        /// <param name="insideHeight"></param>
        /// <param name="thickness"></param>
        /// <param name="wallFaceDirection"></param>
        /// <param name="color"></param>
        /// <returns></returns>
        public static ModelPlane[] BuildOpeningHeadFlashing(Component component, DrawingLayer layer, ModelPoint origin, double length, double outsideHeight, double insideHeight, double thickness, ModelAxisDirection wallFaceDirection, Color color)
        {
            var modelOrigin = new ModelPoint(origin.X + (Math.Max(outsideHeight, insideHeight)/2.0), origin.Y + (thickness/2.0), origin.Z);

            // STEP 2: Generate model, in C position (when viewed from front). Outside vertical 
            //         edge will be on bottom and inside vertical edge on top.
                var result = BuildCFlashingOrtho(component, layer, color, modelOrigin, length, thickness, insideHeight, outsideHeight);

            // STEP 3: Rotate into U orientation (rather than C) (open side up)
                ModelPlane.RotateOnAxis(result, origin, ModelAxis.Z, 90.0);

            // STEP 4: Perform rotation into X axis (i.e. front or rear facing) 
            //         alignment if required
                if (wallFaceDirection.GetAxis() == ModelAxis.Z)
                    ModelPlane.RotateOnAxis(result, origin, ModelAxis.Y, -90.0);

            // STEP 5: "Mirror" the flashing if required
                switch (wallFaceDirection)
                {
                    case ModelAxisDirection.Left:
                        ModelPlane.RotateOnAxis(result, new ModelPoint(origin.X, origin.Y, origin.Z + (length / 2.0)), ModelAxis.Y, 180.0);
                        break;

                    case ModelAxisDirection.Front:
                        ModelPlane.RotateOnAxis(result, new ModelPoint(origin.X + (length / 2.0), origin.Y, origin.Z), ModelAxis.Y, 180.0);
                        break;
                }

            // RETURN: An array of planes modelling the Head flashing in the required direction
            return result;
        }


        public static ModelPlane[] BuildLFlashing(Component component, DrawingLayer layer, ModelPoint origin, double height, ModelAxisDirection direction, WallFlashingOrientation orientation, double breadth, double depth, Color color)
        {
            double profileBreadth;
            double profileDepth;
            double profileRotation;
            double profileXOffset;

            if (orientation == WallFlashingOrientation.RightHand)
            {
                profileBreadth = breadth;
                profileDepth = depth;
                profileRotation = 0.0;
                profileXOffset = profileBreadth / 2;
            } else
            {
                profileBreadth = depth;
                profileDepth = breadth;
                profileRotation = 90.0;
                profileXOffset = profileBreadth / 2;
            }


            // STEP 1: Build "normal" or "mirrored" L section in standard position (length along z 
            //         axis, |_ or _| from front: i.e. one face horizontal on bottom and the other 
            //         either left or right vertically)
                // Translate origin (at vertex of L) to flashing origin ("centrepoint" of L profile)
                var profileOrigin = new ModelPoint(
                    origin.X + profileXOffset,
                    origin.Y + (profileDepth / 2), 
                    origin.Z
                );

                // Build standard L with side dimensions swapped (breadth for depth) if we are 
                // going to "mirror"
                var result = BuildOutsideLSection(
                    component, 
                    layer,
                    profileOrigin, 
                    height, 
                    profileBreadth, 
                    profileDepth, 
                    color, 
                    isDoubleSided: true
                );

                // Mirror by rotating L 90 degrees (breadth and depth values were swapped previously)
                if (profileRotation > 0.0)
                    ModelPlane.Rotate(result, origin, profileRotation, 0.0, 0.0);
                    //ModelPlane.Rotate(result, profileOrigin, profileRotation, 0.0, 0.0);
            
            // STEP 2: Rotate the flashing into vertical position
                ModelPlane.Rotate(result, origin, 0.0, 0.0, 90.0);

            // STEP 3: Rotate the flashing into horizontal rotation
                var angle = (double)ModelAxisDirection.Front.GetHorizontalClockwiseAngleTo(direction);
                ModelPlane.Rotate(result, origin, 0.0, angle, 0.0);

            return result;
        }




        /*
        /// <summary>
        /// Builds a 3D model of a single length of WO Flashing in the shape of an "L" with
        /// EndCapSide on Left and SheetSide on Bottom
        /// </summary>
        /// <param name="component">Building component to link the planes to</param>
        /// <param name="drawingLayer">Drawing layer to place the planes on</param>
        /// <param name="origin">Origin point - this is the corner where sheet side meets the cap side </param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="sheetSideBreadth">Specifies the breadth of the sheetSide </param>
        /// <param name="capSideBreadth">Specifies the breadth of the capSide </param>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <returns>An array of planes in the shape of a length of L-Section rolled steel</returns>
        public static ModelPlane[] BuildWOFlashing(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double sheetSideBreadth, double capSideBreadth, Color fillColor)
        {
            double leftX = origin.X;
            double botY = origin.Y;

            double rightX = origin.X + sheetSideBreadth;
            double topY = origin.Y + capSideBreadth;
            

            double destZ = origin.Z + length;

            return BuildWOFlashingCommon(component, drawingLayer, fillColor, leftX, rightX, topY, botY, origin.Z, destZ);
        }

        /// <summary>
        /// Same as above but with SheetSide on Left and EndCapSide on Bottom
        /// </summary>
        public static ModelPlane[] BuildWOFlashingMirrored(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double sheetSideBreadth, double capSideBreadth, Color fillColor)
        {
            double leftX = origin.X;
            double botY = origin.Y;

            double rightX = origin.X + capSideBreadth;
            double topY = origin.Y + sheetSideBreadth;
            

            double destZ = origin.Z + length;

            return BuildWOFlashingCommon(component, drawingLayer, fillColor, leftX, rightX, topY, botY, origin.Z, destZ);
        }

        private static ModelPlane[] BuildWOFlashingCommon(Component component, DrawingLayer drawingLayer, Color fillColor, double leftX, double rightX, double topY, double botY, double orgZ, double destZ)
        {
            ModelPlane[] planes = new ModelPlane[4];

            // Left Face
            planes[0] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(leftX, botY, orgZ),
                        new ModelPoint(leftX, topY, orgZ),
                        new ModelPoint(leftX, topY, destZ),
                        new ModelPoint(leftX, botY, destZ)
                        },
                ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // Bottom Face
            planes[1] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(leftX, botY, orgZ),
                        new ModelPoint(rightX, botY, orgZ),
                        new ModelPoint(rightX, botY, destZ),
                        new ModelPoint(leftX, botY, destZ)
                        },
                ModelAxisDirection.Bottom, ModelPlaneVisibility.DoubleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // End - Source
            planes[2] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(rightX, topY, orgZ),
                            new ModelPoint(rightX, botY, orgZ),
                            new ModelPoint(leftX, botY, orgZ),
                            new ModelPoint(leftX, topY, orgZ)
                            },
                ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                false, Colors.Transparent
            );

            planes[2].AddLine(
                new ModelPoint[] {
                            new ModelPoint(leftX, topY, orgZ),
                            new ModelPoint(leftX, botY, orgZ),
                            new ModelPoint(rightX, botY, orgZ),
                        },
                DrawingLineStyle.Outline,
                false
            );

            // End - Destination
            planes[3] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(rightX, topY, destZ),
                            new ModelPoint(rightX, botY, destZ),
                            new ModelPoint(leftX, botY, destZ),
                            new ModelPoint(leftX, topY, destZ)
                            },
                ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                false, Colors.Transparent
            );

            planes[3].AddLine(
                new ModelPoint[] {
                            new ModelPoint(leftX, topY, orgZ),
                            new ModelPoint(leftX, botY, orgZ),
                            new ModelPoint(rightX, botY, orgZ),
                        },
                DrawingLineStyle.Outline,
                false
            );

            return planes;
        }
        */


        public static ModelPlane[] BuildERFlashing(Component component, DrawingLayer drawingLayer, ModelPoint origin, double height, ModelAxisDirection direction, WallFlashingOrientation orientation, double sheetSideBreadth, double capSideBreadth, Color fillColor)
        {
            // STEP 1: Get planes for ER flashing in horizontal position
                //var result = (orientation == WallFlashingOrientation.RightHand) 
                //    ? BuildERFlashing(component, drawingLayer, origin, height, capSideBreadth, sheetSideBreadth, fillColor)
                //    : BuildERFlashingMirrored(component, drawingLayer, origin, height, capSideBreadth, sheetSideBreadth, fillColor);
                ModelPoint drawOrigin = new ModelPoint(
                    origin.X + (capSideBreadth / 2.0), 
                    (orientation == WallFlashingOrientation.RightHand) 
                        ? origin.Y - (sheetSideBreadth / 2.0)
                        : origin.Y + (sheetSideBreadth / 2.0)
                    , 
                    origin.Z
                  );
                ModelPlane[] result = BuildCFlashingOrtho(component, drawingLayer, fillColor, drawOrigin, height, sheetSideBreadth, capSideBreadth, capSideBreadth);

                // STEP 2: Rotate the flashing into vertical position
                ModelPlane.Rotate(result, origin, 0.0, 0.0, 90.0);

                // STEP 3: Rotate the flashing into horizontal rotation
                var angle = (double)ModelAxisDirection.Left.GetHorizontalClockwiseAngleTo(direction);
                ModelPlane.Rotate(result, origin, 0.0, angle, 0.0);

            // RETURN: Result
            return result;
        }


        //TODO: We can use BuildCFlashing as common code
        /// <summary>
        /// Builds a 3D model of a single length of ER Flashing in shape of a "C" with
        /// EndCapSide on Left and SheetSide on Bottom
        /// </summary>
        /// <param name="component">Building component to link the planes to</param>
        /// <param name="drawingLayer">Drawing layer to place the planes on</param>
        /// <param name="origin">Origin point - this is the corner where sheet side meets the cap side </param>
        /// <param name="length">Length of the steel member to generate</param>
        /// <param name="sheetSideBreadth">Specifies the breadth of the sheetSide </param>
        /// <param name="capSideBreadth">Specifies the breadth of the capSide </param>>
        /// <param name="fillColor">Specifies the fill colour for the entire shape</param>
        /// <returns>An array of planes in the shape of a length of C-Section rolled steel</returns>
        public static ModelPlane[] BuildERFlashing(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double sheetSideBreadth, double capSideBreadth, Color fillColor)
        {
            double leftX = origin.X;
            double botY = origin.Y;

            double rightX = origin.X + sheetSideBreadth;
            double topY = origin.Y + capSideBreadth;

            double destZ = origin.Z + length;

            //return BuildCFlashingOrtho(component, drawingLayer, fillColor, leftX, rightX, topY, botY, origin.Z, destZ);
            return new ModelPlane[0];
        }

        //TODO: We can use BuildCFlashing as common code
        /// <summary>
        /// Same as above except the origin point is at the "top" of the C's left side
        /// </summary>
        public static ModelPlane[] BuildERFlashingMirrored(Component component, DrawingLayer drawingLayer, ModelPoint origin, double length, double sheetSideBreadth, double capSideBreadth, Color fillColor)
        {
            double leftX = origin.X;
            double topY = origin.Y;

            double rightX = origin.X + sheetSideBreadth;
            double botY = origin.Y - capSideBreadth ;

            double destZ = origin.Z + length;


            ModelPlane[] planes = BuildCFlashingOrtho(component, drawingLayer, fillColor, origin, length, sheetSideBreadth, capSideBreadth, capSideBreadth);

            ModelPlane.Rotate(planes, origin, 180, 0, 0);

            return planes;

        }

        //TODO: We can use BuildCFlashing as common code
        private static ModelPlane[] BuildERFlashingCommon(Component component, DrawingLayer drawingLayer, Color fillColor, double leftX, double rightX, double topY, double botY, double orgZ, double destZ)
        {
            var planes = new ModelPlane[5];

            // Side Left Face
            planes[0] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(leftX, botY, orgZ),
                        new ModelPoint(leftX, topY, orgZ),
                        new ModelPoint(leftX, topY, destZ),
                        new ModelPoint(leftX, botY, destZ)
                        },
                ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // Top Face
            planes[1] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(leftX, topY, orgZ),
                        new ModelPoint(rightX, topY, orgZ),
                        new ModelPoint(rightX, topY, destZ),
                        new ModelPoint(leftX, topY, destZ)
                        },
                ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // Bottom Face
            planes[2] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(leftX, botY, orgZ),
                        new ModelPoint(rightX, botY, orgZ),
                        new ModelPoint(rightX, botY, destZ),
                        new ModelPoint(leftX, botY, destZ)
                        },
                ModelAxisDirection.Bottom, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );


            // End - Source
            planes[3] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(rightX, topY, orgZ),
                            new ModelPoint(rightX, botY, orgZ),
                            new ModelPoint(leftX, botY, orgZ),
                            new ModelPoint(leftX, topY, orgZ)
                            },
                ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                false, Colors.Transparent
            );

            planes[3].AddLine(
                new ModelPoint[] {
                            new ModelPoint(rightX, topY, orgZ),
                            new ModelPoint(leftX, topY, orgZ),
                            new ModelPoint(leftX, botY, orgZ),
                            new ModelPoint(rightX, botY, orgZ),
                        },
                DrawingLineStyle.Outline,
                false
            );

            // End - Destination
            planes[4] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(rightX, topY, destZ),
                            new ModelPoint(rightX, botY, destZ),
                            new ModelPoint(leftX, botY, destZ),
                            new ModelPoint(leftX, topY, destZ)
                            },
                ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                false, Colors.Transparent
            );

            planes[4].AddLine(
                new ModelPoint[] {
                            new ModelPoint(rightX, topY, destZ),
                            new ModelPoint(leftX, topY, destZ),
                            new ModelPoint(leftX, botY, destZ),
                            new ModelPoint(rightX, botY, destZ),
                        },
                DrawingLineStyle.Outline,
                false
            );

            return planes;

        }

        /// <summary>
        /// Build a C shape (without lips). The flashing has its length running along the Z 
        /// axis, with the C positioned with the open side towards the right. The top and 
        /// bottom breadths can be set independently.
        /// </summary>
        /// <param name="component"></param>
        /// <param name="drawingLayer"></param>
        /// <param name="fillColor"></param>
        /// <param name="origin">A point in the centre of the bounds of the cross-section, at the rear of the flashing length</param>
        /// <param name="length"></param>
        /// <param name="breadthTop"></param>
        /// <param name="breadthBottom"></param>
        /// <param name="depth"></param>
        /// <param name="breadthOffset">Adjust the origin point left or right</param>
        /// <returns></returns>
        private static ModelPlane[] BuildCFlashingOrtho(Component component, DrawingLayer drawingLayer, Color fillColor, ModelPoint origin, double length, double depth, double breadthTop, double breadthBottom, double breadthOffset = 0)
        {
            // origin was originally documented as "this is the bottom left of the C's corner, with an open face to the right". Seems to not be the case?
            double halfDepth = depth/2;
            double halfBreadth = breadthTop > breadthBottom ? breadthTop / 2 : breadthBottom / 2;

            double x1 = origin.X - halfBreadth - breadthOffset;
            double x2Bottom = x1 + breadthBottom;
            double x2Top = x1 + breadthTop;

            double yBottom = origin.Y - halfDepth;
            double yTop = yBottom + depth;

            double orgZ = origin.Z;
            double destZ = origin.Z + length;


            var planes = new ModelPlane[5];

            // Side Left Face
            planes[0] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(x1, yBottom, orgZ),
                        new ModelPoint(x1, yTop, orgZ),
                        new ModelPoint(x1, yTop, destZ),
                        new ModelPoint(x1, yBottom, destZ)
                        },
                ModelAxisDirection.Left, ModelPlaneVisibility.DoubleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // Top Face
            planes[1] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(x1, yTop, orgZ),
                        new ModelPoint(x2Top, yTop, orgZ),
                        new ModelPoint(x2Top, yTop, destZ),
                        new ModelPoint(x1, yTop, destZ)
                        },
                ModelAxisDirection.Top, ModelPlaneVisibility.DoubleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );

            // Bottom Face
            planes[2] = new ModelPlane(
                new ModelPoint[] {
                        new ModelPoint(x1, yBottom, orgZ),
                        new ModelPoint(x2Bottom, yBottom, orgZ),
                        new ModelPoint(x2Bottom, yBottom, destZ),
                        new ModelPoint(x1, yBottom, destZ)
                        },
                ModelAxisDirection.Bottom, ModelPlaneVisibility.DoubleSided,
                component, drawingLayer,
                true, fillColor, DrawingLineStyle.Outline
            );


            // End - Source
            planes[3] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(x2Top, yTop, orgZ),
                            new ModelPoint(x2Bottom, yBottom, orgZ),
                            new ModelPoint(x1, yBottom, orgZ),
                            new ModelPoint(x1, yTop, orgZ)
                            },
                ModelAxisDirection.Rear, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                false, Colors.Transparent
            );

            planes[3].AddLine(
                new ModelPoint[] {
                            new ModelPoint(x2Top, yTop, orgZ),
                            new ModelPoint(x1, yTop, orgZ),
                            new ModelPoint(x1, yBottom, orgZ),
                            new ModelPoint(x2Bottom, yBottom, orgZ),
                        },
                DrawingLineStyle.Outline,
                false
            );

            // End - Destination
            planes[4] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(x2Top, yTop, destZ),
                            new ModelPoint(x2Bottom, yBottom, destZ),
                            new ModelPoint(x1, yBottom, destZ),
                            new ModelPoint(x1, yTop, destZ)
                            },
                ModelAxisDirection.Front, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                false, Colors.Transparent
            );

            planes[4].AddLine(
                new ModelPoint[] {
                            new ModelPoint(x2Top, yTop, destZ),
                            new ModelPoint(x1, yTop, destZ),
                            new ModelPoint(x1, yBottom, destZ),
                            new ModelPoint(x2Bottom, yBottom, destZ),
                        },
                DrawingLineStyle.Outline,
                false
            );

            return planes;

        }

        private static ModelPlane[] BuildCFlashingPlan(Component component, DrawingLayer drawingLayer, Color fillColor, DrawingLineStyle lineStyle, ModelPoint origin, double depth, double breadthTop, double breadthBottom, double breadthOffset = 0)
        {
            double halfDepth = depth / 2;
            double halfBreadth = breadthTop > breadthBottom ? breadthTop / 2 : breadthBottom / 2;

            double x1 = origin.X - halfBreadth - breadthOffset;
            double x2Bottom = x1 + breadthBottom;
            double x2Top = x1 + breadthTop;

            double yBottom = origin.Y - halfDepth;
            double yTop = yBottom + depth;

            double z = origin.Z;

            var planes = new ModelPlane[1];

            planes[0] = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(x2Top, yTop, z),
                            new ModelPoint(x2Bottom, yBottom, z),
                            new ModelPoint(x1, yBottom, z),
                            new ModelPoint(x1, yTop, z)
                            },
                ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                component, drawingLayer,
                false, Colors.Transparent
            );

            planes[0].AddLine(
                new ModelPoint[] {
                            new ModelPoint(x2Top, yTop, z),
                            new ModelPoint(x1, yTop, z),
                            new ModelPoint(x1, yBottom, z),
                            new ModelPoint(x2Bottom, yBottom, z),
                        },
                lineStyle,
                false
            );

            return planes;

        }

        public static ModelPlane[] BuildWallCornerSupportCap(DrawingView view, Component component, DrawingLayer drawingLayer, IWallSupport wallCornerSupport, double depth, double breadthTop, double breadthBottom, double length = -1.0, double breadthOffset = 0, bool mirror = false)
        {
            // STEP 1: Ensure wall support is enclosable / cap-able
                var enclosableSupport = wallCornerSupport as IEnclosableWallSupport;
                if (enclosableSupport == null)
                {
                    return null;
                }

            // STEP 2: Get position, orientation and finish
                ModelPoint origin = new ModelPoint(wallCornerSupport.SupportOriginXCoordinate, wallCornerSupport.SupportBottomYCoordinate, wallCornerSupport.SupportOriginZCoordinate);
                ModelAxisDirection openFaceDirection = wallCornerSupport.OpenFaceDirection.AtHorizontalAngle(180);
                Color color = MetalFinish.GetDisplayColor(enclosableSupport.CapFinish);

                if (length < 0.0)
                {
                    length = wallCornerSupport.SupportTopYCoordinate - wallCornerSupport.SupportBottomYCoordinate;
                }

            // STEP 3: Build "C flashing"
                // 3a) Build basic Geometry
                    ModelPlane[] planes;
                    switch (view)
                    {
                        case DrawingView.Plan:
                            planes = BuildCFlashingPlan(component, drawingLayer, color, DrawingLineStyle.FineDetail, origin, depth, breadthTop, breadthBottom, breadthOffset);
                            break;

                        case DrawingView.Ortho:
                            planes = BuildCFlashingOrtho(component, drawingLayer, color, origin, length, depth, breadthTop, breadthBottom, breadthOffset);
                            break;

                        default:
                            throw new ArgumentOutOfRangeException("view");
                    }

                // 3b) Rotate into correct position
                    int rotX = 0;
                    switch (openFaceDirection)
                    {
                        case ModelAxisDirection.Right:
                            rotX = mirror ? 180 : 0;
                            break;

                        case ModelAxisDirection.Left:
                            rotX = mirror ? 0 : 180;
                            break;

                        case ModelAxisDirection.Rear:
                            rotX = mirror ? 270 : 90;
                            break;

                        case ModelAxisDirection.Front:
                            rotX = mirror ? 90 : 270;
                            break;

                        default:
                            throw new ArgumentOutOfRangeException("openFaceDirection");
                    }

                    ModelPlane.Rotate(planes, origin, rotX, 0, 90);

            // RETURN: ModelPlanes to represent column cap
            return planes;
        }

        public static ModelPlane[] BuildWallCornerSupportEncasement(DrawingView view, Component component, DrawingLayer drawingLayer, IWallSupport wallCornerSupport, double depth, double breadthTop, double breadthBottom, double gap, double length = -1.0)
        {
            double offset = ((breadthTop + breadthBottom + gap) - Math.Max(breadthTop, breadthBottom)) / 2;

            ModelPlane[] side1;
            ModelPlane[] side2;

            switch (view)
            {
                case DrawingView.Plan:
                    side1 = BuildWallCornerSupportCap(view, component, drawingLayer, wallCornerSupport, depth, breadthTop, breadthBottom, 0, offset);
                    side2 = BuildWallCornerSupportCap(view, component, drawingLayer, wallCornerSupport, depth, breadthTop, breadthBottom, 0, offset, true);
                    break;

                case DrawingView.Ortho:
                    side1 = BuildWallCornerSupportCap(view, component, drawingLayer, wallCornerSupport, depth, breadthTop, breadthBottom, length, offset);
                    side2 = BuildWallCornerSupportCap(view, component, drawingLayer, wallCornerSupport, depth, breadthTop, breadthBottom, length, offset, true);
                    break;

                default:
                    throw new ArgumentOutOfRangeException("view");
            }

            ModelPlane[] result = new ModelPlane[side1.Length + side2.Length];
            Array.Copy(side1, result, side1.Length);
            Array.Copy(side2, 0, result, side1.Length, side2.Length);
            return result;
        }
    }
}
