using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows;

namespace AliceAI.Converters
{
    public class MessageTypeToAlignmentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is AliceAI.MessageType messageType)
            {
                return messageType == AliceAI.MessageType.User 
                    ? HorizontalAlignment.Right 
                    : HorizontalAlignment.Left;
            }
            return HorizontalAlignment.Left;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

