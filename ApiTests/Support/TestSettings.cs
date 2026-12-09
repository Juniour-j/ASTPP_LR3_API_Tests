using System;
using System.Globalization;

namespace ApiTests.Support
{
    
    public static class TestSettings
    {
        public static string BookerBaseUrl
            => Read("BOOKER_BASE_URL", "https://restful-booker.herokuapp.com");

        public static string OpenLibraryBaseUrl
            => Read("OPENLIBRARY_BASE_URL", "https://openlibrary.org");

        public static string AdminUsername => Read("BOOKER_USERNAME", "admin");

        public static string AdminPassword => Read("BOOKER_PASSWORD", "password123");

        /// <summary>
        /// заснув? нічо розбудим -_- )
        /// </summary>
        public static TimeSpan RequestTimeout
            => TimeSpan.FromSeconds(ReadInt("API_TIMEOUT_SECONDS", 60));

        public static int WarmUpAttempts => ReadInt("API_WARMUP_ATTEMPTS", 6);

        public static TimeSpan WarmUpPause
            => TimeSpan.FromSeconds(ReadInt("API_WARMUP_PAUSE_SECONDS", 5));

        private static string Read(string variable, string fallback)
        {
            var value = Environment.GetEnvironmentVariable(variable);
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        private static int ReadInt(string variable, int fallback)
        {
            var raw = Environment.GetEnvironmentVariable(variable);
            int parsed;
            if (!string.IsNullOrWhiteSpace(raw) &&
                int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
            {
                return parsed;
            }

            return fallback;
        }
    }
}
