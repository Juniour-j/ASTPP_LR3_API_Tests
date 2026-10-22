using System.Globalization;
using ApiTests.Models;
using Reqnroll;

namespace ApiTests.Support
{
    /// <summary>
    /// Збирає модель бронювання з таблиці Gherkin.
    ///
    /// Винесено в окремий клас, щоб той самий розбір таблиці
    /// використовували і крок «дано бронювання», і крок «заміни
    /// бронювання на», і не дублювали код.
    /// </summary>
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

        /// <summary>
        /// Розбір числа з явною вказівкою InvariantCulture.
        ///
        /// Та сама причина, через яку у reqnroll.json задано
        /// bindingCulture en-US: на українській локалі Windows розбір
        /// за замовчуванням очікував би кому замість точки. Явна культура
        /// робить результат однаковим на будь-якій машині.
        /// </summary>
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
