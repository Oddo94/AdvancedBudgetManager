using Microsoft.UI.Xaml.Data;
using System;

namespace AdvancedBudgetManager.utils.misc {
    public class NullableIntConverter : IValueConverter {
        public object? Convert(object? value, Type targetType, object parameter, string language) {
            return value;
        }

        public object? ConvertBack(object value, Type targetType, object parameter, string language) {
            return value as int?;
        }
    }
}
