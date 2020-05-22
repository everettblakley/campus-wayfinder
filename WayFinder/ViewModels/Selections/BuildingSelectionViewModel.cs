namespace WayFinder
{
    /// <summary>
    /// Base building view model for each <see cref="BuildingType"/>
    /// </summary>
    public class BuildingSelectionViewModel : BaseBuildingSelectionViewModel<string, string>
    {
        #region Constructor

        /// <summary>
        /// Default Constructor
        /// </summary>
        public BuildingSelectionViewModel(BuildingType type) : base(type) { }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Override to set view <see cref="SceneViewModel"/> extent after the building is selected
        /// </summary>
        protected override async void CallAfterOptionSelected()
        {
            var featureLayer = SceneViewModel.BuildingOutlinesLayer;

            var query = QueryHelpers.BuildBuildingNameQueryParameters(SelectedValue);

            var selectedBuilding = await featureLayer.FeatureTable.QueryFeaturesAsync(query);

            await SceneViewModel.SetViewpointElements(selectedBuilding, BuildingType);
        }

        /// <summary>
        /// Overrise to build the room and floor options in the <see cref="SceneViewModel"/>
        /// </summary>
        protected override void CallAfterOptionsSet()
        {

        }

        #endregion

    }
}