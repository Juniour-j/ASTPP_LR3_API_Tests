using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    
    public class AuthRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }

    /// <summary>
    /// дефект Д4. 200 
    /// </summary>
    public class AuthResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
