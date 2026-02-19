using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingModel;

namespace ForeSite.Presentation.Printing
{
    public static class PrintViewModelHelpers
    {

        public static int AssignBuilding<T>(IEnumerable<T> viewModels, Building building)
        {
            int assignedCount = 0;
            foreach (var item in viewModels)
            {
                if (AssignBuilding((object)item, building))
                {
                    assignedCount++;
                }
            }

            return assignedCount;
        }

        public static bool AssignBuilding(object viewModel, Building building)
        {
            var viewModelNative = viewModel as IBuildingViewModel;
            if (viewModelNative == null)
                return false;

            return AssignBuilding(viewModelNative, building);
        }

        public static bool AssignBuilding(IBuildingViewModel viewModel, Building building)
        {
            if (viewModel == null)
                return false;

            viewModel.Building = building;
            return true;
        }
    }
}
