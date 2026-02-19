using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;


namespace ForeSite.Designer.Commanding
{
    public sealed class FloorSectionCreateCommandArgs
    {
        public FloorSectionCreateCommandArgs()
        {
        }

        public FloorSectionCreateCommandArgs(SectionComponentAnchors anchors, FloorSupplierPart floorDefinition, double topYOffset, double? groundYOffset)
        {
            this.Anchors = anchors;
            this.FloorDefinition = floorDefinition;
            this.TopYOffset = topYOffset;
            this.GroundYOffset = groundYOffset;
        }

        public FloorSupplierPart FloorDefinition { get; set; }
        public SectionComponentAnchors Anchors { get; set; }
        public double TopYOffset { get; set; }
        public double? GroundYOffset { get; set; }
    }


    public sealed class FloorSectionCreateCommand : Command 
    {
        Building _building;

        private SectionComponentAnchors _anchors;
        private double _topYOffset;
        private double? _groundYOffset;
        private FloorSupplierPart _floorDefinition;

        #region Constructors 

        public FloorSectionCreateCommand(string label, string description, Building building, FloorSectionCreateCommandArgs args, Command redoCommand = null)
            : base(label, description, redoCommand, building.Environment)
        {
            this.initCommandParams(building, args.Anchors, args.TopYOffset, args.GroundYOffset);
            this._floorDefinition = args.FloorDefinition;
        }


        //public FloorSectionCreateCommand(string label, string description, Building building, SectionComponentAnchors anchors, double topYOffset = 0.0, double? groundYOffset = null)
        //    : this(label, description, building, anchors, topYOffset, groundYOffset, null)
        //{
        //}

        //public FloorSectionCreateCommand(string label, string description, Building building, SectionComponentAnchors anchors, double topYOffset, double? groundYOffset, Command redoCommand)
        //    : base(label, description, redoCommand, building.Environment)
        //{

        //    initCommandParams(building, anchors, topYOffset, groundYOffset);

        //    //TODO
        //    //if (redoCommand == null)
        //    //    new FloorSectionRemoveCommand("Undo " + label, "", building, _anchors, _thickness, this);
        //}

        public FloorSectionCreateCommand(string label, string description, Building building, FloorSection floor)
            : this(label, description, building, floor, null)
        {
        }

        public FloorSectionCreateCommand(string label, string description, Building building, FloorSection floor, Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            // STEP 1: Copy method arguments and properties of specified floor section to 
            //         internal members
                initCommandParams(building, floor.Anchors, floor.TopYOffset, floor.GroundYOffset);
            
            //TODO
            // STEP 2: Initialise redo command if necessary
            //if (redoCommand == null)
            //    new FloorSectionRemoveCommand("Undo " + label, "", building, _anchors, _thickness, this);
        }

        private void initCommandParams(Building building, SectionComponentAnchors anchors, double topYOffset, double? groundYOffset)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _topYOffset = topYOffset;
            _groundYOffset = groundYOffset;

            // Ensure we are using name-based references, and ensure value-type semantics here 
            // (modifications to the original object won't interfere with this command)
            _anchors = anchors.Clone(true); 
        }

        #endregion // Constructors



        public FloorSection ResultFloorSection { get; set; }

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {                  
                // STEP 1: Initialise new floor object
                    FloorSection floor = new FloorSection(_building.Environment);
                    floor.InitialState = ObjectInitState.New;

                // STEP 2: Set properties                        
                    floor.Anchors = _anchors.Clone(false);
                    floor.TopYOffset = _topYOffset;
                    floor.GroundYOffset = _groundYOffset;
                    floor.Definition = _floorDefinition;

                // STEP 3: Add frame to collection
                    _building.FloorSections.AppendValue(floor, PropertySetArgs.SystemSpecifiedValue);

                // STEP 4: Record result of operation
                    this.ResultFloorSection = floor;

                    result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing FloorSectionCreateCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
