

using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WayFinder
{
    /// <summary>
    /// View Model to handle displaying the <see cref="Scene"/>
    /// </summary>
    public class SceneViewModel : BaseViewModel
    {
        #region Private Members

        /// <summary>
        /// The scene which will be displayed
        /// </summary>
        private Scene _scene;

        /// <summary>
        /// Location of the water building
        /// </summary>
        private readonly MapPoint waterBuilding = new MapPoint(-112.87, 49.68, SpatialReferences.Wgs84);

        /// <summary>
        /// Camera for the scene
        /// </summary>
        private Camera camera;

        // Dictionary that associates names with basemaps
        private readonly Dictionary<string, Basemap> _basemapOptions = new Dictionary<string, Basemap>()
        {
            {"Streets (Raster)", Basemap.CreateStreets()},
            {"Streets (Vector)", Basemap.CreateStreetsVector()},
            {"Streets - Night (Vector)", Basemap.CreateStreetsNightVector()},
            {"Imagery (Raster)", Basemap.CreateImagery()},
            {"Imagery with Labels (Raster)", Basemap.CreateImageryWithLabels()},
            {"Imagery with Labels (Vector)", Basemap.CreateImageryWithLabelsVector()},
            {"Dark Gray Canvas (Vector)", Basemap.CreateDarkGrayCanvasVector()},
            {"Light Gray Canvas (Raster)", Basemap.CreateLightGrayCanvas()},
            {"Light Gray Canvas (Vector)", Basemap.CreateLightGrayCanvasVector()},
            {"Navigation (Vector)", Basemap.CreateNavigationVector()},
            {"OpenStreetMap (Raster)", Basemap.CreateOpenStreetMap()}
        };

        #endregion

        #region Public Properties

        /// <summary>
        /// Public getter and setter for the scene
        /// </summary>
        public Scene Scene
        {
            get { return _scene; }
            set { _scene = value; OnPropertyChanged(); }
        }

        #endregion

        #region Public Commands

        /// <summary>
        /// Command to change the basemap of the scene
        /// </summary>
        public ICommand ChangeBaseMap { get; set; }

        public ICommand MoveForwardCommand { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public SceneViewModel()
        {
            // Instantiate the camera
            camera = new Camera(waterBuilding, 1000, 0, 0, 0);

            // Initialize the scene
            _scene = new Scene
            {
                Basemap = Basemap.CreateLightGrayCanvas(),
                InitialViewpoint = new Viewpoint(waterBuilding, camera)
            };

            ChangeBaseMap = new RelayCommand(OnBaseMapSelectionChanged);
            MoveForwardCommand = new RelayCommand(async () => await OnMoveForward());

        }

        #endregion

        #region Commands

        private async Task OnMoveForward()
        {
            await Task.Delay(1);
        }


        private void OnBaseMapSelectionChanged()
        {
            var basemap = _scene.Basemap;
        }

        #endregion

    }
}
