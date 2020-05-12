using System.Collections.Generic;

namespace WayFinder
{
    /// <summary>
    /// View model for individual menu items
    /// </summary>
    public class MenuViewModel : BaseViewModel
    {
        /// <summary>
        /// List of <see cref="MenuItemViewModel"/>
        /// </summary>
        public List<MenuItemViewModel> Items { get; set; }
    }
}
