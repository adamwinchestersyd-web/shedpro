using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.Presentation.Printing
{
    public sealed class AwningInfoCollection : Collection<AwningInfo>
    {
    }


    public sealed class AwningInfo
    {
        private Awning _awning;

        public AwningInfo(Awning awning)
        {
            this.Awning = awning;
        }



        public Awning Awning
        {
            get { return _awning; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "AwningInfo.Awning must not be null");

                _awning = value;
            }
        }


        public string AwningTypeCode
        {
            get { return this.Awning.Class.Name; }
        }

        public string AwningTypeLabel
        {
            get
            {
                string result = this.Awning.Class.Title;
                switch (result)
                {
                    case "StandardAwning":
                        result = "Standard Awning";
                        break;

                    case "BarnAwning":
                        result = "Barn Awning";
                        break;
                }

                return result;
            }
        }


        public string RoofPitchLabel
        {
            get { return String.Format("{0} degrees", this.Awning.RoofPitchDegrees); }
        }

        public string LengthLabel
        {
            get { return String.Format("{0:n0}mm", this.Awning.Length); }
        }

        public string HeightLabel
        {
            get { return String.Format("{0:n0}mm", this.Awning.RoofBaseHeight); }
        }

        public string WidthLabel
        {
            get { return String.Format("{0:n0}mm", this.Awning.Width); }
        }
    }






    public sealed class BuildingInfo
    {
        private Building _building;
        private BuildingDesignResource _buildingDesign;

        private AwningInfoCollection _frontAwningsInfo;
        private int _frontAwningsCombinedLength;
        private int _frontAwningsMaxWidth;
        private int _frontAwningsMaxHeight;
        private string _frontAwningsTypes;

        private AwningInfoCollection _rearAwningsInfo;
        private int _rearAwningsCombinedLength;
        private int _rearAwningsMaxWidth;
        private int _rearAwningsMaxHeight;
        private string _rearAwningsTypes;


        public BuildingInfo(BuildingDesignResource buildingDesign)
        {
            this.BuildingDesign = buildingDesign;
            this.Building = buildingDesign.Building;
        }


        public Building Building
        {
            get { return _building; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "BuildingInfo.Building must not be null");

                _building = value;

                this.GetAwningsInfo(ModelAxisDirection.Front, out this._frontAwningsCombinedLength, out this._frontAwningsMaxWidth, out this._frontAwningsMaxHeight, out this._frontAwningsTypes, out _frontAwningsInfo);
                this.GetAwningsInfo(ModelAxisDirection.Rear, out this._rearAwningsCombinedLength, out this._rearAwningsMaxWidth, out this._rearAwningsMaxHeight, out this._rearAwningsTypes, out _rearAwningsInfo);
            }
        }

        
        public BuildingDesignResource BuildingDesign
        {
            get { return _buildingDesign; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "BuildingInfo.BuildingDesign must not be null");
                
                _buildingDesign = value;
            }
        }


        public int FullWallsCount
        {
            get
            {
                if (_fullWallsCount == null)
                {
                    int result = 0;
                    foreach (WallSpan wallSpan in this.Building.WallSpans.GetValuesAs<WallSpan>())
                    {
                        foreach (Wall wall in wallSpan.Walls.GetValuesAs<Wall>())
                        {
                            if (wall is GableInfill || wall is TopSideWall)
                            {
                                continue;
                            }

                            result++;
                            break;
                        }
                    }

                    this._fullWallsCount = result;
                }

                return _fullWallsCount.Value;
            }
        }

        private int? _fullWallsCount;


        public int BaysCount
        {
            get { return Math.Max(this.Building.Frames.Count - 1, 0); }
        }

        public string RoofPitchLabel
        {
            get { return String.Format("{0} degrees", this.Building.RoofPitchDegrees); }
        }

        public string LengthLabel
        {
            get { return String.Format("{0:n0}mm", this.Building.Length); }
        }

        public string HeightLabel
        {
            get { return String.Format("{0:n0}mm", this.Building.Height); }
        }

        public string WidthLabel
        {
            get { return String.Format("{0:n0}mm", this.Building.Width); }
        }





        public AwningInfoCollection FrontAwningsInfo
        {
            get { return this._frontAwningsInfo; }
        }

        public int FrontAwningsCombinedLength
        {
            get { return _frontAwningsCombinedLength; }
        }
        public string FrontAwningsCombinedLengthLabel
        {
            get
            {
                return (_frontAwningsCombinedLength > 0)
                           ? String.Format("{0:n0}", _frontAwningsCombinedLength)
                           : "N/A";
            }
        }


        public int FrontAwningsMaxWidth
        {
            get { return _frontAwningsMaxWidth; }
        }
        public string FrontAwningsMaxWidthLabel
        {
            get
            {
                return (_frontAwningsMaxWidth > 0)
                           ? String.Format("{0:n0}", _frontAwningsMaxWidth)
                           : "N/A";
            }
        }


        public int FrontAwningsMaxHeight
        {
            get { return _frontAwningsMaxHeight; }
        }

        public string FrontAwningsTypes
        {
            get { return _frontAwningsTypes; }
        }



        public AwningInfoCollection RearAwningsInfo
        {
            get { return this._rearAwningsInfo; }
        }


        public int RearAwningsCombinedLength
        {
            get { return _rearAwningsCombinedLength; }
        }
        public string RearAwningsCombinedLengthLabel
        {
            get
            {
                return (_rearAwningsCombinedLength > 0)
                           ? String.Format("{0:n0}", _rearAwningsCombinedLength)
                           : "N/A";
            }
        }

        public int RearAwningsMaxWidth
        {
            get { return _rearAwningsMaxWidth; }
        }
        public string RearAwningsMaxWidthLabel
        {
            get
            {
                return (_rearAwningsMaxWidth > 0)
                           ? String.Format("{0:n0}", _rearAwningsMaxWidth)
                           : "N/A";
            }
        }

        public int RearAwningsMaxHeight
        {
            get { return _rearAwningsMaxHeight; }
        }

        public string RearAwningsTypes
        {
            get { return _rearAwningsTypes; }
        }


        private void GetAwningsInfo(ModelAxisDirection direction, out int combinedLength, out int maxWidth, out int maxHeight, out string awningTypes, out AwningInfoCollection awningsInfo)
        {
            Dictionary<string, string> awningTypesDictionary = new Dictionary<string, string>();
            maxWidth = 0;
            maxHeight = 0;
            combinedLength = 0;

            awningsInfo = new AwningInfoCollection();

            foreach (Awning awning in this.Building.Awnings.GetValuesAs<Awning>())
            {
                if (awning.Orientation != direction)
                    continue;

                var awningInfo = new AwningInfo(awning);
                awningsInfo.Add(awningInfo);

                awningTypesDictionary[awningInfo.AwningTypeCode] = awningInfo.AwningTypeLabel;

                combinedLength += (int)awning.Length;
                maxWidth = Math.Max(maxWidth, (int)awning.Width);
                maxHeight = Math.Max(maxHeight, (int) awning.RoofBaseHeight);
            }

            awningTypes = (awningTypesDictionary.Count > 0) 
                ? String.Join(", ", awningTypesDictionary.Values) 
                : "(None)";
        }


        public string RoofSheetingProfileLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.RoofSheetingProfile, "(Not Specified)"); }
        }
        public string RoofSheetingFinishLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.RoofSheetingFinish, "(Not Specified)"); }
        }
        public string BargeCapFinishLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.BargeCapFinishEffective, "(Not Specified)"); }
        }

        public string GutterProfileLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.GutterProfile, "(Not Specified)"); }
        }
        public string GutterFinishLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.GutterFinish, "(Not Specified)"); }
        }

        public string DownpipeProfileLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.DownpipeProfile, "(Not Supplied)"); }
        }
        public string DownpipeFinishLabel
        {
            get
            {
                return (this.Building.DownpipeProfile != null) 
                    ? NamedCMFObject.GetTitleOrName(this.Building.DownpipeFinishEffective, "(Not Specified)")
                    : "N/A";
            }
        }


        public string WallSheetingProfileLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.WallSheetingProfile, "(Not Specified)"); }
        }
        public string WallSheetingFinishLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Building.WallSheetingFinish, "(Not Specified)"); }
        }




        private BuildingOpeningsInfo _openingsInfo;
        private Dictionary<string, OpeningInfoGroup> _openingsInfoDictionary;

        public BuildingOpeningsInfo OpeningsInfo
        {
            get {
                return this._openingsInfo ??
                       (this._openingsInfo = new BuildingOpeningsInfo(this.OpeningsInfoDictionary));
            }
        }

        public Dictionary<string, OpeningInfoGroup> OpeningsInfoDictionary
        {
            get
            {
                return this._openingsInfoDictionary 
                    ?? (this._openingsInfoDictionary = OpeningInfo.GetOpeningInfoGroups(this.Building));
            }
        }




        private FloorInfoGroupCollection _floorsInfoSlabsOnly;
        private FloorInfoGroupCollection _floorsInfo;
        private Dictionary<string, FloorInfoGroup> _floorsInfoDictionary;

        public FloorInfoGroupCollection FloorsInfoSlabsOnly
        {
            get
            {
                if (_floorsInfoSlabsOnly == null)
                {
                    _floorsInfoSlabsOnly = new FloorInfoGroupCollection();
                    foreach (var floorInfo in this.FloorsInfoDictionary.Values)
                    {
                        if (floorInfo.Items[0].Floor.DefinitionMasterPart is SlabFloorPart)
                        {
                            _floorsInfoSlabsOnly.Add(floorInfo);    
                        }
                    }
                }

                return _floorsInfoSlabsOnly;
            }
        }

        public FloorInfoGroupCollection FloorsInfo
        {
            get
            {
                return this._floorsInfo ??
                       (this._floorsInfo = new FloorInfoGroupCollection(this.FloorsInfoDictionary));
            }
        }

        public Dictionary<string, FloorInfoGroup> FloorsInfoDictionary
        {
            get
            {
                return this._floorsInfoDictionary
                    ?? (this._floorsInfoDictionary = FloorInfo.GetFloorInfoGroups(this.Building));
            }
        }



    }
}
