using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.Tasks.NetworkAnalysis;
using Esri.ArcGISRuntime.UI;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace WayFinder
{
    /// <summary>
    /// View model for the main window
    /// </summary>
    public class MainWindowViewModel : BaseViewModel
    {

        #region Private Properties

        #endregion

        #region Public Properties

        public SceneViewModel SceneViewModel { get; set; }

        /// <summary>
        /// The current menu
        /// </summary>
        public ApplicationMenuType CurrentMenu { get; set; } = ApplicationMenuType.MainMenu;

        public bool IsLoading { get; private set; } = true;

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

            SceneViewModel.Scene.Loaded += Scene_Loaded;
        }

        private void Scene_Loaded(object sender, EventArgs e)
        {
            IsLoading = false;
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
            IsLoading = true;

            try
            {
                // Extract the stops from the Scene View Model
                List<Stop> stops = SceneViewModel.GetStops();

                // Computer the route
                GraphicsOverlay routeGraphics = await RouteSolver.Solve(SceneViewModel.Scene?.TransportationNetworks.FirstOrDefault(), stops);

                // Add the graphic to the SceneViewModel
                SceneViewModel.GraphicsOverlays.Add(routeGraphics);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Could not solve route");
            }
            finally
            {
                IsLoading = false;
            }

        }

        #endregion

    }
}
