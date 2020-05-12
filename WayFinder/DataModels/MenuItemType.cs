namespace WayFinder
{
    /// <summary>
    /// Types of menu items
    /// </summary>
    public enum MenuItemType
    {
        /// <summary>
        /// Top-level menu header
        /// </summary>
        Header = 0,

        /// <summary>
        /// Menu item with no children, such as a menu button
        /// </summary>
        MenuItem = 1,

        /// <summary>
        /// Header for a sub-menu
        /// </summary>
        SubMenuHeader = 3,

        /// <summary>
        /// Sub-menu item
        /// </summary>
        SubMenuItem = 4,
    }
}
