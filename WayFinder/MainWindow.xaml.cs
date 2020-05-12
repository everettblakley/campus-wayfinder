using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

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
        }

       /*

        /// <summary>
        /// Create scene, load base map, and set extent 
        /// </summary>
        private void Initialize()
        { 
            // Set the basemap titles as a items source for the combo box
            BasemapChooser.ItemsSource = _basemapOptions.Keys;

            // Show the first basemap in the list
            BasemapChooser.SelectedIndex = 0;
        }

        private void OnBasemapChooserSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Get the title of the selected basemap
            string selectedBasemapTtile = e.AddedItems[0].ToString();

            // Retrieve the basemap from the dictionary
            MainSceneView.Scene.Basemap = _basemapOptions[selectedBasemapTtile];
        }
        */
    }
}
