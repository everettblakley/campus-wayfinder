using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace WayFinder
{
    /// <summary>
    /// View Model to handle displaying the <see cref="Scene"/>
    /// </summary>
    public class SceneViewModel : BaseViewModel
    {
        #region Private Members

        /// <summary>
        /// Private variable which will be set when an operation is being perform as to not do things multiple times
        /// </summary>
        private bool busy { get; set; } = false;

        /// <summary>
        /// Private scene variable
        /// </summary>
        private Scene scene { get; set; }

        /// <summary>
        /// Currently selected building
        /// </summary>
        private string selectedBuilding { get; set; } = "";

        /// <summary>
        /// List of all buildings in the BuildingOutlines layer
        /// </summary>
        private FeatureQueryResult buidlingOptions { get; set; }

        /// <summary>
        /// Default camera position for when the application first loads
        /// </summary>
        private readonly static Camera defaultCamera = new Camera(new MapPoint(-112.8523, 49.6758, 421.0894), 274.3300, 61.9103, 0);

        /// <summary>
        /// Private camera variable
        /// </summary>
        private Camera camera { get; set; } = defaultCamera;

        /// <summary>
        /// The Building Outlines feature layer
        /// </summary>
        private FeatureLayer BuildingOutlinesLayer { get; set; }

        /// <summary>
        /// Feature layer for the camera positions for each building, used when setting the camera within the <see cref="SetCameraPositionToBuilding(string)"/> method
        /// </summary>
        private FeatureLayer CameraPositionsLayer { get; set; }

        #endregion

        #region Public Properties

        /// <summary>
        /// Public getter for the busy flag
        /// </summary>
        public bool Busy
        {
            get { return busy; }
            private set { busy = value; }
        }

        public Scene Scene
        {
            get { return scene; }
            set { scene = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Public getter/setter for the selected building combo box
        /// </summary>
        public string SelectedBuilding
        {
            get { return selectedBuilding; }
            set
            {
                // Set the scene extent to the selected value
                SetCameraPositionToBuilding(value);

                // Set the value of the combo box
                selectedBuilding = value;
            }
        }

        /// <summary>
        /// Public getter/setter for the values in the Buildings combo box
        /// </summary>
        public FeatureQueryResult BuildingOptions
        {
            get { return buidlingOptions; }
            set { buidlingOptions = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Public getter and private setter for the camera property, which the SceneView is bound too
        /// </summary>
        public Camera Camera
        {
            get { return camera; }
            private set { camera = value; OnPropertyChanged(); }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public SceneViewModel()
        {
            // Initialize the Scene
            Scene = new Scene();

            // Load required data needed
            LoadScene();
        }

        /// <summary>
        /// Event listener for when the Building Outlines are done loading
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Scene_Loaded(object sender, EventArgs e)
        {
            // Set the building options 
            var queryParams = new QueryParameters();
            BuildingOptions = await BuildingOutlinesLayer.FeatureTable.QueryFeaturesAsync(queryParams);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Loads the required data for the scene, adds the layers, and sets the initial viewport
        /// </summary>
        private async void LoadScene()
        {
            try
            {
                Scene.Basemap = Basemap.CreateTopographic();

                // Load the required data
                await LoadBuidlingOutlines();
                await LoadCameraPositions();

                // Clear the layers from the scene
                Scene.OperationalLayers.Clear();

                // Add event listener for when the scene is loaded
                Scene.Loaded += Scene_Loaded;

                // Load the layers into the scene
                Scene.OperationalLayers.Add(BuildingOutlinesLayer);
                //_scene.OperationalLayers.Add(BuildingStructureLayer);

                // Set the view point
                Scene.InitialViewpoint = new Viewpoint(BuildingOutlinesLayer.FullExtent);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// Loads the building outlines feature layer and sets up the symbology
        /// </summary>
        private async Task LoadBuidlingOutlines()
        {
            // Load the Building Outlines from a shapefile
            // TODO: Figure out why the hell I can't load it from a feature layer
            var buidlingOutlinesPath = Shapefiles.GetShapefilePath(Shapefiles.BuildingOutlinesShapefile);

            if (buidlingOutlinesPath == string.Empty)
                throw new Exception("No Building Outlines layer");

            ShapefileFeatureTable shapefile = await ShapefileFeatureTable.OpenAsync(buidlingOutlinesPath);

            // Construct the BuildingOutlinesLayers
            BuildingOutlinesLayer = new FeatureLayer(shapefile)
            {
                // Set rendering mode to dynamic to allow for extrusion
                RenderingMode = FeatureRenderingMode.Dynamic
            };

            // Create a new simple line symbol for the building outlines
            SimpleLineSymbol buildingOutlineLineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, System.Drawing.Color.Tan, 1);

            // Create a new simple fill symbol for the building outlines
            SimpleFillSymbol buildingOutlineFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, System.Drawing.Color.Moccasin, buildingOutlineLineSymbol);

            // Create a new simple renderer for the building outlines
            SimpleRenderer renderer = new SimpleRenderer(buildingOutlineFillSymbol);

            // Get the scene properties from the simple renderer
            RendererSceneProperties rendererSceneProperties = renderer.SceneProperties;

            // Set extrusion properties for the building outlines layer
            rendererSceneProperties.ExtrusionMode = ExtrusionMode.BaseHeight;
            rendererSceneProperties.ExtrusionExpression = "[BHEIGHT]";
            BuildingOutlinesLayer.Renderer = renderer;

            await BuildingOutlinesLayer.LoadAsync();
        }

        /// <summary>
        /// Loads the building camera positions feature layer
        /// </summary>
        /// <returns></returns>
        private async Task LoadCameraPositions()
        {
            // Get the path to the camera positions shapefile
            var cameraPositionsPath = Shapefiles.GetShapefilePath(Shapefiles.CameraPositionsShapefile);

            if (cameraPositionsPath == string.Empty)
                throw new Exception("No camera positions layer");

            // Load the shapefile
            ShapefileFeatureTable shapefile = await ShapefileFeatureTable.OpenAsync(cameraPositionsPath);

            // Construct feature later from shapefile
            CameraPositionsLayer = new FeatureLayer(shapefile);

            // Load the layer 
            await CameraPositionsLayer.LoadAsync();
        }

        /// <summary>
        /// Helper function to query the BuildingOutlines and move the camera to the extent of the building
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private async Task SetCameraPositionToBuilding(string buidlingName)
        {
            try
            {
                // Escape any single quotations within the building name
                buidlingName = buidlingName.Replace("'", "''");

                // Set the query parameter to select the building with the same name
                var query = new QueryParameters()
                {
                    WhereClause = string.Format("BNAME = '{0}'", buidlingName)
                };

                // Query the buildings for the matching name
                var queryResult = await CameraPositionsLayer.FeatureTable.QueryFeaturesAsync(query);

                // Convert query result to list
                var featureList = queryResult.ToList();

                if (featureList.Count() != 1)
                {
                    // Something went wrong... terribly wrong...
                    MessageBox.Show(string.Format("{0} features found using query {1}", featureList.Count(), query.WhereClause), "Something happened...");
                    throw new Exception("IT'S BROKEN");
                }

                // Get first camera from list
                var selectedCamera = featureList.First();

                // Get the camera attributes
                var cameraAttr = selectedCamera.Attributes;

                // Set the private camera to a new camera with the appropriate parameters
                // This should kick off the CameraAttachedProperty attached property on the SceneView
                Camera = new Camera((MapPoint)selectedCamera.Geometry, 
                    (double)cameraAttr["HEADING"], 
                    (double)cameraAttr["PITCH"], 
                    (double)cameraAttr["ROLL"]);

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Something went wrong...");
            }
        }

        #endregion
    }
}
