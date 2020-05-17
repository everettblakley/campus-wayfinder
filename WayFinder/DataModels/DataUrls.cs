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
        public static readonly string BasemapUrl = "https://u-of-l.maps.arcgis.com/home/item.html?id=f23fd5e5ac59440ab8232459ffb71135";

        /// <summary>
        /// Url for the elevation tile service
        /// </summary>
        public static readonly string ElevationSource = "https://elevation3d.arcgis.com/arcgis/rest/services/WorldElevation3D/Terrain3D/ImageServer";

        /// <summary>
        /// The shapefile for the BuildingOutlines layer
        /// </summary>
        public static readonly string BuildingOutlinesShapefile = "C:\\Users\\evere\\Courses\\Spring_2020\\GEOG4990\\WayFinderApp\\Shapefiles\\BuildingOutlines.shp";


    }
}
