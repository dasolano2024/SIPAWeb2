using System;
namespace SIPA.Utilities
{
	public static class EnumLabelExtension
	{
        public static string GetLabel(this Enum @enum)
        {
            string str = (string)null;
            if (@enum.GetType().GetField(@enum.ToString()).GetCustomAttributes(typeof(EnumLabel), false) is EnumLabel[] customAttributes)
                str = customAttributes.Length > 0 ? customAttributes[0].Label : (string)null;
            return str;
        }
    }
}

