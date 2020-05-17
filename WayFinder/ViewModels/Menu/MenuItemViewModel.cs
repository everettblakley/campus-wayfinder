using System.Windows;
using System.Windows.Controls;

namespace WayFinder
{
    /// <summary>
    /// View model for a menu item
    /// </summary>
    public class MenuItemViewModel : BaseViewModel
    {
        /// <summary>
        /// The menu item type
        /// </summary>
        public MenuItemType Type { get; set; }

        /// <summary>
        /// The text of the menu item
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Unicode code for the icon
        /// Only used for <see cref="MenuItemType.Item"/> or <see cref="MenuItemType.SubMenuItem"/>
        /// </summary>
        public string Icon { get; set; }
    }
}
