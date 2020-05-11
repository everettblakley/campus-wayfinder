

using Esri.ArcGISRuntime.Mapping;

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
        private Scene _scene = new Scene();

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

        #endregion

    }
}
