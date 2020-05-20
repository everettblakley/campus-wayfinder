using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Threading.Tasks;
using System.Windows.Input;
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

        #region Commands

        /// <summary>
        /// Command to clear the selected buildings
        /// </summary>
        public ICommand ClearSelections { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public MainWindowViewModel()
        {
            SceneViewModel = new SceneViewModel();

            ClearSelections = new RelayCommand(() => SceneViewModel.Clear());
        }

        #endregion

        #region Private Members

        #endregion

    }
}
