using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using System;
using System.Windows.Media;

namespace WayFinder
{
    /// <summary>
    /// View model for the main window
    /// </summary>
    public class MainWindowViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        /// Scene view
        /// </summary>
        public SceneViewModel Scene { get; set; }

        /// <summary>
        /// The current menu
        /// </summary>
        public ApplicationMenuType CurrentMenu { get; set; } = ApplicationMenuType.MainMenu;

        /// <summary>
        /// The Building Outlines feature layer
        /// </summary>
        public FeatureLayer BuildingOutlinesLayer;

        /// <summary>
        /// The Building Structure feature layer
        /// </summary>
        public FeatureLayer BuildingStructureLayer;

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public MainWindowViewModel()
        {
            LoadData();

            // Initialize the current scene
            Scene = new SceneViewModel(BuildingOutlinesLayer);
        }

        #endregion

        #region Private Members

        /// <summary>
        /// Load data for the window
        /// </summary>
        private async void LoadData()
        {
            // Load the Building Outlines from a shapefile
            // TODO: Figure out why the hell I can't load it from a feature layer
            ShapefileFeatureTable shapefile = await ShapefileFeatureTable.OpenAsync(DataUrls.BuildingOutlinesShapefile);

            // Construct the BuildingOutlinesLayers
            BuildingOutlinesLayer = new FeatureLayer(shapefile)
            {
                // Set rendering mode to dynamic to allow for extrusion
                RenderingMode = FeatureRenderingMode.Dynamic
            };

            // Create a new simple line symbol for the building outlines
            SimpleLineSymbol buildingOutlineLineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, System.Drawing.Color.Tan , 1);

            // Create a new simple fill symbol for the building outlines
            SimpleFillSymbol buildingOutlineFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, System.Drawing.Color.Moccasin, buildingOutlineLineSymbol);

            // Create a new simple renderer for the building outlines
            SimpleRenderer renderer = new SimpleRenderer(buildingOutlineFillSymbol);

            // Get the scene properties from the simple renderer
            RendererSceneProperties rendererSceneProperties = renderer.SceneProperties;

            // Set extrusion properties for the building outlines layer
            rendererSceneProperties.ExtrusionMode = ExtrusionMode.BaseHeight;
            rendererSceneProperties.ExtrusionExpression = "[Height]";
            BuildingOutlinesLayer.Renderer = renderer;
        }

        #endregion

    }
}
