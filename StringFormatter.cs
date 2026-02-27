using System.Linq;

namespace PointsBet_Backend_Online_Code_Test
{
    public class StringFormatter
    {
        public static string ToCommaSeparatedList(string[] items, string quote)
        {
            if (items == null || items.Length == 0)
                return string.Empty;

            return string.Join(", ", items.Select(item => $"{quote}{item}{quote}"));
        }
    }
}
