using Esri.ArcGISRuntime;
using System;
using System.Globalization;
using System.Windows;

namespace WayFinder
{
    /// <summary>
    /// Converter that takes in a <see cref="LoadStatus"/> and returns a <see cref="Visibility"/>
    /// based on the given parameter being the same as the menu item type 
    /// </summary>
    public class LoadStatusToVisibilityConverter : BaseValueConverter<LoadStatusToVisibilityConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Cast the value to a string
            var loadStatus = (LoadStatus)value;

            // Parameter will be used to invert the result
            if (parameter != null)
                return loadStatus == LoadStatus.Loaded ? Visibility.Collapsed : Visibility.Visible;
                
            return loadStatus == LoadStatus.Loaded ? Visibility.Visible : Visibility.Collapsed;
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
