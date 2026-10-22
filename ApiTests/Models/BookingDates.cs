using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    /// <summary>
    /// Дати заїзду та виїзду. Формат, який приймає API, — yyyy-MM-dd.
    /// Зберігаємо рядками навмисно: тест має надсилати рівно те, що
    /// записано у сценарії, без проміжного перетворення на DateTime
    /// і назад, бо саме на такому перетворенні губляться помилки формату.
    /// </summary>
    public class BookingDates
    {
        [JsonPropertyName("checkin")]
        public string CheckIn { get; set; }

        [JsonPropertyName("checkout")]
        public string CheckOut { get; set; }
    }
}
