using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Projects;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.BuildingFormatting;
using ForeSite.Designer.Drawing;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Commanding;

using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Tools;
using Resolv.CMF.Schema;

/*
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
*/


namespace ForeSite.Designer.BuildingModel
{

    #region Supporting Types

    public class QuotationPublishedEventArgs : EventArgs
    {
        public QuotationPublishedEventArgs(Quotation previousQuotation, Quotation newQuotation)
        {
            this.PreviousQuotation = previousQuotation;
            this.NewQuotation = newQuotation;
        }

        public Quotation NewQuotation { get; private set; }

        public Quotation PreviousQuotation { get; private set; }
    }


    public class ToolArgs : Object
    {
        public static readonly ToolArgs Empty;
        public ToolArgs()
        {
        }
    }

    /// <summary>
    /// Arguments used for requesting a tool to be launched in the user interface
    /// </summary>
    public sealed class ToolStartArgs : EventArgs
    {
        private Tool _activeTool;

        public ToolStartArgs(string toolName, ToolArgs toolArgs)
        {
            this.RequestedToolName = toolName;
            this.RequestedToolActivationArgs = toolArgs;
        }

        public ToolStartArgs(string toolName, ToolArgs toolArgs, string layerName) 
            : this(toolName, toolArgs)
        {
            this.RequestedLayerName = layerName;
        }

        /// <summary>
        /// Name of the tool to be activated
        /// </summary>
        public string RequestedToolName
        {
            get;
            set;
        }

        /// <summary>
        /// NOT YET IMPLEMENTED: Optional arguments to be passed to the tool
        /// </summary>
        public ToolArgs RequestedToolActivationArgs
        {
            get;
            set;
        }

        /// <summary>
        /// Name of the layer to be activated along with the requested tool. If 
        /// this is left blank then the current layer will remain selected (unless 
        /// the specified tool doesn't apply to the layer in which case the 
        /// first layer that the tool can be used in is activated)
        /// </summary>
        public string RequestedLayerName
        {
            get;
            set;
        }

        /// <summary>
        /// Instance of the active tool, returned by the building designer
        /// </summary>
        public Tool ActiveTool
        {
            get { return _activeTool; }
            set
            {
                _activeTool = value;

                if (_activeTool != null)
                    this.Result = OperationResult.Success;
                else
                    this.Result = 0;
            }
        }

        /// <summary>
        /// Result of the tool activation. Set by the building designer
        /// </summary>
        public OperationResult Result
        {
            get;
            set;
        }
    }
    public delegate void ToolStartRequestEventHandler(object sender, ToolStartArgs args);
    public delegate void ToolEndRequestEventHandler(object sender);


    /// <summary>
    /// Arguments for SelectionToolSuggestionRequest. This event allows listeners to supply a 
    /// suggested selection tool and layer for a given component.
    /// </summary>
    public sealed class SelectionToolSuggestionRequestArgs : EventArgs
    {
        public SelectionToolSuggestionRequestArgs(Component selection)
        {
            this.RequestedSelection = selection;
        }

        /// <summary>
        /// An instance of a component for which a suggested layer name should be returned
        /// </summary>
        public Component RequestedSelection
        {
            get;
            set;
        }

        /// <summary>
        /// Contains the returned tool name suggested for components of the specified type
        /// </summary>
        public string ToolName
        {
            get;
            set;
        }

        /// <summary>
        /// Contains the returned layer name suggested for components of the specified type
        /// </summary>
        public string LayerName
        {
            get;
            set;
        }

        /// <summary>
        /// Result of the tool activation. Set by the building designer
        /// </summary>
        public OperationResult Result
        {
            get;
            set;
        }
    }
    public delegate void SelectionToolSuggestionRequestEventHandler(object sender, SelectionToolSuggestionRequestArgs args);




    public enum SelectionRequestToolChoice : int 
    {
        UseRequestedTool = 1,
        UseDefaultSelectionTool = 2,
        UseCurrentTool = 3
    }

    /// <summary>
    /// Arguments for a selection request. In the process of performing a selection request, the current tool and layer 
    /// may be changed according to suggestions provided in the RequestedTool object
    /// </summary>
    public sealed class SelectionRequestArgs : EventArgs
    {
        public SelectionRequestArgs(IEnumerable<Component> selection, SelectionRequestToolChoice toolChoiceMode = SelectionRequestToolChoice.UseDefaultSelectionTool, ToolStartArgs tool = null)
        {
            RequestedSelection = selection;
            RequestedToolChoiceMode = toolChoiceMode;
            RequestedTool = tool;
        }


