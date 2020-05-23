using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.RightsManagement;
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
        #region Private Properties

        #region Miscellaneous

        /// <summary>
        /// Private variable which will be set when an operation is being perform as to not do things multiple times
        /// </summary>
        private bool _busy { get; set; } = false;

        /// <summary>
        /// Private scene variable
        /// </summary>
        private Scene _scene { get; set; }

        /// <summary>
        /// Surface to get elevation properties from
        /// </summary>
        private Surface _baseSurface { get; set; }

        /// <summary>
        /// Private variable to show no features in a layer
        /// </summary>
        private static string _showNoFeaturesQuery = "OBJECTID IS NULL";

        #endregion

        #region Private SceneView Properties

        /// <summary>
        /// Default camera position for when the application first loads
        /// </summary>
        private readonly static Camera defaultCamera = new Camera(new MapPoint(-112.8523, 49.6758, 1222.2906), 274.3300, 70.0749, 0);

        /// <summary>
        /// Private camera variable
        /// </summary>
        private Camera _camera { get; set; } = defaultCamera;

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

        #endregion

        #region Private Feature Layer Properties

        /// <summary>
        /// The Building Outlines feature layer with a solid fill
        /// </summary>
        private static FeatureLayer _buildingOutlinesSolidLayer { get; set; }

        /// <summary>
        /// The building outlines feature layer with no fill
        /// </summary>
        private static FeatureLayer _buildingOutlinesWireLayer { get; set; }

        /// <summary>
        /// The rooms feature layer
        /// </summary>
        private static FeatureLayer _roomsLayer { get; set; }
        
        /// <summary>
        /// The endpoints feature layer
        /// </summary>
        private static FeatureTable _endpointsTable { get; set; }

        #endregion

        #region Private Building Properies

        private SortedDictionary<string, string> _startBuildingOptions { get; set; }
        private SortedDictionary<string, string> _destinationBuildingOptions { get; set; }
        private string _selectedStartBuildingKey { get; set; }
        private string _selectedDestinationBuildingKey { get; set; }

        #endregion

        #region Private Room Properies

        private SortedDictionary<string, string> _startBuildingRoomOptions { get; set; }
        private SortedDictionary<string, string> _destinationBuildingRoomOptions { get; set; }
        private string _selectedStartRoomKey { get; set; }
        private string _selectDestinationRoomKey { get; set; }

        #endregion

        #region Private Building Floor Properies

        private SortedDictionary<int, string> _startBuildingFloorOptions { get; set; }
        private SortedDictionary<int, string> _destinationBuildingFloorOptions { get; set; }
        private int _selectedStartFloorKey { get; set; } = -1;
        private int _selectedDestinationFloorKey { get; set; } = -1;

        #endregion

        #endregion

        #region Public Properties

        #region Misc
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

        public FeatureLayer BuidlingOutlines => _buildingOutlinesSolidLayer; 
        #endregion

        #region Public SceneView Properties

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

        #region Public Building Selection Properties

        public SortedDictionary<string, string> StartBuildingOptions
        {
            get { return _startBuildingOptions; }
            set
            {
                _startBuildingOptions = value;

            }
        }
        public SortedDictionary<string, string> DestinationBuildingOptions
        {
            get { return _destinationBuildingOptions; }
            set
            {
                _destinationBuildingOptions = value;

            }
        }
        public string SelectedStartBuilding
        {
            get { return _selectedStartBuildingKey; }
            set
            {
                _selectedStartBuildingKey = value;
                Dispatcher.CurrentDispatcher.InvokeAsync(async () => await SetViewpointElements());

            }
        }
        public string SelectedDestinationBuilding
        {
            get { return _selectedDestinationBuildingKey; }
            set
            {
                _selectedDestinationBuildingKey = value;
                Dispatcher.CurrentDispatcher.InvokeAsync(async () => await SetViewpointElements());
            }
        }

        #endregion

        #region Public Room Selection Properties

        public SortedDictionary<string, string> StartBuildingRoomOptions
        {
            get { return _startBuildingRoomOptions; }
            set
            {
                _startBuildingRoomOptions = value;
            }
        }
        public SortedDictionary<string, string> DestinationBuildingRoomOptions
        {
            get { return _destinationBuildingRoomOptions; }
            set
            {
                _destinationBuildingRoomOptions = value;
            }
        }
        public string SelectedStartRoom
        {
            get { return _selectedStartBuildingKey; }
            set
            {
                _selectedStartRoomKey = value;
            }
        }
        public string SelectedDestinationRoom
        {
            get { return _selectDestinationRoomKey; }
            set
            {
                _selectDestinationRoomKey = value;
            }
        }
        #endregion

        #region Public Floor Selection Properties

        public SortedDictionary<int, string> StartBuildingFloorOptions
        {
            get { return _startBuildingFloorOptions; }
            set
            {
                _startBuildingFloorOptions = value;
            }
        }
        public SortedDictionary<int, string> DestinationBuildingFloorOptions
        {
            get { return _destinationBuildingFloorOptions; }
            set
            {
                _destinationBuildingFloorOptions = value;
            }
        }
        public int SelectedStartBuildingFloor
        {
            get { return _selectedStartFloorKey; }
            set
            {
                _selectedStartFloorKey = value;
                Dispatcher.CurrentDispatcher.InvokeAsync(() => UpdateRoomsDefinitionQuery());
            }
        }
        public int SelectedDestinationBuildingFloor
        {
            get { return _selectedDestinationFloorKey; }
            set
            {
                _selectedDestinationFloorKey = value;
                Dispatcher.CurrentDispatcher.InvokeAsync(() => UpdateRoomsDefinitionQuery());
            }
        }

        #endregion

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public SceneViewModel()
        {
            // Initialize the Scene
            Scene = new Scene();

            _graphicsOverlay = new GraphicsOverlay();
            _graphicsOverlay.SceneProperties.SurfacePlacement = SurfacePlacement.Absolute;

            // Load required data needed
            LoadScene();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Sets the definition queries of the solid and wire buildings according to the 
        /// selected start/destination buildings
        /// </summary>
        private void UpdateBuildingsDefinitionQueries()
        {
            // Escape single quotes
            var selectedStartBuilding = SelectedStartBuilding.EscapeSingleQuotes();
            var selectedDestinationBuilding = SelectedDestinationBuilding.EscapeSingleQuotes();

            // Create list of selected buildings
            List<string> selectedBuilings = new List<string>();
            if (!string.IsNullOrEmpty(selectedStartBuilding))
                selectedBuilings.Add(selectedStartBuilding.WrapInSingleQuotes());
            if (!string.IsNullOrEmpty(selectedDestinationBuilding))
                selectedBuilings.Add(selectedDestinationBuilding.WrapInSingleQuotes());

            // Set the solid fill buildings definition query to exclude selected buildings
            var excludedBuildings = selectedBuilings.Count() == 0
                ? string.Empty
                : string.Format("BNAME NOT IN ({0})", string.Join(",", selectedBuilings));

            _buildingOutlinesSolidLayer.DefinitionExpression = excludedBuildings;

            // Set the wire frame buildings definitiion query to include selected buildings
            var includedBuildings = selectedBuilings.Count() == 0
                ? _showNoFeaturesQuery
                : string.Format("BNAME IN ({0})", string.Join(",", selectedBuilings));

            _buildingOutlinesWireLayer.DefinitionExpression = includedBuildings;

            UpdateRoomsDefinitionQuery();
        }

        /// <summary>
        /// Sets the definition query for the rooms layer based on the combinations of 
        /// selected start/destination building, and the floors selected for each building as well
        /// </summary>
        private void UpdateRoomsDefinitionQuery()
        {
            // Escape single quotes
            var selectedStartBuilding = SelectedStartBuilding.EscapeSingleQuotes();
            var selectedDestinationBuilding = SelectedDestinationBuilding.EscapeSingleQuotes();

            // Set the floors definition query to only inlcude buildings and floor from the relevant drop downs
            string startFloorQuery = "";
            if (!string.IsNullOrEmpty(selectedStartBuilding))
            {
                startFloorQuery = "(BNAME = " + selectedStartBuilding.WrapInSingleQuotes();
                if (SelectedStartBuildingFloor != -1)
                    startFloorQuery += " AND FLOOR = " + SelectedStartBuildingFloor;
                startFloorQuery += ")";
            }

            string destinationFloorQuery = "";
            if (!string.IsNullOrEmpty(selectedDestinationBuilding))
            {
                destinationFloorQuery = "(BNAME = " + selectedDestinationBuilding.WrapInSingleQuotes();
                if (SelectedDestinationBuildingFloor != -1)
                    destinationFloorQuery += " AND FLOOR = " + SelectedDestinationBuildingFloor;
                destinationFloorQuery += ")";
            }

            var floorQuery = string.Format("{0} {1} {2}",
                startFloorQuery,
                (!string.IsNullOrEmpty(startFloorQuery) && !string.IsNullOrEmpty(destinationFloorQuery)) ? "OR" : "",
                destinationFloorQuery);

            _roomsLayer.DefinitionExpression = string.IsNullOrWhiteSpace(floorQuery) ? _showNoFeaturesQuery : floorQuery;
        }

        /// <summary>
        /// Clears the current settings and returns to original viewpoint
        /// </summary>
        internal void Reset()
        {

        }

        #region Feature Layer Methods

        /// <summary>
        /// Event listener for when the Building Outlines are done loading
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Scene_Loaded(object sender, EventArgs e)
        {
            // Set the building options 
            var queryParams = new QueryParameters();
            var buildingOptions = await _buildingOutlinesSolidLayer.FeatureTable.QueryFeaturesAsync(queryParams);

            SortedDictionary<string, string> buildings = buildingOptions
                .ToDictionary(building => building.Attributes["BNAME"].ToString(), building => building.Attributes["BNAME"].ToString())
                .ToSortedDictionary();

            StartBuildingOptions = buildings;
            DestinationBuildingOptions = buildings;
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
                await LoadWireBuidlingOutlines();
                await LoadSolidBuildingOutlines();
                await LoadRooms();
                await LoadEndpoints();

                // Clear the layers from the scene
                Scene.OperationalLayers.Clear();

                // Add event listener for when the scene is loaded
                Scene.Loaded += Scene_Loaded;

                _baseSurface = new Surface();
                _baseSurface.ElevationSources.Add(new ArcGISTiledElevationSource(new Uri(DataUrls.ElevationSource)));

                // Add elevationSource to BaseSurface's ElevationSources
                Scene.BaseSurface = _baseSurface;

                // Load the layers into the scene
                Scene.OperationalLayers.Add(_buildingOutlinesSolidLayer);
                Scene.OperationalLayers.Add(_buildingOutlinesWireLayer);
                Scene.OperationalLayers.Add(_roomsLayer);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// Loads the building outlines feature layer and sets up the solid fill symbology
        /// </summary>
        private async Task LoadSolidBuildingOutlines()
        {
            // Load the buildings layer from the shapefile
            _buildingOutlinesSolidLayer = await LoadFeatureLayer(Shapefiles.BuildingOutlinesShapefile);

            // Set the rendering mode to dynamic to allow for extrusions
            _buildingOutlinesSolidLayer.RenderingMode = FeatureRenderingMode.Dynamic;

            // Create a new simple line symbol for the building outlines
            SimpleLineSymbol buildingOutlineLineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, Color.Tan, 1);

            // Create a new simple fill symbol for the solid building outlines
            SimpleFillSymbol buildingOutlineFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, Color.Moccasin, buildingOutlineLineSymbol);

            // Create a new simple renderer for the solid building outlines layers
            SimpleRenderer solidRenderer = new SimpleRenderer(buildingOutlineFillSymbol);

            // Set extrusion properties for the solid building outlines layer
            solidRenderer.SceneProperties.ExtrusionMode = ExtrusionMode.BaseHeight;
            solidRenderer.SceneProperties.ExtrusionExpression = "[BHEIGHT]";

            // Apply the renderer to the layer
            _buildingOutlinesSolidLayer.Renderer = solidRenderer;

            // Load the layer, if not done already
            await _buildingOutlinesSolidLayer.LoadAsync();
        }

        /// <summary>
        /// Loads the building outlines feature layer and sets up the no fill symbology
        /// </summary>
        private async Task LoadWireBuidlingOutlines()
        {
            // Load the buildings layer from the shapefile
            _buildingOutlinesWireLayer = await LoadFeatureLayer(Shapefiles.BuildingOutlinesShapefile);

            // Set the rendering mode to dynamic to allow for extrusions
            _buildingOutlinesWireLayer.RenderingMode = FeatureRenderingMode.Dynamic;

            // Create a new simple line symbol for the building outlines
            SimpleLineSymbol buildingOutlineLineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, Color.DarkGray, 1);

            // Create a new simple no fill symbol for the wire building outlines
            SimpleFillSymbol buildingOutlineNoFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Null, Color.Empty, buildingOutlineLineSymbol);

            // Create a new simple renderer for the solid building outlines layers
            SimpleRenderer wireRenderer = new SimpleRenderer(buildingOutlineNoFillSymbol);

            // Set extrusion properties for the solid building outlines layer
            wireRenderer.SceneProperties.ExtrusionMode = ExtrusionMode.BaseHeight;
            wireRenderer.SceneProperties.ExtrusionExpression = "[BHEIGHT]";

            // Apply the renderer to the layer
            _buildingOutlinesWireLayer.Renderer = wireRenderer;

            // Hide all wire buildings at first
            _buildingOutlinesWireLayer.DefinitionExpression = _showNoFeaturesQuery;

            // Load the layer, if not done already
            await _buildingOutlinesWireLayer.LoadAsync();
        }

        /// <summary>
        /// Loads the rooms feature layer from the shapefil and set the symbology
        /// </summary>
        /// <returns></returns>
        private async Task LoadRooms()
        {
            _roomsLayer = await LoadFeatureLayer(Shapefiles.RoomsShapefile);

            // Create a line symbol for the rooms
            SimpleLineSymbol roomLine = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, Color.DarkGray, 1);

            // Create unique values renderer
            UniqueValueRenderer renderer = new UniqueValueRenderer();

            // Add the room field to the renderer
            renderer.FieldNames.Add("ROOMTYPE");

            // Define unique value labels
            var officeFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, Color.Blue, roomLine);
            var labFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, Color.GreenYellow, roomLine);
            var outlineFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Null, Color.Empty, roomLine);
            var bathroomFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, Color.IndianRed, roomLine);
            var classroomFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, Color.Orange, roomLine);
            var meetingRoomFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, Color.PeachPuff, roomLine);

            // Add values to the renderer
            // (label, description, symbol, attribute)
            renderer.UniqueValues.Add(new UniqueValue("Office", "Office", officeFillSymbol, "Office"));
            renderer.UniqueValues.Add(new UniqueValue("Building Outline", "Outline", outlineFillSymbol, "Outline"));
            renderer.UniqueValues.Add(new UniqueValue("Bathroom", "Bathroom", bathroomFillSymbol, "Bathroom"));
            renderer.UniqueValues.Add(new UniqueValue("Classroom", "Classroom", classroomFillSymbol, "Classroom"));
            renderer.UniqueValues.Add(new UniqueValue("Meeting Room", "Meeting", meetingRoomFillSymbol, "Meeting"));
            renderer.UniqueValues.Add(new UniqueValue("Lab", "Lab", labFillSymbol, "Lab"));

            // Set default symbol style
            var defaultFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Null, Color.Empty, new SimpleLineSymbol());
            renderer.DefaultSymbol = defaultFillSymbol;
            renderer.DefaultLabel = "None";

            _roomsLayer.Renderer = renderer;

            _roomsLayer.SceneProperties.SurfacePlacement = SurfacePlacement.Absolute;

            // Set the initial definition query to show none of the rooms
            _roomsLayer.DefinitionExpression = _showNoFeaturesQuery;
        }

        /// <summary>
        /// Load the endpoints feature layer. We won't be displaying it, so 
        /// </summary>
        /// <returns></returns>
        private async Task LoadEndpoints()
        {
            var enpointsLayer = await LoadFeatureLayer(Shapefiles.EndpointsShapefile);

            _endpointsTable = enpointsLayer.FeatureTable;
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

        #endregion

        private static async Task<List<Feature>> QueryRooms(int roomId)
        {
            return default;
        }

        /// <summary>
        /// Return a query of the buildings layer based on the building name
        /// </summary>
        /// <param name="buildingName">Name of the building</param>
        /// <returns></returns>
        private async Task<List<Feature>> QueryBuildingOutlines(string buildingName)
        {
            // Set the query parameter to select the building with the same name
            var query = QueryHelpers.BuildBuildingNameQueryParameters(buildingName);

            // Query the buildings for the matching name
            var queryResult = await _buildingOutlinesSolidLayer.FeatureTable.QueryFeaturesAsync(query);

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

        private async Task SetViewpointElements()
        {
            // Initialize envelope features
            IEnumerable<Feature> features = new List<Feature>();

            // Get starting features
            IEnumerable<Feature> startingFeatures = await QueryBuildingOutlines(SelectedStartBuilding.EscapeSingleQuotes());

            // Get destination features
            IEnumerable<Feature> destinationFeatures = await QueryBuildingOutlines(SelectedDestinationBuilding.EscapeSingleQuotes());

            // Add starting and destination features to list
            features = features.Concat(startingFeatures);
            features = features.Concat(destinationFeatures);

            // If there are no features, something went wrong, so we return
            if (features.Count() == 0)
                return;

            // Calculate envelope of features
            Envelope envelope = await GetSelectionEnvelope(features);

            // Set the envelope property, which will trigger the SceneView to animate
            Envelope = envelope;

            // Update the definition queries to show the appropriate features
            UpdateBuildingsDefinitionQueries();

            // Set the list options for the building rooms and floor
            if (startingFeatures.Count() > 0)
            {
                await SetBuildingFloorOptions(startingFeatures, BuildingType.Start);
                await SetRoomOptions(BuildingType.Start);
            }
            if (destinationFeatures.Count() > 0)
            {
                await SetBuildingFloorOptions(destinationFeatures, BuildingType.Destination);
                await SetRoomOptions(BuildingType.Destination);
            }
        }

        /// <summary>
        /// Sets the values that can be used in the <see cref="SelectedStartBuildingFloor"/> or <see cref="SelectedDestinationBuildingFloor"/>
        /// </summary>
        /// <param name="startingFeatures">List of building features to build the list off of</param>
        /// <param name="buildingType">The building type, which determines which list to populate</param>
        /// <returns></returns>
        private async Task SetBuildingFloorOptions(IEnumerable<Feature> buildingFeatures, BuildingType buildingType)
        {
            // Get the selected building feature
            var selectedBuilding = buildingFeatures.First();

            // Get the name of the selected building
            var buildingName = selectedBuilding.Attributes["BNAME"].ToString();

            // Get the query for the building name
            var query = QueryHelpers.BuildBuildingNameQueryParameters(buildingName.EscapeSingleQuotes());

            // Get the rooms for the selected building
            var roomsForBuilding = await _roomsLayer.FeatureTable.QueryFeaturesAsync(query);

            // Create a list of the distinct  floors based on the rooms features
            // and convert it to a dictionary
            SortedDictionary<int, string> floors = roomsForBuilding
                .Select(room => room.Attributes["FLOOR"])
                .Distinct()
                .ToDictionary(floor => Convert.ToInt32(floor), floor => floor.ToString())
                .ToSortedDictionary();

            // If dictionary only contains one item, change value to "All"
            // Else, just add the "All" value to the dictionary
            if (floors.Count() == 1)
                floors = new SortedDictionary<int, string> { { -1, "All" } };
            else
                floors.Add(-1, "All");

            // Set the appropriate value
            if (buildingType == BuildingType.Start)
                StartBuildingFloorOptions = floors;
            else
                DestinationBuildingFloorOptions = floors;
        }

        /// <summary>
        /// Set the possible room options from the rooms layer for the appropriate building
        /// </summary>
        /// <param name="buildingType"></param>
        /// <returns></returns>
        private async Task SetRoomOptions(BuildingType buildingType)
        {
            // Build the query
            var query = QueryHelpers.BuildBuildingNameQueryParameters(buildingType == BuildingType.Start
                ? SelectedStartBuilding.EscapeSingleQuotes()
                : SelectedDestinationBuilding.EscapeSingleQuotes()
            );

            // Query the rooms layer
            var endpointResults = await _endpointsTable.QueryFeaturesAsync(query);

            // Select the attributes and project them into the proper format string
            SortedDictionary<string, string> rooms = endpointResults
                .Where(room => !room.Attributes["ROOMTYPE"].ToString().Contains("Outline"))
                .ToDictionary(room => room.Attributes["ROOMGUID"].ToString(), room =>
                {
                    var roomString = "";
                    var attr = room.Attributes;
                    if (!string.IsNullOrEmpty(attr["ROOMALIAS"].ToString()))
                    {
                        roomString = attr["ROOMALIAS"].ToString();
                        if (!string.IsNullOrEmpty(attr["ROOMNUM"].ToString()))
                            roomString += string.Format(" ({0})", attr["ROOMNUM"].ToString());
                    }
                    else if (!string.IsNullOrEmpty(attr["ROOMNUM"].ToString()))
                        roomString = attr["ROOMNUM"].ToString();
                    else
                        roomString = string.Format("Room {0}", attr["FID"].ToString());

                    return roomString;
                }).ToSortedDictionary();

            // Set the property
            if (buildingType == BuildingType.Start)
                StartBuildingRoomOptions = rooms;
            else
                DestinationBuildingRoomOptions = rooms;
        }

        #endregion
    }
}

