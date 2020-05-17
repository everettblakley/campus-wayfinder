using System.Windows;
using System.Windows.Controls;

namespace WayFinder
{ 
    /// <summary>
    /// Design-time data for a <see cref="MenuItemViewModel"/>
    /// </summary>
    public class MenuItemDesignModel : MenuItemViewModel
    {
        #region Singleton

        /// <summary>
        /// A static instance of the type
        /// </summary>
        public static MenuItemDesignModel Instance => new MenuItemDesignModel();

        #endregion

        #region Constructor

        public MenuItemDesignModel()
        {
            Type = MenuItemType.Header;
            Text = "Menu item design";
            Icon = "\uf86d";
        }

        #endregion
    }
}