        public IEnumerable<Component> RequestedSelection
        {
            get;
            set;
        }

        public SelectionRequestToolChoice RequestedToolChoiceMode
        {
            get;
            set;
        }

        /// <summary>
        /// Optional member suggesting a tool and layer to be activated. If left NULL then a 
        /// default tool/layer will be chosen
        /// </summary>
        public ToolStartArgs RequestedTool
        {
            get;
            set;
        }



        /// <summary>
        /// Result of the tool activation. Set by the building designer
        /// </summary>
        public OperationResult Result
        {
            get;
            set;
        }
    }
    public delegate void SelectionRequestEventHandler(object sender, SelectionRequestArgs args);


    /// <summary>
    /// Arguments used for requesting the drawing canvas to be 'locked'
    /// </summary>
    public sealed class LockDrawingCanvasArgs : EventArgs
    {
        public LockDrawingCanvasArgs(bool isLocked, string message)
        {
            IsLocked = isLocked;
            Message = message;
        }

        public bool IsLocked
        {
            get;
            private set;
        }

        public string Message
        {
            get;
            private set;
        }
    }
    public delegate void LockDrawingCanvasEventHandler(object sender, LockDrawingCanvasArgs args);


    #endregion // Supporting Types




    public class BuildingDesignEnvironment : CMFEnvironment, IValidationSource
    {
        private Project _project;
        private Building _building;

        private MaterialList.MaterialList _materialList;

        private Validator _validator;
        private Formatter _formatter;
        private ValidationMessageCollection _validationMessages;

        private ToolFinishedEventHandler _toolFinishedCallback;
        private BuildingDesignResource _buildingDesign;

        private DomainPartsCatalog _domainPartsCatalog;


        public event ValidationUpdatedEventHandler ValidationUpdated;
        public event EntityReferenceChangedEventHandler BuildingChanged;

        public event ToolStartRequestEventHandler ToolStartRequest;
        //public event ToolEndRequestEventHandler ToolEndRequest;
        public event SelectionRequestEventHandler SelectionRequest;
        public event SelectionToolSuggestionRequestEventHandler SelectionToolSuggestionRequest;
        public event LockDrawingCanvasEventHandler LockDrawingCanvasRequest;
        


        #region Constructors

        public BuildingDesignEnvironment(CMFUserSession session, bool isGlobal = false, string id = null) 
            : base(session, isGlobal, id)
        {
        }

        public BuildingDesignEnvironment(CMFUserSession session, Guid buildingDesignEID, string id = null)
            : base(session, false, id)
        {
            this.BuildingDesign = this.GetEntityAs<BuildingDesignResource>(buildingDesignEID, ObjectDetailLevel.ALL);
        }

        #endregion // Constructors


        public FootnoteCollection Footnotes { get; set; }


        public DomainPartsCatalog DomainPartsCatalog
        {
            get
            {
                if (_domainPartsCatalog == null)
                {
                    MessageCollection messages = null;
                    DomainPartsCatalog.TryGetDomainPartsCatalogEffective(this.ProjectDomain, out this._domainPartsCatalog, ref messages);
                }

                return this._domainPartsCatalog;
            }
        }

        public Domain ProjectDomain
        {
            get
            {
                var project = this.Project;
                if (project != null)
                    return project.Domain;

                var buildingDesign = this.BuildingDesign;
                if (buildingDesign != null)
                    return buildingDesign.Domain;

                var building = this.Building;
                if (building != null)
                    return building.Domain;

                return this.Root;
            }
        }


        public BuildingDesignResource BuildingDesign
        {
            get { return _buildingDesign; }
            set
            {
                BuildingDesignResource buildingDesignPrevious = this._buildingDesign;

                _buildingDesign = value;

                if (buildingDesignPrevious != null)
                {
                    buildingDesignPrevious.EntityPropertyChanged -= this.OnBuildingDesignEntityPropertyChanged;
                }

                if (this._buildingDesign != null)
                {
                    _buildingDesign.EntityPropertyChanged -= this.OnBuildingDesignEntityPropertyChanged;        // Ensure we only have a single handler attached
                    _buildingDesign.EntityPropertyChanged += this.OnBuildingDesignEntityPropertyChanged;
                }


                this.Building = (value != null) 
                    ? value.Building 
                    : null;
            }
        }


