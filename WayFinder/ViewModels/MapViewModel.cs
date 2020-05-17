using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.Tasks.NetworkAnalysis;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WayFinder
{
    /// <summary>
    /// View Model to handle displaying the <see cref="Map"/>
    /// </summary>
    public class MapViewModel : BaseViewModel
    {
        #region Private Members

        /// <summary>
        /// The Map which will be displayed
        /// </summary>
        private Map _map;

        #endregion

        #region Public Properties

        /// <summary>
        /// Public getter and setter for the map
        /// </summary>
        public Map Map
        {
            get { return _map; }
            set { _map = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Status of the map's basemap
        /// </summary>
        public string BasemapStatus
        {
            get
            {
                if (_map != null && _map.Basemap != null)
                {
                    return _map.Basemap.LoadStatus.ToString();
                }
                return string.Empty;
            }
        }
            

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public MapViewModel()
        { 
            // Initialize the scene with layers
            LoadFeatureLayers();

        }

        #endregion

        #region Feature Layer Region


        /// <summary>
        /// The Building Outlines feature layer
        /// </summary>
        private FeatureLayer BuildingOutlinesLayer;

        /// <summary>
        /// The Building Structure feature layer
        /// </summary>
        private FeatureLayer BuildingStructureLayer;

        private async void LoadFeatureLayers()
        {
            // Create the required feature layers
            BuildingOutlinesLayer = new FeatureLayer(new Uri(DataUrls.BuildingOutlinesUrl));
            BuildingStructureLayer = new FeatureLayer(new Uri(DataUrls.BuildingStructureUrl));

            // Load the feature layers
            await BuildingOutlinesLayer.LoadAsync();
            await BuildingStructureLayer.LoadAsync();

            // Create the basemap
            ArcGISVectorTiledLayer basemap = new ArcGISVectorTiledLayer(new Uri(DataUrls.BasemapUrl));

            // Create a new simple line symbol for the feature layer
            SimpleLineSymbol mySimpleLineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, System.Drawing.Color.Black, 1);

            // Create a new simple fill symbol for the feature layer 
            SimpleFillSymbol mysimpleFillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid, System.Drawing.Color.Blue, mySimpleLineSymbol);

            // Create a new simple renderer for the feature layer
            SimpleRenderer mySimpleRenderer = new SimpleRenderer(mysimpleFillSymbol);

            // Get the scene properties from the simple renderer
            RendererSceneProperties myRendererSceneProperties = mySimpleRenderer.SceneProperties;

            // Initialize the scene
            _map = new Map(new Basemap(basemap));

            // Load the layers into the scene
            _map.OperationalLayers.Add(BuildingOutlinesLayer);
            _map.OperationalLayers.Add(BuildingStructureLayer);

            // Set the view point
            _map.InitialViewpoint = new Viewpoint(BuildingOutlinesLayer.FullExtent);

            Map = _map;
        }

        #endregion

    }
}
