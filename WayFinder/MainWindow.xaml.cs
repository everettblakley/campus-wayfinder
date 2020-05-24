using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.UI;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WayFinder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        /// <summary>
        /// Find features that intersect with the tapped location and add them to the layer selection
        /// </summary>
        /// <param name="sender">The scene view</param>
        /// <param name="e">Tapped location</param>
        private async void SceneViewTapped(object sender, GeoViewInputEventArgs e)
        {
            // If the screen is clicked/tapped while animating, stop animating
            if (MainSceneView.IsNavigating)
                MainSceneView.CancelSetViewpointOperations();

            // Get the scene layer from the scene (first and only operational layer).
            var sceneLayer = (FeatureLayer)MainSceneView.Scene.OperationalLayers.FirstOrDefault();

            // If no scene layers, return
            if (sceneLayer == null)
                return;

            //// Make sure we've selected the building outlines
            //var isBuildingOutlines = sceneLayer == ((MainWindowViewModel)DataContext).SceneViewModel.BuildingOutlinesLayer;
            //if (!isBuildingOutlines)
            //    return;

            // Clear any existing selection.
            sceneLayer.ClearSelection();

            try
            {
                // Identify the layer at the tap point.
                // Use a 10-pixel tolerance around the point and return a maximum of one feature.
                IdentifyLayerResult result = await MainSceneView.IdentifyLayerAsync(sceneLayer, e.Position, 10, false, 1);

                // Get the GeoElements that were identified (will be 0 or 1 element).
                IReadOnlyList<GeoElement> geoElements = result.GeoElements;

                // If a GeoElement was identified, select it in the scene.
                if (geoElements.Any())
                {
                    GeoElement geoElement = geoElements.FirstOrDefault();
                    if (geoElement != null)
                    {
                        // Get the selected feature
                        var feature = (Feature)geoElement;

                        CalloutDefinition buildingCalloutDefinition = new CalloutDefinition(feature);
                        RuntimeImage calloutButton = new RuntimeImage(new Uri("https://cdn0.iconfinder.com/data/icons/business-finance-vol-14-2/512/69-128.png"));
                        await calloutButton.LoadAsync();
                        buildingCalloutDefinition.DetailText = "More details...";
                        buildingCalloutDefinition.ButtonImage = calloutButton;

                        MainSceneView.ShowCalloutForGeoElement(feature, e.Position, buildingCalloutDefinition);
                    }
                }
                else
                {
                    MainSceneView.DismissCallout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error");
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
