using System.Threading.Tasks;

namespace WayFinder
{
    public class FloorSelectionViewModel : BaseBuildingSelectionViewModel<int, string>
    {
        public FloorSelectionViewModel(BuildingType type) : base(type) { }

        /// <summary>
        /// Override to do... stuff
        /// </summary>
        protected override async void CallAfterOptionsSet()
        {
            await Task.CompletedTask;
        }

        /// <summary>
        /// Override to zoom to the selected room
        /// </summary>
        protected override async void CallAfterOptionSelected()
        {
            await Task.CompletedTask;
        }
    }
}
