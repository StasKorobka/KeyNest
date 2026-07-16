using System.Globalization;

namespace KeyNest.Models.Extentions
{
    public static class ItemExtensions
    {
        public static string FormatAsUSD(this decimal price)
        {
            return price.ToString("C", new CultureInfo("en-US"));
        }
    }
}
