using System.Reflection;

namespace API.Helper.Util
{
    public static class ReflectionHelper
    {
        public static string GetPropertyValueAsString(object obj, string propertyName)
        {
            if (!string.IsNullOrEmpty(propertyName))
            {
                // Capitalize the first letter
                propertyName = char.ToUpper(propertyName[0]) + propertyName.Substring(1);
            }

            string propValueAsString = "";
            PropertyInfo prop = obj.GetType().GetProperty(propertyName);

            if (prop != null)
            {
                object propValue = prop.GetValue(obj);
                propValueAsString = propValue?.ToString() ?? "NULL"; // Cast to string and handle null
            }
            else
            {
                propValueAsString = "NULL";
            }

            return propValueAsString;
        }
    }
}
