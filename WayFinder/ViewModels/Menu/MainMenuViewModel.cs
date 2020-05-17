using System.Collections.Generic;

namespace WayFinder
{
    public class MainMenuViewModel : BaseMenuViewModel
    {
        public MainMenuViewModel()
        {
            Content = new MenuViewModel
            {
                Items = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel { Type = MenuItemType.Header, Text = "Campus Wayfinder" },
                    new MenuItemViewModel { Type = MenuItemType.SubMenuHeader, Text = "Rooms" },
                    new MenuItemViewModel { Type = MenuItemType.SubMenuHeader, Text = "Directory" }
                }
            };
        }
    }
}
