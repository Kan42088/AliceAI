using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AliceAI.Converters
{
    public class MessageTypeToForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is AliceAI.MessageType messageType)
            {
                return messageType == AliceAI.MessageType.User 
                    ? new SolidColorBrush(Colors.Black) 
                    : new SolidColorBrush(Colors.White);
            }
            return new SolidColorBrush(Colors.Black);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

