using System;
using System.Threading;
using ApiTests.Clients;
using Reqnroll;

namespace ApiTests.Support
{
    
    [Binding]
    public class Hooks
    {
        private readonly ScenarioState _state;
        private readonly BookingApiClient _bookingClient;

        public Hooks(ScenarioState state, BookingApiClient bookingClient)
        {
            _state = state;
            _bookingClient = bookingClient;
        }

        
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
                            response.StatusCode);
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
        /// свіжий токен берем - чек відмови 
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
