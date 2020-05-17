using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.Tasks.NetworkAnalysis;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SelectionMode = Esri.ArcGISRuntime.Mapping.SelectionMode;

namespace WayFinder
{
    /// <summary>
    /// View Model to handle displaying the <see cref="Scene"/>
    /// </summary>
    public class SceneViewModel : BaseViewModel
    {
        #region Private Members

        /// <summary>
        /// The scene which will be displayed
        /// </summary>
        private Scene _scene;

        /// <summary>
        /// Currently selected building
        /// </summary>
        private string _selectedBuilding { get; set; } = "";

        /// <summary>
        /// List of all buildings in the BuildingOutlines layer
        /// </summary>
        private FeatureQueryResult _buildingOptions { get; set; }

        #endregion

        #region Public Properties

        /// <summary>
        /// Public getter and setter for the scene
        /// </summary>
        public Scene Scene
        {
            get { return _scene; }
            set { _scene = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Public getter/setter for the selected building combo box
        /// </summary>
        public string SelectedBuilding
        {
            get { return _selectedBuilding; }
            set { _selectedBuilding = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Public getter/setter for the values in the Buildings combo box
        /// </summary>
        public FeatureQueryResult BuildingOptions
        {
            get { return _buildingOptions; }
            set { _buildingOptions = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Event handler for when the building selection is changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void OnBuildingSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Pan the scene to the extent of that building
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public SceneViewModel(FeatureLayer buildingOutlines)
        {
            // Set the Building Outlines layer
            BuildingOutlinesLayer = buildingOutlines;

            // Load required data needed
            LoadScene();
        }

        /// <summary>
        /// Event listener for when the Building Outlines are done loading
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Scene_Loaded(object sender, EventArgs e)
        {
            // Set the building options 
            var queryParams = new QueryParameters();
            BuildingOptions = await BuildingOutlinesLayer.FeatureTable.QueryFeaturesAsync(queryParams);
        }


        #endregion

        #region Private Methods

        /// <summary>
        /// The Building Outlines feature layer
        /// </summary>
        private FeatureLayer BuildingOutlinesLayer;

        /// <summary>
        /// The Building Structure feature layer
        /// </summary>
        private FeatureLayer BuildingStructureLayer;

        private void LoadScene()
        {
            try
            {
                // Initialize the scene
                _scene = new Scene();

                // Add event listener for when the scene is loaded
                Scene.Loaded += Scene_Loaded;

                // Load the layers into the scene
                _scene.OperationalLayers.Add(BuildingOutlinesLayer);
                //_scene.OperationalLayers.Add(BuildingStructureLayer);

                // Set the view point
                _scene.InitialViewpoint = new Viewpoint(BuildingOutlinesLayer.FullExtent);

                Scene = _scene;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        #endregion
    }
}