        public Building Building
        {
            get { return _building; }
            protected set
            {
                // Abort if nothing to do
                if (_building == value)
                    return;

                // STEP 1: Store previous value to detach events *after* successful property set
                    Building buildingPrevious = _building;

                // STEP 2: Set property
                    _building = value;

                    // Ensure that EntityNamespace property matches
                    if (EntityNamespace != _building)
                        EntityNamespace = value;

                // STEP 3: Detach event listeners from previous object
                    if (buildingPrevious != null)
                    {
                        buildingPrevious.EntityPropertyChanged -= this.OnBuildingEntityPropertyChanged;
                    }

                // STEP 4: Attach event listeners to current object
                    if (_building != null)
                    {
                        _building.EntityPropertyChanged -= this.OnBuildingEntityPropertyChanged;        // Ensure we only have a single handler attached
                        _building.EntityPropertyChanged += this.OnBuildingEntityPropertyChanged;
                    }

                // STEP 5: Update validator & Formatter
                    this.RefreshValidator();
                    this.RefreshFormatter();

                // STEP 6: Raise an event to say that building reference has changed
                    this.OnBuildingChanged(new EntityReferenceChangeArgs(_building, buildingPrevious));
            }
        }


        public override IEntityNamespace EntityNamespace
        {
            get { return _building; }
            set
            {
                if (!(value is Building))
                    throw new ArgumentException("BuildingDesignEnvironment only accepts Building objects for the EntityNamespace property");

                this.Building = (Building)value;
            }
        }


        protected void RefreshValidator()
        {
            this.Validator = this.Building != null && this.Building.WindCode != null
                                 ? this.Building.WindCode.Validator
                                 : null;
        }

        protected void RefreshFormatter()
        {
            this.Formatter = this.Building != null && this.Building.WindCode != null
                                 ? this.Building.WindCode.Formatter
                                 : null;
        }


        /// <summary>
        /// Called whenever a property of the Building Design is changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void OnBuildingDesignEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: If building wind code has changed, immediately update our Validator reference
                if ((e.Entity == this.BuildingDesign) && (e.Property != null) &&
                    (e.Property.Name == BuildingDesignResource.EntityType.PROPNAME_PublishedQuotation))
                {
                    Quotation previousQuotation = SimplePropertyChangedArgs.GetPreviousValueContentsAs<Quotation>(e, null);
                    Quotation newQuotation = SimplePropertyChangedArgs.GetNewValueContentsAs<Quotation>(e, null);

                    this.OnQuotationPublished(new QuotationPublishedEventArgs(previousQuotation, newQuotation));
                }
        }


        /// <summary>
        /// Called when a property of the building, or one of its child entities is changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void OnBuildingEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: If building wind code has changed, immediately update our Validator reference
            if ((e.Entity == this.Building) && (e.Property != null) && (e.Property.Name == Building.EntityType.PROPNAME_WindCode))
            {
                this.RefreshValidator();
                this.RefreshFormatter();
            }

