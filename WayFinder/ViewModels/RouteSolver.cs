using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.Tasks.NetworkAnalysis;
using Esri.ArcGISRuntime.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;

namespace WayFinder
{
    public static class RouteSolver
    {

        private static RouteTask _routeTask;

        private static List<Stop> _stops;
        
        internal static async Task<GraphicsOverlay> Solve(TransportationNetworkDataset networkDataset, List<Stop> stops)
        {
            // Set the list of stops 
            _stops = stops;

            // Create the route task
            _routeTask = await RouteTask.CreateAsync(networkDataset);

            // Get the default route parameters for the route task
            RouteParameters routeParams = await _routeTask.CreateDefaultParametersAsync();
            routeParams.ReturnStops = true;

            // Set the route stops
            routeParams.SetStops(_stops);

            // Solve the route
            RouteResult result = await _routeTask.SolveRouteAsync(routeParams);

            // Get the first route result
            Route route = result.Routes.First();

            // Get the route geometry
            Polyline routePolyline = route.RouteGeometry;

            // Create the output graphics overlay
            GraphicsOverlay routeGraphics = new GraphicsOverlay();

            // Set the surface properties to show the route above the ground
            routeGraphics.SceneProperties.SurfacePlacement = SurfacePlacement.Absolute;

            SimpleLineSymbol lineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, Color.FromArgb(255, 0, 255, 0), 15);

            Graphic routeGraphic = new Graphic(routePolyline, lineSymbol);

            routeGraphics.Graphics.Add(routeGraphic);

            return routeGraphics;
        }

    }
}
