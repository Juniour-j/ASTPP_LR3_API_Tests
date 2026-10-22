using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    /// <summary>
    /// Відповідь на створення бронювання: ідентифікатор і копія
    /// збереженої сутності. Саме за цією копією перевіряється,
    /// що API зберегло надіслані дані без спотворень.
    /// </summary>
    public class CreateBookingResponse
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }

        [JsonPropertyName("booking")]
        public Booking Booking { get; set; }
    }
}
