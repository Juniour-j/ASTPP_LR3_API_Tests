using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    /// <summary>
    /// Бронювання — основна сутність API restful-booker.
    ///
    /// Імена властивостей у C# пишуться з великої літери за прийнятими
    /// домовленостями мови, а API очікує їх маленькими й злитно
    /// (firstname, totalprice, bookingdates). Атрибут JsonPropertyName
    /// задає відповідність явно, тож перейменування властивості в C#
    /// не зламає запит.
    /// </summary>
    public class Booking
    {
        [JsonPropertyName("firstname")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastname")]
        public string LastName { get; set; }

        [JsonPropertyName("totalprice")]
        public int? TotalPrice { get; set; }

        [JsonPropertyName("depositpaid")]
        public bool DepositPaid { get; set; }

        [JsonPropertyName("bookingdates")]
        public BookingDates BookingDates { get; set; }

        /// <summary>
        /// Поле необов'язкове: API приймає бронювання і без нього.
        /// Тому тип допускає null, і серіалізатор його просто пропустить.
        /// </summary>
        [JsonPropertyName("additionalneeds")]
        public string AdditionalNeeds { get; set; }
    }
}
