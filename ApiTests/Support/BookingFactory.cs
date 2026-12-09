using System.Globalization;
using ApiTests.Models;
using Reqnroll;

namespace ApiTests.Support
{
    public static class BookingFactory
    {
        public static Booking FromTable(DataTable table)
        {
            var row = table.Rows[0];

            return new Booking
            {
                FirstName = row["firstname"],
                LastName = row["lastname"],
                TotalPrice = ParsePrice(row["totalprice"]),
                DepositPaid = bool.Parse(row["depositpaid"]),
                BookingDates = new BookingDates
                {
                    CheckIn = row["checkin"],
                    CheckOut = row["checkout"]
                },
                AdditionalNeeds = row["additionalneeds"]
            };
        }

        
        private static int? ParsePrice(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            return int.Parse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}
