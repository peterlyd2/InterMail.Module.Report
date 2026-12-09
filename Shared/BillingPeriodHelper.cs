using System;

namespace InterMail.Module.WismoReport.Shared
{
    /// <summary>
    /// Billing period is the calendar month containing the production date.
    /// </summary>
    public static class BillingPeriodHelper
    {
        /// <summary>
        /// Returns the billing period label (e.g. "2025-03") that a given
        /// <paramref name="productionDate"/> belongs to.
        /// </summary>
        public static string GetBillingPeriod(DateTime productionDate)
        {
            return $"{productionDate.Year:D4}-{productionDate.Month:D2}";
        }

        /// <summary>
        /// Returns the inclusive start and exclusive end of the calendar-month
        /// billing window for a given period (year, month).
        /// </summary>
        public static (DateTime Start, DateTime End) GetBillingWindow(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            return (start, end);
        }

        /// <summary>
        /// Returns a user-friendly label like "Marts 2025" for the given period string.
        /// </summary>
        public static string FormatPeriodLabel(string billingPeriod)
        {
            if (string.IsNullOrWhiteSpace(billingPeriod) || billingPeriod.Length < 7)
                return billingPeriod ?? string.Empty;

            var parts = billingPeriod.Split('-');
            if (parts.Length < 2 || !int.TryParse(parts[0], out int y) || !int.TryParse(parts[1], out int m))
                return billingPeriod;

            string[] months =
            [
                "", "Januar", "Februar", "Marts", "April", "Maj", "Juni",
                "Juli", "August", "September", "Oktober", "November", "December"
            ];

            return m is >= 1 and <= 12 ? $"{months[m]} {y}" : billingPeriod;
        }
    }
}
