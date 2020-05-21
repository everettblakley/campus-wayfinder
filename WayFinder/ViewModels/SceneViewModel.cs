using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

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
        private bool _busy { get; set; } = false;

        /// <summary>
        /// Private scene variable
        /// </summary>
        private Scene _scene { get; set; }

        /// <summary>
        /// The finishing building
        /// </summary>
        private string _startingBuilding { get; set; } = string.Empty;

        /// <summary>
        /// The ending building
        /// </summary>
        private string _destinationBuilding { get; set; } = string.Empty;

        /// <summary>
        /// Clears the current settings and returns to original viewpoint
        /// </summary>
        internal void Reset()
        {
            // Reset the selected buildings
            _startingBuilding = string.Empty;
            _destinationBuilding = string.Empty;
        }

        /// <summary>
        /// List of all buildings in the BuildingOutlines layer
        /// </summary>
        private FeatureQueryResult _buildingOptions { get; set; }

        /// <summary>
        /// Default camera position for when the application first loads
        /// </summary>
        private readonly static Camera defaultCamera = new Camera(new MapPoint(-112.8523, 49.6758, 1222.2906), 274.3300, 70.0749, 0);

        /// <summary>
        /// Private camera variable
        /// </summary>
        private Camera _camera { get; set; } = defaultCamera;

        /// <summary>
        /// The Building Outlines feature layer
        /// </summary>
        private FeatureLayer _buildingOutlinesLayer { get; set; }

        /// <summary>
        /// DEPRECIATED??? Leaving here for now
        /// Feature layer for the camera positions for each building, used when setting the 
        /// camera within the <see cref="SetCameraPositionToBuilding(string)"/> method
        /// </summary>
        private FeatureLayer _cameraPositionsLayer { get; set; }

        /// <summary>
        /// The rooms feature layer
        /// </summary>
        private FeatureLayer _roomsLayer { get; set; }

        /// <summary>
        /// The envelope that contains the start and destination buildings
        /// </summary>
        private Envelope _envelope { get; set; }

        /// <summary>
        /// The straight line path between the start and destination buildings
        /// </summary>
        private LineSegment _lineSegment { get; set; }

        /// <summary>
        /// Any graphics to be displayed on the scene
        /// </summary>
        private GraphicsOverlay _graphicsOverlay { get; set; }

        /// <summary>
        /// Surface to get elevation properties from
        /// </summary>
        private Surface _baseSurface { get; set; }

        /// <summary>
        /// Private variable to store a collection of selected buildings, which will be used for symbology
        /// </summary>
        private IEnumerable<Feature> _selectedBuildings { get; set; }

        #endregion

        #region Public Properties

        /// <summary>
        /// Public getter for the busy flag
        /// </summary>
        public bool Busy
        {
            get { return _busy; }
            private set { _busy = value; }
        }

        /// <summary>
        /// Public getter/setter for the scene
        /// </summary>
        public Scene Scene
        {
            get { return _scene; }
            set { _scene = value; }
        }

        /// <summary>
        /// Public getter for the Building outlines layer
        /// </summary>
        public FeatureLayer BuildingOutlinesLayer => _buildingOutlinesLayer;

        /// <summary>
        /// Public getter/setter for the selected starting building combo box
        /// </summary>
        public string SelectedStartedBuilding
        {
            get { return _startingBuilding; }
            set
            {
                // Set the value of the combo box
                _startingBuilding = value;

                // Refresh the envelope with the new settings
                Dispatcher.CurrentDispatcher.InvokeAsync(async () => await SetViewpointElements());
            }
        }

        /// <summary>
        /// Public gette/setter for the selected destination building combo box
        /// </summary>
        public string SelectedDestinationBuilding
        {
            get { return _destinationBuilding; }
            set
            {
                // Set the value of the combo box
                _destinationBuilding = value;

                // Refresh the envelope with the new settings
                Dispatcher.CurrentDispatcher.InvokeAsync(async () => await SetViewpointElements());
            }
        }

        /// <summary>
        /// Public getter/setter for the values in the Buildings combo box
        /// </summary>
        public FeatureQueryResult BuildingOptions
        {
            get { return _buildingOptions; }
            set { _buildingOptions = value; }
        }

        /// <summary>
        /// Public getter and private setter for the camera property, which the SceneView is bound too
        /// </summary>
        public Camera Camera
        {
            get { return _camera; }
            private set { _camera = value; }
        }

        /// <summary>
        /// Public getter/setter for the envelope that contains the start and destination buildings
        /// </summary>
        public Envelope Envelope
        {
            get { return _envelope; }
            set { _envelope = value; }
        }

        /// <summary>
        /// Public getter/setter for the line segment connecting the start and destination points
        /// </summary>
        public LineSegment LineSegment
        {
            get { return _lineSegment; }
            set { _lineSegment = value; }
        }

        /// <summary>
        /// Public getter/setter for any graphics to be displayed on the map
        /// </summary>
        public GraphicsOverlay GraphicsOverlay
        {
            get { return _graphicsOverlay; }
            set { _graphicsOverlay = value; }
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

        #endregion

        #region Private Methods

        /// <summary>
        /// Event listener for when the Building Outlines are done loading
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Scene_Loaded(object sender, EventArgs e)
        {
            // Set the building options 
            var queryParams = new QueryParameters();
            BuildingOptions = await _buildingOutlinesLayer.FeatureTable.QueryFeaturesAsync(queryParams);
        }

        /// <summary>
        /// Loads the required data for the scene, adds the layers, and sets the initial viewport
        /// </summary>
        private async void LoadScene()
        {
            try
            {
                // Initialize the new graphics
                //GraphicsOverlay = new GraphicsOverlay();

                // Set the base map
                //Scene.Basemap = Basemap.CreateTopographic();

                // Load the required data
                await LoadBuidlingOutlines();
                await LoadRooms();

                // Clear the layers from the scene
                Scene.OperationalLayers.Clear();

                // Add event listener for when the scene is loaded
                Scene.Loaded += Scene_Loaded;

                _baseSurface = new Surface();
                _baseSurface.ElevationSources.Add(new ArcGISTiledElevationSource(new Uri(DataUrls.ElevationSource)));

                // Add elevationSource to BaseSurface's ElevationSources
                Scene.BaseSurface = _baseSurface;

                // Load the layers into the scene
                Scene.OperationalLayers.Add(_buildingOutlinesLayer);
                Scene.OperationalLayers.Add(_roomsLayer);

                // Set the view point
                Scene.InitialViewpoint = new Viewpoint(_buildingOutlinesLayer.FullExtent);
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
            // Load the buildings layer from the shapefile
            _buildingOutlinesLayer = await LoadFeatureLayer(Shapefiles.BuildingOutlinesShapefile);

            _buildingOutlinesLayer.RenderingMode = FeatureRenderingMode.Dynamic;

            // Create a new simple line symbol for the building outlines
            SimpleLineSymbol buildingOutlineLineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, Color.Tan, 1);

            // Create a new simple fill symbol for the building outlines
            SimpleFillSymbol buildingOutlineFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Null, Color.Moccasin, buildingOutlineLineSymbol);

            // Create a new simple renderer for the building outlines
            SimpleRenderer renderer = new SimpleRenderer(buildingOutlineFillSymbol);

            // Get the scene properties from the simple renderer
            RendererSceneProperties rendererSceneProperties = renderer.SceneProperties;

            // Set extrusion properties for the building outlines layer
            rendererSceneProperties.ExtrusionMode = ExtrusionMode.BaseHeight;
            rendererSceneProperties.ExtrusionExpression = "[BHEIGHT]";
            _buildingOutlinesLayer.Renderer = renderer;

            await _buildingOutlinesLayer.LoadAsync();
        }

        /// <summary>
        /// Loads the rooms feature layer from the shapefil and set the symbology
        /// </summary>
        /// <returns></returns>
        private async Task LoadRooms()
        {
            _roomsLayer = await LoadFeatureLayer(Shapefiles.RoomsShapefile);

            _roomsLayer.SceneProperties.SurfacePlacement = SurfacePlacement.Absolute;
        }

        /// <summary>
        /// Load a feature layer from a shapefile path
        /// </summary>
        /// <param name="filename">Name of the shapefile (including the .shp extension)</param>
        /// <param name="layer">Feature layer to load this shapefile into</param>
        /// <returns></returns>
        private async Task<FeatureLayer> LoadFeatureLayer(string filename)
        {
            // Get the full path
            var shapefilePath = Shapefiles.GetShapefilePath(filename);

            if (shapefilePath == string.Empty)
                throw new Exception("No shapefile provided for " + filename);

            // Load the shapefile
            ShapefileFeatureTable shapefile = await ShapefileFeatureTable.OpenAsync(shapefilePath);

            // Construct feature layer from shapefile
            var layer = new FeatureLayer(shapefile);

            // Load the layers
            await layer.LoadAsync();

            return layer;
        }

        /// <summary>
        /// Return a query of the buildings layer based on the building name
        /// </summary>
        /// <param name="buildingName">Name of the building</param>
        /// <returns></returns>
        private async Task<List<Feature>> QueryBuildingOutlines(string buildingName)
        {
            // Escape any single quotations within the building name
            buildingName = buildingName.Replace("'", "''");

            // Set the query parameter to select the building with the same name
            var query = new QueryParameters()
            {
                WhereClause = string.Format("BNAME = '{0}'", buildingName)
            };

            // Query the buildings for the matching name
            var queryResult = await _buildingOutlinesLayer.FeatureTable.QueryFeaturesAsync(query);

            return queryResult.ToList();
        }

        /// <summary>
        /// Create an envelope of all features and expand it by 1.5 times
        /// </summary>
        /// <param name="features">Input features</param>
        /// <returns></returns>
        private async Task<Envelope> GetSelectionEnvelope(IEnumerable<Feature> features)
        {
            if (features.Count() == 0)
                throw new Exception("No input futres to generate envelope");

            // Create the envelope builder
            EnvelopeBuilder envelopeBuilder = new EnvelopeBuilder(features.First().Geometry.SpatialReference);

            // Iterate through input features and add their extent to the envelope builder
            features.ToList().ForEach(feature => envelopeBuilder.UnionOf(feature.Geometry.Extent));

            // Expand it by 1.3 to fit within the window
            envelopeBuilder.Expand(1.3);

            // Set the vertical coordinates for the envelope
            var centerPointElevation = await _baseSurface.GetElevationAsync(envelopeBuilder.Center);
            envelopeBuilder.SetZ(centerPointElevation, centerPointElevation);

            return envelopeBuilder.Extent;
        }

        /// <summary>
        /// Sets the relvant properties for the SceneView Viewpoint
        /// If both start and destination building are set, compute the line segment between them
        /// Else, compute the envelope of the property that was just set
        /// </summary>
        /// <returns></returns>
        private async Task SetViewpointElements()
        {
            try
            {
                Busy = true;
                // Initialize envelope features
                IEnumerable<Feature> features = new List<Feature>();

                // Get starting features
                IEnumerable<Feature> startingFeatures = await QueryBuildingOutlines(_startingBuilding);

                // Get destination features
                IEnumerable<Feature> destinationFeatures = await QueryBuildingOutlines(_destinationBuilding);

                /** Will work on this later, maybe implement a solution that finds the longest lines between
                 * vertices of a convex hull
                // If both points are set, we only want the line connecting them
                if (startingFeatures.Count() >= 1 && destinationFeatures.Count() >= 1)
                {
                    // Get the centers of the selected features
                    MapPoint startPoint = startingFeatures.First().Geometry.Extent?.GetCenter();
                    MapPoint endPoint = destinationFeatures.First().Geometry.Extent?.GetCenter();

                    // Create the line segment connecting them, and then return
                    LineSegment line = new LineSegment(startPoint, endPoint);
                    LineSegment = line;
                    return;
                }
                */

                // Add starting and destination features to list
                features = features.Concat(startingFeatures);
                features = features.Concat(destinationFeatures);

                // If there are no features, something went wrong, so we return
                if (features.Count() == 0)
                    return;

                // Calculate envelope of features
                Envelope envelope = await GetSelectionEnvelope(features);

                Envelope = envelope;
            }
            finally
            {
                Busy = false;
            }
        }

        #endregion
    }
}

