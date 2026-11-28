using System.Globalization;

namespace FossCoffee.Models
{
    public static class Peso
    {
        private static readonly CultureInfo Philippines = CultureInfo.GetCultureInfo("en-PH");

        public static string Format(decimal amount)
        {
            return "₱" + amount.ToString("N2", Philippines);
        }

        public static string Plain(decimal amount)
        {
            return amount.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }
}
