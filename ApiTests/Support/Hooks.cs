using System;
using System.Threading;
using ApiTests.Clients;
using Reqnroll;

namespace ApiTests.Support
{
    /// <summary>
    /// Дії до і після сценаріїв — аналог BrowserHooks із ЛР2, де
    /// відкривався й закривався браузер. Тут закривати нічого не
    /// потрібно (HTTP не тримає сеансу), зате потрібно прибрати за
    /// собою створені на сервері записи.
    /// </summary>
    [Binding]
    public class Hooks
    {
        private readonly ScenarioState _state;
        private readonly BookingApiClient _bookingClient;

        /// <summary>
        /// Reqnroll сам створює ці об'єкти для кожного сценарію й
        /// передає сюди. Клієнт реалізує IDisposable, тому контейнер
        /// закриє його після сценарію без нашої участі.
        /// </summary>
        public Hooks(ScenarioState state, BookingApiClient bookingClient)
        {
            _state = state;
            _bookingClient = bookingClient;
        }

        /// <summary>
        /// Один раз перед усім прогоном: «розбудити» сервіс.
        ///
        /// Безкоштовний хостинг Heroku гасить застосунок при простої,
        /// і перший запит після сну може не вкластися в таймаут. Без
        /// цього кроку перший сценарій падав би випадково, а студент
        /// вважав би це дефектом.
        ///
        /// Важливо: тут перевіряється лише те, що сервіс узагалі
        /// відповідає. Який саме код він повертає — питання окремого
        /// сценарію, і цей хук його не підміняє.
        /// </summary>
        [BeforeTestRun]
        public static void WakeUpService()
        {
            Exception lastFailure = null;

            using (var client = new BookingApiClient())
            {
                for (var attempt = 1; attempt <= TestSettings.WarmUpAttempts; attempt++)
                {
                    try
                    {
                        var response = client.Ping();
                        Console.WriteLine(
                            "[підготовка] спроба " + attempt + ": сервіс відповів кодом " +
                            response.StatusCode + " за " + response.ElapsedMilliseconds + " мс");
                        return;
                    }
                    catch (Exception failure)
                    {
                        lastFailure = failure;
                        Console.WriteLine(
                            "[підготовка] спроба " + attempt + " не вдалася: " + failure.Message);
                        Thread.Sleep(TestSettings.WarmUpPause);
                    }
                }
            }

            throw new InvalidOperationException(
                "Сервіс " + TestSettings.BookerBaseUrl + " не відповів за " +
                TestSettings.WarmUpAttempts + " спроб. Прогін зупинено навмисно: " +
                "інакше всі сценарії впали б, і це виглядало б як дефекти API.",
                lastFailure);
        }

        /// <summary>
        /// Після кожного сценарію видалити створені ним бронювання.
        ///
        /// Токен беремо свіжий, а не з пам'яті сценарію: сценарій міг
        /// перевіряти саме відмову в авторизації, і тоді токена в нього
        /// немає. Помилки прибирання лише друкуються в журнал і не
        /// впливають на результат сценарію — прибирання не є перевіркою.
        /// </summary>
        [AfterScenario]
        public void RemoveCreatedBookings()
        {
            if (_state.CreatedBookingIds.Count == 0)
            {
                return;
            }

            string token;
            try
            {
                var auth = _bookingClient.CreateToken(
                    TestSettings.AdminUsername, TestSettings.AdminPassword);
                token = auth.Data != null ? auth.Data.Token : null;
            }
            catch (Exception failure)
            {
                Console.WriteLine("[прибирання] не вдалося отримати токен: " + failure.Message);
                return;
            }

            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("[прибирання] токен не отримано, записи залишилися на сервері");
                return;
            }

            foreach (var bookingId in _state.CreatedBookingIds)
            {
                try
                {
                    var response = _bookingClient.DeleteBooking(bookingId, token);
                    Console.WriteLine(
                        "[прибирання] видалено бронювання " + bookingId +
                        ", код " + response.StatusCode);
                }
                catch (Exception failure)
                {
                    Console.WriteLine(
                        "[прибирання] бронювання " + bookingId +
                        " видалити не вдалося: " + failure.Message);
                }
            }
        }
    }
}
