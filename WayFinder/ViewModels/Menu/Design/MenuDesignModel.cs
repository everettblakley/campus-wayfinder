using System.Collections.Generic;

namespace WayFinder
{
    /// <summary>
    /// Design-time data for a <see cref="MenuViewModel"/>
    /// </summary>
    public class MenuDesignModel : MenuViewModel
    {
        #region Singleton

        /// <summary>
        /// A static instance of the type
        /// </summary>
        public static MenuDesignModel Instance => new MenuDesignModel();

        #endregion

        #region Constructor

        public MenuDesignModel()
        {
            Items = new List<MenuItemViewModel>
            {
                new MenuItemViewModel { Type = MenuItemType.Header, Text = "Header 1" },
                new MenuItemViewModel { Type = MenuItemType.MenuItem, Text = "Menu item 1", Icon = "\uf436" },
                new MenuItemViewModel { Type = MenuItemType.MenuItem, Text = "Menu item 2", Icon = "\uf6cf" },
                new MenuItemViewModel { Type = MenuItemType.SubMenuHeader, Text = "Sub-Menu 1 Header", Icon = "\uf564" },
                new MenuItemViewModel { Type = MenuItemType.SubMenuItem, Text = "Sub-Menu 1 Item 1", Icon = "\uf6d5" },
                new MenuItemViewModel { Type = MenuItemType.SubMenuItem, Text = "Sub-Menu 1 Item 2", Icon = "\uf520" },
                new MenuItemViewModel { Type = MenuItemType.MenuItem, Text = "Menu Item 3", Icon = "\uf51d" },
            };
        }

        #endregion
    }
}
