using System;

namespace WayFinder
{
    public abstract class BaseBuildingSelectionViewModel<TKey, TValue> : BaseSelectionViewModel<TKey, TValue>
        where TKey : IComparable
        where TValue : IComparable
    {

        public BaseBuildingSelectionViewModel(BuildingType type)
        {
            BuildingType = type;
        }

        protected readonly BuildingType BuildingType;

    }
}
