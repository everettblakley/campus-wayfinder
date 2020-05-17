using Esri.ArcGISRuntime.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace WayFinder
{
    /// <summary>
    /// A converter that takes in a <see cref="FeatureQueryResult"/> and returns a <see cref="List"/> of type <see cref="string"/>
    /// </summary>
    public class FeatureQueryToListConverter : BaseValueConverter<FeatureQueryToListConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Resulting list 
            var list = new List<string>();

            // The parameter is the field to create the list based off of
            if (parameter == null || value == null)
                return list;

            // Get the query result
            var queryResult = (FeatureQueryResult)value;

            // Convert the query result to a list based on the parameter
            list = queryResult.Select(feature => feature.Attributes[(string)parameter].ToString()).ToList();

            return list;
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
