using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace WayFinder
{
    /// <summary>
    /// A converter that takes in a <see cref="ApplicationMenuType"/> and returns a <see cref="BaseMenuViewModel"/>
    /// </summary>
    public class MenuTypeValueConverter : BaseValueConverter<MenuTypeValueConverter>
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
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
