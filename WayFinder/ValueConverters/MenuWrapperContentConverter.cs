using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace WayFinder
{
    /// <summary>
    /// A converter that takes in a <see cref="BaseViewModel"/> and return the specific UI Control
    /// That should bind to that type of View Model
    /// </summary>
    public class MenuWrapperContentConverter : BaseValueConverter<MenuWrapperContentConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var menu = (ApplicationMenuType)value;

            switch (menu)
            {
                case ApplicationMenuType.MainMenu:
                    return new MainMenuControl();
                default:
                    return null;
            }

            //if (value is MainMenuViewModel basePopUp)
            //    return new MainMenuControl { DataContext = basePopUp.Content };

            //return null;
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
