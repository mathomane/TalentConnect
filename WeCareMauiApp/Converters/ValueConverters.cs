using System.Globalization;

namespace WeCareMauiApp.Converters
{
    public class BoolToOpacityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
   {
        return boolValue ? 0.6 : 1.0;
       }
    return 1.0;
    }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
  throw new NotImplementedException();
        }
    }

    public class InverseBoolConverter : IValueConverter
    {
 public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
     if (value is bool boolValue)
            {
 return !boolValue;
     }
   return true;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
   if (value is bool boolValue)
 {
          return !boolValue;
     }
   return false;
  }
  }

    public class EnumToBoolConverter : IValueConverter
    {
     public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
     return false;

            return value.ToString() == parameter.ToString();
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
            throw new NotImplementedException();
        }
    }

    public class BoolToTextConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
     {
        if (value is bool boolValue && parameter is string paramString)
          {
        var options = paramString.Split('|');
    if (options.Length == 2)
           {
   return boolValue ? options[0] : options[1];
        }
}
   return parameter?.ToString() ?? "";
  }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
   throw new NotImplementedException();
      }
    }

    public class IntToBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
    if (value is int intValue && parameter is string paramString && int.TryParse(paramString, out int targetValue))
            {
       return intValue >= targetValue;
            }
            return false;
      }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
            throw new NotImplementedException();
        }
    }

    public class StringToBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
 return !string.IsNullOrWhiteSpace(value?.ToString());
      }

 public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
   {
      throw new NotImplementedException();
        }
    }

    public class StatusToColorConverter : IValueConverter
    {
  public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
  {
  if (value?.ToString() is string status)
            {
         return status.ToLower() switch
      {
          "completed" => Color.FromArgb("#4CAF50"), // Green
       "confirmed" => Color.FromArgb("#2196F3"), // Blue
   "pending" => Color.FromArgb("#FF9800"), // Orange
     "cancelled" => Color.FromArgb("#F44336"), // Red
          "in progress" => Color.FromArgb("#9C27B0"), // Purple
        _ => Color.FromArgb("#757575") // Grey
         };
            }
  return Color.FromArgb("#757575");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
        throw new NotImplementedException();
}
    }

    public class TabIndexToColorConverter : IValueConverter
    {
     public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
     if (value is int currentTab && parameter is string targetTabString && int.TryParse(targetTabString, out int targetTab))
            {
      return currentTab == targetTab ? Color.FromArgb("#FFFFFF") : Color.FromArgb("#Transparent");
            }
            return Color.FromArgb("#Transparent");
     }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
   throw new NotImplementedException();
        }
    }

    public class TabIndexToTextColorConverter : IValueConverter
    {
public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
         if (value is int currentTab && parameter is string targetTabString && int.TryParse(targetTabString, out int targetTab))
       {
      return currentTab == targetTab ? Color.FromArgb("#007AFF") : Color.FromArgb("#FFFFFF");
            }
       return Color.FromArgb("#FFFFFF");
 }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
  {
     throw new NotImplementedException();
        }
    }
}