            // STEP 2: Call on standard CMFEnvironment behaviour to queue changes etc
                this.OnEntityPropertyChanged(sender, e);
        }





        protected override void OnBatchEditFinishing()
        {
            // STEP 1: Invoke formatter
                if (this.Formatter != null && this.Building != null)
                {
                    this.Formatter.Format(this.Building);
                }

            // STEP 2: Call on base method to raise event
                base.OnBatchEditFinishing();
        }


        protected virtual void OnBuildingChanged(EntityReferenceChangeArgs e)
        {
            // STEP 1: RAISE BuildingChanged event
            if (BuildingChanged != null)
            {
                BuildingChanged(this, e);
            }
        }


        // TODO: Think about whether it is safe/desirable to perform validation *after* a series of batch 
        //       edits. I think this should be ok - and certainly beneficial most of the time (especially 
        //       where batch edits require a temporary invalid state).
        protected override void RaiseEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Perform standard actions
                if((e.Flags & PropertySetArgs.SuppressChangeNotifications) != PropertySetArgs.SuppressChangeNotifications)
                    base.RaiseEntityPropertyChanged(sender, e);

            Debug.Print("BuildingDesignEnvironment.RaiseEntityPropertyChanged(): Entity Trigger: \"{0}\"", e.Entity);
            Debug.Print("BuildingDesignEnvironment.RaiseEntityPropertyChanged():Property Trigger: \"{0}\"", e.Property.Name);


            // STEP 2: Check input and abort further processing if we are not interested 
            //         in the event
            if (!(sender is Component))
                {
                    Debug.Print("BuildingDesignEnvironment: SKIPPING Validation (property change not relayed via building component)");
                    return;
                }

                if (!PropertyChangeTriggersValidation(e.Entity, e.Property))
                {
                    Debug.Print("BuildingDesignEnvironment: SKIPPING Validation (property change not from building component)");
                    return;
                }
                    

            // STEP 3: Validate the sender if property change requires validation
            // NOTE:
            // YZ- In it's current form, the validator recurses though all the building components
            // from the root building every time validation is called. This is very expensive.
            // I added a serial value check to minimise the calls to repeated building wide validation.
            // It makes sense, especially for a batch edit, to validate the whole building only once at the end.
            // However, in the future we *MAY* change the validation to only operate on the component that
            // trigged the change. In that case, we DO NEED TO validate on every changed event.
                if (
                    (Validator != null) &&
                    (e.Serial != null) &&
                    (e.Serial.Value <= Validator.LastRefreshedSerial)
                    )
                {
                    //Debug.Print("ABORTING VALIDATE!!! (Got old event. No need to re-validate)");
                    return;
                }

                if (
                    (Validator != null) &&
                    ((e.Flags & PropertySetArgs.BypassValidation) != PropertySetArgs.BypassValidation)
                    )
                {
                    // TODO: Determine whether we should be validating e.Entity instead of sender
                    Debug.Print("BuildingDesignEnvironment: ------------ VALIDATING ------------------------------------------------");
                    //Validator.Validate((Component)sender, ValidationMessages);
                    Validator.Validate(this.Building, this.ValidationMessages);
                    Debug.Print("BuildingDesignEnvironment: ------------ END VALIDATION --------------------------------------------");
                }
        }

        public bool PropertyChangeTriggersValidation(Entity sourceEntity, Property sourceProperty)
        {
            // TEST 1: Test whether the property change is from a component within the building
                Component component = sourceEntity as Component;
                if (component != null && Entity.EntityReferencesAreEqual(component.Building, this.Building))
                {
                    return true;
                }

            // TEST 2: Include selected non-component entity types here
                // TODO: Provide tests for known entity types that are part of a building

            // RETURN: Property Change does NOT trigger validation
            return false;
        }



        public OperationResult RequestSelectionToolSuggestion(Component selection, out string toolName, out string layerName)
        {
            // STEP 1: Abort if we have no listeners to answer our request
                if (this.SelectionToolSuggestionRequest == null)
                {
                    toolName = ""; layerName = "";
                    return OperationResult.Failure;
                }
                    
            // STEP 2: Raise an event
                SelectionToolSuggestionRequestArgs args = new SelectionToolSuggestionRequestArgs(selection);
                this.SelectionToolSuggestionRequest(this, args);

            // STEP 3: Inspect result
                toolName = args.ToolName;
                layerName = args.LayerName;

            // RETURN: Success (if a result was obtained)
            return args.Result;
        }



        public OperationResult RequestSelection(IEnumerable<Component> selection, string toolNameSuggestion, string layerNameSuggestion)
        {


            // STEP 1: Determine which tool and layer to use in order to select the item
                if (String.IsNullOrEmpty(toolNameSuggestion) || String.IsNullOrEmpty(layerNameSuggestion))
                {
                    // 1a) If we are to use suggestions, ensure that we have a homogeneous collection of components.
                        Component selectionFirst = null;
                        foreach (Component item in selection) 
                        {
                            if (selectionFirst == null)
                                selectionFirst = item;
                            else if (selectionFirst.Class.Name != item.Class.Name)
                                throw new InvalidOperationException("Cannot request a selection made up of different types, unless a tool and layer are explicitly named");
                            break;
                        }

                    // 1b) Raise tool suggestion request
                        if ((this.RequestSelectionToolSuggestion(selectionFirst, out toolNameSuggestion, out layerNameSuggestion) & OperationResult.Failure) == OperationResult.Failure)
                        {
                            throw new InvalidOperationException(
                                String.Format("Could not obtain an automatically suggested tool and layer for the selection {0}", selectionFirst)
                            );
                        }

                }

            // STEP 2: Raise an event to request that the selection be made
                // 2a) Prepare event args
                    SelectionRequestArgs args = new SelectionRequestArgs(
                        selection,
                        SelectionRequestToolChoice.UseRequestedTool,
                        new ToolStartArgs(
                            toolNameSuggestion,
                            null,
                            layerNameSuggestion
                        )
                    );

                // 2b) Raise event
                    if (this.SelectionRequest != null)
                        this.SelectionRequest(this, args);
                    else
                        args.Result = OperationResult.Failure;

            // RETURN: Result of event
            return args.Result;

        }

        /*
        public string GetToolNameForSelection(Component selection)
        {
            if (selection is Wall)
                return "PointerTool";
            else
                return "WallPointerTool";
        }
        */

        /*public void RequestCurrentToolFinish()
        {
            this.ToolEndRequest(this);
        }*/
    

        public OperationResult RequestToolStart(string toolName, ToolArgs toolArgs, ToolFinishedEventHandler toolFinishedCallback, out Tool tool)
        {
            // Init Vars
                tool = null;

            // STEP 1: Determine whether we can continue, and abort if we cannot
                if (this.ToolStartRequest == null)
                    return (OperationResult.Failure | OperationResult.Cancelled);

                //if (this._toolFinishedCallback != null)
                //    throw new InvalidOperationException("Previous Tool Start request still in effect");

            // STEP 2: Raise ToolStartRequest event to instruct designer to launch specified tool
                ToolStartArgs args = new ToolStartArgs(toolName, toolArgs);
                this.ToolStartRequest(this, args);

            // STEP 3: Inspect args for return values and abort if we failed
                if ((args.Result != OperationResult.Success) || (args.ActiveTool == null))
                    return (OperationResult.Failure | OperationResult.Cancelled);

            // STEP 4: Get return data
                tool = args.ActiveTool;

            // STEP 5: Set up listening for the ToolFinished event
                if (toolFinishedCallback != null)
                {
                    this._toolFinishedCallback = toolFinishedCallback;
                    tool.ToolFinished += new ToolFinishedEventHandler(RequestToolStart_ToolFinished);
                }

            // RETURN Success
            return OperationResult.Success;                
        }

        void RequestToolStart_ToolFinished(Tool sender, ToolFinishedArgs e)
        {
            // STEP 1: Get reference to specified callback - and clear that reference 
            //         from member data (ready for the next RequestToolStart() call)
                ToolFinishedEventHandler callback = this._toolFinishedCallback;
                this._toolFinishedCallback = null;

            // STEP 2: Invoke callback
                if (callback != null)
                    callback(sender, e);
        }

        //Simple wrapper
        public void RequestDrawingCanvasLock(Tool sender, bool isLocked, string message)
        {
            LockDrawingCanvasArgs args = new LockDrawingCanvasArgs(isLocked, message);
            this.LockDrawingCanvasRequest(sender, args);
        }



        public Formatter Formatter
        {
            get { return _formatter; }
            protected set
            {
                // Abort if nothing to do
                if (_formatter == value)
                    return;

                // STEP 1: Set property
                    _formatter = value;
            }
        }


        #region IValidationSource Members

        public Validator Validator
        {
            get { return _validator; }
            protected set
            {
                // Abort if nothing to do
                    if (_validator == value)
                        return;

                // STEP 1: Get reference to current object in order to detach event listeners later
                    Validator validatorPrevious = _validator;

                // STEP 2: Set property
                    _validator = value;

                // STEP 3: Detach event listeners and backpointers from previous object
                    if (validatorPrevious != null)
                    {
                        validatorPrevious.ValidationUpdated -= new ValidationUpdatedEventHandler(OnValidationUpdated);
                    }

                // STEP 4: Attach event listeners and backpointers  to current object
                    if (_validator != null)
                    {
                        _validator.ValidationUpdated += new ValidationUpdatedEventHandler(OnValidationUpdated);
                    }
            }
        }

        public ValidationMessageCollection ValidationMessages
        {
            get
            {
                // Lazy Instantiation
                if (_validationMessages == null)
                    _validationMessages = new ValidationMessageCollection();

                return _validationMessages;
            }
        }

        #endregion



        #region Working MaterialsList

        #region MaterialsList Events

        public event EventHandler MaterialListRefreshing;

        /// <summary>
        /// Raised whenever the material list is refreshed and can be 
        /// considered valid
        /// </summary>
        public event EventHandler MaterialListRefreshed;

        /// <summary>
        /// Raised whenever the material list becomes invalid (due to a change 
        /// in the building design)
        /// </summary>
        public event EventHandler MaterialListInvalidated;

        protected virtual void OnMaterialListRefreshing()
        {
            EventHandler handler = this.MaterialListRefreshing;
            if (handler != null)
                handler.Invoke(this, EventArgs.Empty);    
        }

        protected virtual void OnMaterialListRefreshed()
        {
            EventHandler handler = this.MaterialListRefreshed;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        protected virtual void OnMaterialListInvalidated()
        {
            // STEP 1: ABORT if refresh is in progress
            if (this._materialListRefreshInProgress)
                return;

            EventHandler handler = this.MaterialListInvalidated;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion // MaterialsList Events


        /// <summary>
        /// FLAG the material list as invalid
        /// </summary>
        public void InvalidateMaterialList()
        {
            if (this._materialList != null)
            {
                this._materialList.IsCurrent = false;
            }

            this.OnMaterialListInvalidated();
        }

        /// <summary>
        /// Refresh the material list to ensure it has the most 
        /// up to date content
        /// </summary>
        /// <param name="forceRefresh"></param>
        /// <returns>TRUE if the material list was refreshed. FALSE if nothing was done (because the material list was already current)</returns>
        public bool EnsureMaterialList(bool forceRefresh = false)
        {
            // STEP 1: ABORT if nothing to do
                if (this.MaterialListIsCurrent && !forceRefresh)
                    return false;

            // STEP 2: Refresh material list
                this.RefreshMaterialList();

            // RETURN: Refreshed
            return true;
        }


        public void RefreshMaterialList()
        {
            // STEP 1: FLAG Refresh in Progress
                this._materialListRefreshInProgress = true;

            // STEP 2: Get references / ensure Material List is initialised
                Building building = this.Building;
                MaterialList.MaterialList materialList = new MaterialList.MaterialList(this, new EntityInitArgs(ObjectInitState.Virtual));
                materialList.Building = building;
                materialList.Quotation = this.DraftQuotation;       // Initialises new draft quotation if required

            // STEP 3: Clear and re-fill content
                building.WindCode.MaterialListGenerator.Fill(materialList, building);

            // STEP 4: FLAG Meterials List Current
                this._materialList = materialList;
                this._materialListRefreshInProgress = false;
                materialList.IsCurrent = true;

            // STEP 5: RAISE Refresh event
                this.OnMaterialListRefreshed();

        }

        private bool _materialListRefreshInProgress;




        /// <summary>
        /// Returns TRUE if the MaterialsList is up to date
        /// </summary>
        public bool MaterialListIsCurrent
        {
            get { return this._materialList != null && this._materialList.IsCurrent; }
        }


        /// <summary>
        /// Gets the working MaterialsList, associated with the Building linked to 
        /// this environment
        /// </summary>
        public MaterialList.MaterialList MaterialList
        {
            get
            {
                if (this._materialList == null)
                {
                    this.MaterialList = new MaterialList.MaterialList(this)
                    {
                        InitialState = ObjectInitState.Virtual
                    };
                }
                return _materialList;
            }
            set
            {
                _materialList = value;
            }
        }

        #endregion // Working MaterialsList


        #region Working Quotation

        #region Quotation Events

        /// <summary>
        /// Raised as refresh of quotation begins
        /// </summary>
        public event EventHandler QuotationRefreshing;

        /// <summary>
        /// Raised whenever the quotation is refreshed and can be 
        /// considered valid
        /// </summary>
        public event EventHandler QuotationRefreshed;

        /// <summary>
        /// Raised whenever the quotation becomes invalid (due to a change 
        /// in the building design)
        /// </summary>
        public event EventHandler QuotationInvalidated;


        /// <summary>
        /// Raised whenever a new quotation is published
        /// </summary>
        public event EventHandler<QuotationPublishedEventArgs> QuotationPublished;

        protected virtual void OnQuotationPublished(QuotationPublishedEventArgs e)
        {
            EventHandler<QuotationPublishedEventArgs> handler = this.QuotationPublished;
            if (handler != null)
                handler.Invoke(this, e);    
        }

        protected virtual void OnQuotationRefreshing()
        {
            EventHandler handler = this.QuotationRefreshing;
            if (handler != null)
                handler.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnQuotationRefreshed()
        {
            EventHandler handler = this.QuotationRefreshed;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        protected virtual void OnQuotationInvalidated()
        {
            EventHandler handler = this.QuotationInvalidated;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion // Quotation Events


        /// <summary>
        /// FLAG the quotation as invalid
        /// </summary>
        public void InvalidateQuotation()
        {
            Quotation draftQuotation = this.DraftQuotationCurrent;
            if (draftQuotation != null)
            {
                draftQuotation.ClearLineItemAmounts();
                draftQuotation.AmountIsValid = false;
            }

            this.OnQuotationInvalidated();
        }

        /// <summary>
        /// Refresh the quotation to ensure it has the most 
        /// up to date pricing
        /// </summary>
        /// <param name="forceRefresh"></param>
        /// <returns>TRUE if the quotation was refreshed. FALSE if nothing was done (because the quotation was already current)</returns>
        public bool EnsureQuotation(bool forceRefresh = false)
        {
            // STEP 1: ABORT if nothing to do
                if (this.QuotationPricingIsValid && !forceRefresh)
                    return false;

                Debug.Print("BuildingDesignEnvironment: REFRESHING QUOTATION ...");

                this.OnQuotationRefreshing();

            // STEP 2: Ensure materials list is current
                this.EnsureMaterialList(forceRefresh);

            // STEP 3: Generate quotation line items
                List<QuotationLineItem> quotationItems = this.MaterialList.ToQuotationLineItems();

            // STEP 4: Generate Total
                this.DraftQuotation.ClearLineItemAmounts();
                this.DraftQuotation.MergeLineItems(quotationItems);
                this.DraftQuotation.AmountIsValid = true;

            // STEP 5: RAISE an event
                this.OnQuotationRefreshed();

                Debug.Print("BuildingDesignEnvironment: QUOTATION REFRESHED");

            return true;
        }



        /// <summary>
        /// Returns TRUE if the Quotation is up to date
        /// </summary>
        public bool QuotationPricingIsValid
        {
            get { return this.DraftQuotationCurrent != null && this.DraftQuotationCurrent.AmountIsValid; }
        }


        public Project Project
        {
            get
            {
                if (this._project == null)
                {
                    this._project = (this.BuildingDesign != null) ? this.BuildingDesign.Parent : null;
                    if (this._project != null && !this._project.Detail.HasFlag(ObjectDetailLevel.AllProperties))
                    {
                        this._project.RefreshAllProperties();
                    }
                }

                return this._project;
            }
        }



        public Quotation PublishedQuotation
        {
            get
            {
                if (this.BuildingDesign == null)
                {
                    throw new Exception("Cannot get published quotation. The environment does not have a reference to a valid BuildingDesignResource");
                }
                return this.BuildingDesign.PublishedQuotation;
            }
        }


        /// <summary>
        /// Gets the working Quotation, associated with the Building linked to 
        /// this environment. A new draft quotation will be initialised if 
        /// necessary (i.e. if the building design does not yet have a working 
        /// quotation)
        /// </summary>
        public Quotation DraftQuotation
        {
            get
            {
                if (this.BuildingDesign == null)
                {
                    throw new Exception("Cannot get draft quotation. The environment does not have a reference to a valid BuildingDesignResource");
                }

                // Initialise a draft quotation if required
                if (this.BuildingDesign.DraftQuotation == null)
                {
                    this.BuildingDesign.DraftQuotation = Quotation.InitializeQuotation(this.BuildingDesign);
                }

                return this.BuildingDesign.DraftQuotation;
            }
        }

        /// <summary>
        /// Gets the current draft quotation (without automatically initialising a new quotation where there is no current quotation)
        /// </summary>
        protected Quotation DraftQuotationCurrent
        {
            get
            {
                if (this.BuildingDesign == null)
                    return null;

                return this.BuildingDesign.DraftQuotation;
            }
        }

        #endregion // Working Quotation



        #region Event Handlers and Invocators


        protected virtual void OnValidationUpdated(Validator sender, ValidationUpdatedArgs e)
        {
            // STEP 1: Invalidate Materials List and Quotation
                this.InvalidateMaterialList();
                this.InvalidateQuotation();

            // STEP 2: Raise event
                var handler = this.ValidationUpdated;
                if (handler != null)
                    handler(sender, e);
        }


        #endregion // Event Handlers and Invocators


    }
}
