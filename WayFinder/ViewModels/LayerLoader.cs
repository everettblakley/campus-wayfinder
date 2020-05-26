using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace WayFinder
{
    /// <summary>
    /// Collection of methods to load the requisite data from the resources directory
    /// </summary>
    public static class LayerLoader
    {
        /// <summary>
        /// Loads the scene from the mobile scene package shipped with the project
        /// </summary>
        /// <returns></returns>
        public static async Task<Scene> LoadScene()
        {
            // Create new scene
            Scene scene = new Scene();

            try
            {
                // Get the path to the mobile scene package
                var mobileScenePackagePath = MobilePackages.ScenePackage();

                // Load it
                MobileScenePackage package = await MobileScenePackage.OpenAsync(mobileScenePackagePath);

                await package.LoadAsync();
                
                Scene mapPackageScene = package.Scenes.First();

                scene = mapPackageScene;

                // Change the viewpoint so it doesn't zoom the scene in once it's loaded
                // I don't actually think this works
                scene.InitialViewpoint = null;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return scene;
        }

        /// <summary>
        /// Loads the building outlines feature layer and sets up the solid fill symbology
        /// </summary>
        public static FeatureLayer LoadSolidBuildings(Scene scene)
        {
            FeatureLayer buildingsSolidLayer = new FeatureLayer();

            // Load the buildings layer from the shapefile
            buildingsSolidLayer = (FeatureLayer)scene.OperationalLayers.FirstOrDefault(layer => layer.Name == "SolidBuildings");

            if (buildingsSolidLayer == null)
                throw new Exception("Could not find solid buildings layer");

            // Get the renderer for the buildings layer
            var solidRenderer = (SimpleRenderer) buildingsSolidLayer.Renderer;

            // Set extrusion properties for the solid building outlines layer
            solidRenderer.SceneProperties.ExtrusionMode = ExtrusionMode.BaseHeight;
            solidRenderer.SceneProperties.ExtrusionExpression = "[BHEIGHT]";

            buildingsSolidLayer.Renderer = solidRenderer;

            return buildingsSolidLayer;
        }

        /// <summary>
        /// Loads the building outlines feature layer and sets up the no fill symbology
        /// </summary>
        public static FeatureLayer LoadWireframeBuildings(Scene scene)
        {
            FeatureLayer buildingsWireframeLayer = new FeatureLayer();

            buildingsWireframeLayer = (FeatureLayer)scene.OperationalLayers.FirstOrDefault(layer => layer.Name == "WireframeBuildings");

            if (buildingsWireframeLayer == null)
                throw new Exception("Could not find wireframe buildings layer");

            // Set the rendering mode to dynamic to allow for extrusions
            buildingsWireframeLayer.RenderingMode = FeatureRenderingMode.Dynamic;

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
            buildingsWireframeLayer.Renderer = wireRenderer;

            return buildingsWireframeLayer;
        }

        /// <summary>
        /// Loads the rooms feature layer
        /// </summary>
        /// <returns></returns>
        public static FeatureLayer LoadRooms(Scene scene)
        {
            FeatureLayer rooms = new FeatureLayer();

            rooms = (FeatureLayer)scene.OperationalLayers.FirstOrDefault(layer => layer.Name == "Rooms");

            if (rooms == null)
                throw new Exception("Could not find rooms layer");

            return rooms;
        }

        /// <summary>
        /// Load the endpoints feature layer from a shapefile, because for some reason, the mobile scene package layer doesn't work
        /// </summary>
        /// <returns></returns>
        public static async Task<FeatureLayer> LoadEndpoints()
        {
            FeatureLayer endpoints = await LoadFeatureLayer(Shapefiles.EndpointsShapefile);

            if (endpoints == null)
                throw new Exception("Could not find wireframe buildings layer");

            return endpoints;
        }

        /// <summary>
        /// Load a feature layer from a shapefile path
        /// </summary>
        /// <param name="filename">Name of the shapefile (including the .shp extension)</param>
        /// <param name="layer">Feature layer to load this shapefile into</param>
        /// <returns></returns>
        private static async Task<FeatureLayer> LoadFeatureLayer(string filename)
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
    }
}
