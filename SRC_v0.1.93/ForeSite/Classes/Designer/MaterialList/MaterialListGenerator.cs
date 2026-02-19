using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.Designer.MaterialList
{
    public abstract class MaterialListGenerator
    {
        #region Field Declarations
        private CMFSerial _serialLastRefreshed;
        private WindCode.WindCode _windCode;

        #endregion // Field Declarations

        public WindCode.WindCode WindCode
        {
            get { return _windCode; }
            protected set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "MaterialListGenerator Wind Code cannot be null");

                if (value.Settings == null)
                    throw new ArgumentException(String.Format("Cannot use specified wind code ({0}) because it does not contain a valid Settings coillection", value.Title), "value");

                _windCode = value;
            }
        }

        public WindCodeSettings WindCodeSettings
        {
            get { return this._windCode != null ? this._windCode.Settings : null; }
        }


        protected MaterialListGenerator(WindCode.WindCode windCode)
        {
            this.WindCode = windCode;
        }


        public void Fill(MaterialList result, Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building", "Null building passed to MaterialListGenerator");

            if (result == null)
            {
                throw new ArgumentNullException("result", "MaterialListGenerator requires a MaterialList object to fill");
            }


            if (!Entity.EntityReferencesAreEqual(building.WindCode, this.WindCode))
            {
                throw new ArgumentException("Building uses a different WindCode to the MaterialListGenerator");
            }


            if (result.Building != null && result.Building != building)
            {
                throw new ArgumentException("building", "Specified material list is for a different building");
            }
            if (result.Building == null)
            {
                result.Building = building;
            }

            if (result.DomainPartsCatalog == null)
            {
                // Could not get a domain parts catalog
                result.AppendError(building, String.Format("There is no master parts catalogue active for the organisation \"{0}\". Ensure that a master parts catalogue is configured and that it has not expired.", NamedCMFObject.GetTitleOrName(result.Domain)));
                return;
            }


            this.DoFill(result, building);
        }

        protected abstract void DoFill(MaterialList result, Building building);

    }
}
