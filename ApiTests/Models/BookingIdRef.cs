using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    /// <summary>
    /// Елемент списку GET /booking: API повертає лише ідентифікатори,
    /// без самих бронювань.
    /// </summary>
    public class BookingIdRef
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }
    }
}
