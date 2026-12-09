using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    public class BookingIdRef
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }
    }
}
