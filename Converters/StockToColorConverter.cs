using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace PetPlace.Converters
{
    public class StockToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int quantity = (int)value;
            if (quantity <= 0) return new SolidColorBrush(Colors.Gray);
            if (quantity < 10) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9800"));
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null;
    }
}
