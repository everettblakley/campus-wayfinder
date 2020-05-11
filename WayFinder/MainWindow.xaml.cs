using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WayFinder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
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

        /// <summary>
        /// Location of the water building
        /// </summary>
        private readonly MapPoint waterBuilding = new MapPoint(-112.87, 49.68, SpatialReferences.Wgs84);

        private Camera camera;

        public MainWindow()
        {
            InitializeComponent();

            Initialize();
        }

        /// <summary>
        /// Create scene, load base map, and set extent 
        /// </summary>
        private void Initialize()
        {
            // Instantiate the camera
            camera = new Camera(waterBuilding, 1000, 0, 0, 0);

            // Create new scene with basemap and initial viewpoint
            Scene scene = new Scene
            {
                Basemap = _basemapOptions.Values.First(),
                InitialViewpoint = new Viewpoint(waterBuilding, camera)
            };

            // Set the scene on the scene view
            MainSceneView.Scene = scene;

            // Set the basemap titles as a items source for the combo box
            BasemapChooser.ItemsSource = _basemapOptions.Keys;

            // Show the first basemap in the list
            BasemapChooser.SelectedIndex = 0;
        }

        private void OnBasemapChooserSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Get the title of the selected basemap
            string selectedBasemapTtile = e.AddedItems[0].ToString();

            // Retrieve the basemap from the dictionary
            MainSceneView.Scene.Basemap = _basemapOptions[selectedBasemapTtile];
        }
    }
}
