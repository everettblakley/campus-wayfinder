using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;

namespace WayFinder
{
    /// <summary>
    /// View model for the main window
    /// </summary>
    public class MainWindowViewModel : BaseViewModel
    {
        #region Public Properties

        public SceneViewModel SceneViewModel { get; set; }

        public bool RoutingAvailable
        {
            get
            {
                var svm = SceneViewModel;
                return !(string.IsNullOrEmpty(svm.SelectedStartBuilding) || string.IsNullOrEmpty(svm.SelectedDestinationBuilding) ||
                    string.IsNullOrEmpty(svm.SelectedStartRoom) || string.IsNullOrEmpty(svm.SelectedDestinationRoom));
            }
        }

        /// <summary>
        /// The current menu
        /// </summary>
        public ApplicationMenuType CurrentMenu { get; set; } = ApplicationMenuType.MainMenu;

        #endregion

        #region Commands

        /// <summary>
        /// Command to clear the selected buildings
        /// </summary>
        public ICommand ClearCommand { get; set; }

        /// <summary>
        /// Command to zoom to the approprate route features
        /// </summary>
        public ICommand ZoomToRouteCommand { get; set; }

        /// <summary>
        /// Command to compute and find the route
        /// </summary>
        public ICommand FindRouteCommand { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public MainWindowViewModel()
        {
            // Construct the SceneViewModel
            SceneViewModel = new SceneViewModel();

            // Set up commands
            ClearCommand = new RelayCommand(Clear);
            ZoomToRouteCommand = new RelayCommand(PerformZoom);
            FindRouteCommand = new RelayCommand(async () => await FindRouteAsync());
        }

        #endregion

        #region Private Members

        /// <summary>
        /// Method to perform requisite logic to clear the window
        /// </summary>
        private void Clear()
        {
            // Call the clear method on the SceneViewModel
            SceneViewModel.Clear();
        }

        /// <summary>
        /// Calls methods on the <see cref="SceneViewModel"/> to zoom to appropriate features
        /// </summary>
        private void PerformZoom()
        {

        }

        /// <summary>
        /// Calls the appropriate methods on the <see cref="SceneViewModel"/> to compute the route
        /// </summary>
        /// <returns></returns>
        private async Task FindRouteAsync()
        {
            await Task.CompletedTask;
        }

        #endregion

    }
}
