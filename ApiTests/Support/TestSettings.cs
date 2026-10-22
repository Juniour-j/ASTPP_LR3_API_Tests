using System;
using System.Globalization;

namespace ApiTests.Support
{
    /// <summary>
    /// Єдине місце, де зберігаються адреси сервісів, облікові дані та
    /// таймаути. Жодне з цих значень не дублюється у кроках чи клієнтах:
    /// якщо адреса зміниться, правити потрібно буде один рядок.
    ///
    /// Кожне значення можна перекрити змінною середовища, не
    /// перекомпілюючи проєкт, — так само, як у ЛР2 задавався браузер.
    /// </summary>
    public static class TestSettings
    {
        /// <summary>Перше завдання: сервіс бронювань.</summary>
        public static string BookerBaseUrl
            => Read("BOOKER_BASE_URL", "https://restful-booker.herokuapp.com");

        /// <summary>Друге завдання: відкритий каталог книг Open Library.</summary>
        public static string OpenLibraryBaseUrl
            => Read("OPENLIBRARY_BASE_URL", "https://openlibrary.org");

        /// <summary>
        /// Облікові дані адміністратора, опубліковані в документації
        /// restful-booker. Це навчальний стенд, тому логін і пароль
        /// відомі всім; у реальному проєкті вони лежали б лише у
        /// змінних середовища.
        /// </summary>
        public static string AdminUsername => Read("BOOKER_USERNAME", "admin");

        public static string AdminPassword => Read("BOOKER_PASSWORD", "password123");

        /// <summary>
        /// Таймаут одного запиту. Узято з запасом: безкоштовний хостинг
        /// засинає при простої, і перший запит після сну може йти
        /// понад десять секунд.
        /// </summary>
        public static TimeSpan RequestTimeout
            => TimeSpan.FromSeconds(ReadInt("API_TIMEOUT_SECONDS", 60));

        /// <summary>Скільки разів «будити» сервіс перед початком прогону.</summary>
        public static int WarmUpAttempts => ReadInt("API_WARMUP_ATTEMPTS", 6);

        /// <summary>Пауза між спробами розбудити сервіс.</summary>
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
