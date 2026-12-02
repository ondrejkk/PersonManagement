using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Model.Helpers
{
    public static class DisplayExtensions
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            var member = enumValue.GetType().GetMember(enumValue.ToString()).First();
            var attr = member.GetCustomAttribute<DisplayAttribute>();

            return attr?.GetName() ?? enumValue.ToString();
        }
    }
}
