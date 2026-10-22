using System.Collections.Generic;
using System.Linq;
using ApiTests.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ApiTests.Support
{
    /// <summary>
    /// Поле за полем порівнює очікуване бронювання з тим, що повернув сервіс.
    ///
    /// Навіщо окремий клас, а не Assert.AreEqual над об'єктами: порівняння
    /// об'єктів цілком сказало б лише «не збігається», і довелося б гадати,
    /// яке саме поле зіпсоване. Тут кожне поле перевіряється окремо, тому
    /// повідомлення про падіння прямо називає поле, очікуване й отримане
    /// значення.
    /// </summary>
    public static class BookingComparison
    {
        public static void AssertEqual(Booking expected, Booking actual, string context)
        {
            AssertEqual(expected, actual, context, new List<string>());
        }

        /// <param name="ignoredFields">
        /// Поля, які перевіряти не потрібно. Використовується після
        /// часткової зміни PATCH: змінені поля перевіряє окремий крок,
        /// а цей перевіряє, що решта лишилася незмінною.
        /// </param>
        public static void AssertEqual(
            Booking expected, Booking actual, string context, ICollection<string> ignoredFields)
        {
            Assert.IsNotNull(actual,
                context + ": у відповіді немає бронювання. Тіло або порожнє, або не у форматі JSON.");

            if (!Ignored(ignoredFields, "firstname"))
            {
                Assert.AreEqual(expected.FirstName, actual.FirstName, context + ", поле firstname");
            }

            if (!Ignored(ignoredFields, "lastname"))
            {
                Assert.AreEqual(expected.LastName, actual.LastName, context + ", поле lastname");
            }

            if (!Ignored(ignoredFields, "totalprice"))
            {
                Assert.AreEqual(expected.TotalPrice, actual.TotalPrice, context + ", поле totalprice");
            }

            if (!Ignored(ignoredFields, "depositpaid"))
            {
                Assert.AreEqual(expected.DepositPaid, actual.DepositPaid, context + ", поле depositpaid");
            }

            if (!Ignored(ignoredFields, "additionalneeds"))
            {
                Assert.AreEqual(expected.AdditionalNeeds, actual.AdditionalNeeds,
                    context + ", поле additionalneeds");
            }

            if (Ignored(ignoredFields, "checkin") && Ignored(ignoredFields, "checkout"))
            {
                return;
            }

            Assert.IsNotNull(actual.BookingDates, context + ": у бронюванні немає об'єкта bookingdates");

            if (!Ignored(ignoredFields, "checkin"))
            {
                Assert.AreEqual(expected.BookingDates.CheckIn, actual.BookingDates.CheckIn,
                    context + ", поле bookingdates.checkin");
            }

            if (!Ignored(ignoredFields, "checkout"))
            {
                Assert.AreEqual(expected.BookingDates.CheckOut, actual.BookingDates.CheckOut,
                    context + ", поле bookingdates.checkout");
            }
        }

        private static bool Ignored(ICollection<string> ignoredFields, string field)
        {
            return ignoredFields != null
                   && ignoredFields.Any(name => string.Equals(
                       name.Trim(), field, System.StringComparison.OrdinalIgnoreCase));
        }
    }
}
