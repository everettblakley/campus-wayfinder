using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace WayFinder
{
    /// <summary>
    /// Helpers to animate the menu
    /// </summary>
    public static class MenuAnimations
    {
        /// <summary>
        /// Animates the menu closing, leaving only the tab on visible on the screen
        /// </summary>
        /// <param name="element"></param>
        /// <param name="seconds"></param>
        /// <param name="width"></param>
        /// <returns></returns>
        public static async Task CloseMenuToLeft(this MenuWrapperControl menu, float seconds = 0.3f, int width = 0)
        {
            var sb = new Storyboard();

            var offset = menu.ActualWidth; // - menu.CollapseButton.ActualWidth;

            sb.AddSlideToLeft(seconds, offset);

            sb.Begin(menu);

            await Task.Delay((int)(seconds * 1000));
        }

        public static async Task OpenMenuFromLeft(this MenuWrapperControl menu, float seconds = 0.3f, int width = 0)
        {
            var sb = new Storyboard();

            // TODO: implement button animations
            var offset = menu.ActualWidth; // - menu.CollapseButton.ActualWidth;

            sb.AddSlideFromLeft(seconds, offset);

            sb.Begin(menu);

            await Task.Delay((int)(seconds * 1000));
        }

    }
}
