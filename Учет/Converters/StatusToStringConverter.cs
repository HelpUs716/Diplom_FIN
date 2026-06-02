using System;
using System.Globalization;
using System.Windows.Data;
using Учет.Enums;

namespace Учет.Converters
{
    public class StatusToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int intStatus)
            {
                return intStatus switch
                {
                    0 => "Зарегистрирован",
                    1 => "В эксплуатации",
                    2 => "На ремонте",
                    3 => "На обслуживании",
                    4 => "Просрочено",
                    5 => "Списано",
                    _ => "Неизвестно"
                };
            }

            if (value is AssetStatus status)
            {
                return status switch
                {
                    AssetStatus.Registered => "Зарегистрирован",
                    AssetStatus.InService => "В эксплуатации",
                    AssetStatus.UnderMaintenance => "На обслуживании",
                    AssetStatus.UnderRepair => "На ремонте",
                    AssetStatus.Expired => "Просрочено",
                    AssetStatus.WrittenOff => "Списано",
                    _ => status.ToString()
                };
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}