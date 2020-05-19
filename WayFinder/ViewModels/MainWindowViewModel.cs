using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Threading.Tasks;
using System.Windows.Media;

namespace WayFinder
{
    /// <summary>
    /// View model for the main window
    /// </summary>
    public class MainWindowViewModel : BaseViewModel
    {
        #region Public Properties

        public SceneViewModel SceneViewModel { get; set; }

        /// <summary>
        /// The current menu
        /// </summary>
        public ApplicationMenuType CurrentMenu { get; set; } = ApplicationMenuType.MainMenu;

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public MainWindowViewModel()
        {
            SceneViewModel = new SceneViewModel();
        }

        #endregion

        #region Private Members

        #endregion

    }
}
