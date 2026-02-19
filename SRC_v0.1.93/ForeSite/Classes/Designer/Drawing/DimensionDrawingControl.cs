using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Tools;
using ForeSite.Presentation.Controls.AssistantOptions;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Commanding;



namespace ForeSite.Designer.Drawing
{
    //Deprecarte???
    public class DimensionDrawingControlUpdatedArgs : EventArgs
    {
        public DimensionDrawingControlUpdatedArgs()
            : base()
        {
        }

        public bool Handled
        {
            get;
            set;
        }
    }

    public abstract class DimensionDrawingControl : DrawingControl
    {
        public event DimensionDrawingControlFinishedHandler DrawingControlFinished;

        protected DimensionBase _dimension;

        #region Constructors

        public DimensionDrawingControl(DimensionBase dimension)
        {
            _dimension = dimension;
            _component = _dimension.LinkedComponent;
            _drawingController = _dimension.DrawingController;
        }

        #endregion


        #region Public Properties

        public DimensionBase Dimension
        {
            get { return _dimension; }
        }

        public Tool AssociatedTool
        {
            get;
            set;
        }

        #endregion



        #region Public Methods

        private void applyDimensionChanges(double inputLength)
        {
            // STEP 1: Begin batch edit if one is not already running
            bool bManageBatch = 
                DrawingController.Environment != null && 
                DrawingController.Environment.TryBatchEditBegin();      // Will start a batch edit if one is not already running and return TRUE. If a batch edit is in progress, FALSE will be returned.

            // Get a reference to the active command queue
            CommandQueue queue = ((DrawingController != null) && (DrawingController.Environment != null)) ? DrawingController.Environment.CommandQueue : null;

            // Instantiate and execute a new DimensionLength Set or Grapple set command
            Command command = null;

            double length = _dimension.DisplayLengthToActualLength(inputLength);

            if (_dimension is GridlineGrapple)
            {              
                GridlineGrapple grapple = _dimension as GridlineGrapple;
                //Convert display length to coordinate for the open end
                double coord = grapple.GetOpenEndCoordinateFromLength(length);
                command = new GridlineGrappleSetCommand(
                    String.Format("Set {0} {1} grapple", new string[] { _component.Name, _dimension.Name }),
                    "",
                    grapple,
                    grapple.GetOpenEndForSettingViaTextInput(),
                    coord,         // TODO: May need to add handling for end1/end2 offsets in GrappleGridlineSetCommand
                    PropertySetArgs.UserSpecifiedValue,

                    DrawingController.Environment, 
                    true
                );
            }
            else if (_dimension is GridDimension)
            {
                command = new GridDimensionLengthSetCommand(
                    String.Format("Set {0} {1} dimension", new string[] { _component.Name, _dimension.Name }),
                    "",
                    _dimension as GridDimension,
                    length,
                    true,
                    PropertySetArgs.UserSpecifiedValue,

                    DrawingController.Environment, 
                    true
                );
            }
            else if (_dimension is Dimension)
            {
                command = new DimensionLengthSetCommand(
                    String.Format("Set {0} {1} dimension", new string[] { _component.Name, _dimension.Name }),
                    "",
                    _dimension as Dimension,
                    length,
                    true,
                    PropertySetArgs.UserSpecifiedValue, 

                    DrawingController.Environment, 
                    true
                );
            }
            else
                throw new Exception("Unhandled Dimension type");

            if (command != null)
                command.Execute();

            if (bManageBatch)
                DrawingController.Environment.BatchEditFinish();

            // If the command is successful, add it to the undo/redo queue
            if ((command.Result & OperationResult.Success) == OperationResult.Success)
            {
                // The command was successful. Add it to the undo/redo queue if available
                if (queue != null)
                    queue.AddCommand(command);
            }
            else if (command.ResultMessagesCount > 0)
            {
                // The command failed. Tell the user why.
                Message msg = command.ResultMessages[0];
                MessageBox.Show(msg.Title + ": " + msg.Description, "Could not change dimension", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
        }

        public bool FinishEdit(String newLengthText, bool applyChanges, bool forceFinish, out bool cancelFinishEdit, bool closeOnNoChange = true)
        {
            bool changesApplied = false;
            cancelFinishEdit = false;

            if ((_drawingController == null) || (_drawingController.DrawingCanvas == null))
                return false;

            // STEP 1: Appy user changes if instructed
            if (applyChanges)
            {
                Message msg;
                int dispLength = 0;
                bool inputLengthSameAsCurrent;

                if (forceFinish) //If we force a finish - ie, if we click somewhere else on the canvas so the control looses focus...
                {
                    if (DrawingControlFinished != null)
                        DrawingControlFinished(this);

                    //Invalid user input should be ignored and discarded and valid input should be applied silently
                    if (_dimension.IsUserInputValid(newLengthText, false, out msg, out dispLength, out inputLengthSameAsCurrent))
                    {                       
                        if (!inputLengthSameAsCurrent)
                        {
                            changesApplied = true;
                            if (DrawingControlFinished != null)
                                DrawingControlFinished(this);
                            applyDimensionChanges(dispLength);
                        }
                    }
                    // else do nothing
                }
                else
                {
                    if (!_dimension.IsUserInputValid(newLengthText, true, out msg, out dispLength, out inputLengthSameAsCurrent))
                    {
                        // User input is invalid. Cancel the operation, and show error message.
                        MessageBox.Show(msg.Description, msg.Title, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        cancelFinishEdit = true;
                        return false;
                    }
                    else
                    {
                        if (DrawingControlFinished != null)
                            DrawingControlFinished(this);

                        if (!inputLengthSameAsCurrent)
                        {
                            changesApplied = true;
                            applyDimensionChanges(dispLength);
                        }
                    }
                }
            }
            else
            {
                if (DrawingControlFinished != null)
                    DrawingControlFinished(this);
            }

            if (!closeOnNoChange && !changesApplied)
                return false;
            else
            {
                // Remove this control from the canvas
                bool bResult = Close();
                return bResult;
            }                
        }


        public bool Close()
        {
            // Remove this control from the Persistent Children collection
            _drawingController.DrawingCanvas.ChildrenPersistent.Remove(this);

            // Clear backpointers
            Destroy();

            return true;
        }

        #endregion
    }
}
