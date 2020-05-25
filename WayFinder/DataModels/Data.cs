using System;
using System.IO;
using System.Xml;

namespace WayFinder
{
    /// <summary>
    /// A collection of urls for feature layers
    /// </summary>
    public static class DataUrls
    {
        /// <summary>
        /// Url for the Building Outlines feature layer
        /// <see href="https://u-of-l.maps.arcgis.com/home/item.html?id=b2ed74dd0b2748dc8bc3fcbef237790e"/>
        /// </summary>
        public static readonly string BuildingOutlinesUrl = "https://services.arcgis.com/jIL9msH9OI208GCb/arcgis/rest/services/USA_Daytime_Population_2016/FeatureServer/0";

        /// <summary>
        /// Url for the Building Structure feature layer
        /// <see href="https://u-of-l.maps.arcgis.com/home/item.html?id=d6dc7d8031fa49e98d06b7aa3ddb5466"/>
        /// </summary>
        public static readonly string BuildingStructureUrl = "https://services1.arcgis.com/JIxJEU91T3GTguUM/arcgis/rest/services/BuildingStructure/FeatureServer/0?token=mLifwdJ8ocaCqd5u_K3_M2meHq5K5jDjjiVICrV06v1f3XM9eNPG5OgcJknnLdt-1IEmbiZaCvLZb2Tovr4tR5jiWp0zz6u0ghHznZu-YUPkEs4ScW0lS8WCsyitXAZmhKoZvppglFRgcimrU0hcraw440ODcmZ6zDuiW5yHoqngGh-a8S-SU1rvVtqTBcgN0lVIfwFF0Vp8a5UOrldTUTZAZucHnLFMbrhcuUBkTqQucH_rRs-3k8l_bOHP5iJ4fAXL4GVeu0E7HkXUFjLwlQ..";

        /// <summary>
        /// Url for the basemap
        /// </summary>
        public static readonly string BasemapUrl = "https://u-of-l.maps.arcgis.com/home/item.html?id=05dc0075e8f14b2faef45c4d29ee6de8";

        /// <summary>
        /// Url for the elevation tile service
        /// </summary>
        public static readonly string ElevationSource = "https://elevation3d.arcgis.com/arcgis/rest/services/WorldElevation3D/Terrain3D/ImageServer";
    }

    public static class MobilePackages
    {
        public static string ScenePackage()
        {
            string scenePackageName = @"Resources\MobileScenePackage.mspk";

            string projectDirectory = FileHelpers.GetProjectDirectory();

            string scenePackage =  Path.Combine(projectDirectory, scenePackageName);

            // If the file doesn't exist, return an empty string
            return File.Exists(scenePackage) ? scenePackage : string.Empty;
        }
    }

    /// <summary>
    ///  Collection of shapefile path locations
    /// </summary>
    public static class Shapefiles
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="shapefileFileName">The file name (including the extension) of the shapefile</param>
        /// <returns>The full path to a shapefile if it exists, else returns an empty string</returns>
        public static string GetShapefilePath(string shapefileFileName)
        {
            string projectDirectory = FileHelpers.GetProjectDirectory();

            // The Resources/Shapefiles directory, containing all the shapfiles
            var shapefilesDirectory = @"Resources\Shapefiles";

            // Append the Resources/Shapefiles directory to project directory
            string fullPath = Path.Combine(projectDirectory, shapefilesDirectory, shapefileFileName);

            // If the file doesn't exist, return an empty string
            return File.Exists(fullPath) ? fullPath : string.Empty;
        }

        /// <summary>
        /// The shapefile for the BuildingOutlines layer
        /// </summary>
        public static readonly string BuildingOutlinesShapefile = "Outlines.shp";

        /// <summary>
        /// The shapefile for the Rooms Layer
        /// </summary>
        public static readonly string RoomsShapefile = "Rooms.shp";

        /// <summary>
        /// The shapefile for the camera positions for each of the buildings in the <see cref="BuildingOutlinesShapefile"/>
        /// </summary>
        public static readonly string CameraPositionsShapefile = "BuildingCameraPositions.shp";

        /// <summary>
        /// Shapefile for the available endpoints for the routing service
        /// </summary>
        public static readonly string EndpointsShapefile = "Endpoints.shp";
    }

    public static class FileHelpers
    {
        /// <summary>
        /// Returns the path to the root of the project
        /// </summary>
        /// <returns></returns>
        public static string GetProjectDirectory()
        {
            // Get the current working directory 
            string workingDirectory = Environment.CurrentDirectory;

            // Get the current project directory
            string projectDirectory = Directory.GetParent(workingDirectory).Parent.FullName;

            return projectDirectory;
        }
    }
}
