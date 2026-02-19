using System;
using System.Collections.Generic;

using System.Windows;
using System.Windows.Media;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Dimensioning;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;


namespace ForeSite.Designer.BuildingModel
{
    public interface IMullionParent
    {
        Gridline MullionsGridlineX { get; }

        //void AddMullion(Mullion mullion, PropertySetArgs propSetArgs);
        //void InsertMullion(Mullion mullion, int atIndex, PropertySetArgs propSetArgs); //Deprecate?
        //Component DeleteMullion(int atIndex, PropertySetArgs propSetArgs);
        //Mullion GetMullion(int atIndex); //Deprecate?
        OrderedChildEntityPropertyValue Mullions { get; }


        /// <summary>
        /// Returns height for mullion top at specific point. This is usually the rafter bottom (but 
        /// could be the underside of various brackets etc). It is a height at a specific point, so 
        /// to calculate a mullion's height the lower of the two front/rear coordinates of the 
        /// mullion section will need to be used.
        /// </summary>
        /// <param name="zCoordinate"></param>
        /// <returns></returns>
        double GetMullionTopCoordinateAt(double zCoordinate);
    }
}
