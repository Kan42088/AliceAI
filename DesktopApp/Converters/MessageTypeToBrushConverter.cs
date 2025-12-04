using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AliceAI.Converters
{
    public class MessageTypeToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is AliceAI.MessageType messageType)
            {
                return messageType == AliceAI.MessageType.User 
                    ? new SolidColorBrush(Color.FromRgb(219, 219, 219)) 
                    : new SolidColorBrush(Color.FromRgb(33, 150, 243));
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

