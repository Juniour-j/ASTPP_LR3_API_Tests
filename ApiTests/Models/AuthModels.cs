using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    /// <summary>Облікові дані для отримання токена.</summary>
    public class AuthRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }

    /// <summary>
    /// Відповідь на спробу авторизації.
    ///
    /// Заповнене буде рівно одне з двох полів: Token при успіху або
    /// Reason при відмові. Обидва описані в одній моделі навмисно —
    /// саме тому, що API в обох випадках повертає код 200, і відрізнити
    /// успіх від відмови можна лише за вмістом тіла. Це зафіксовано
    /// як дефект Д4.
    /// </summary>
    public class AuthResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
