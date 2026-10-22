using System.Collections.Generic;
using ApiTests.Models;
using ApiTests.Support;
using RestSharp;

namespace ApiTests.Clients
{
    /// <summary>
    /// Клієнт сервісу бронювань restful-booker.
    ///
    /// Кожен метод — це одна операція API. Адреси endpoint-ів
    /// («booking», «booking/5», «auth») не згадуються більше ніде в
    /// проєкті: кроки говорять «створити бронювання», а не «зробити
    /// POST на /booking». Це той самий принцип, що й Page Object у ЛР2,
    /// лише застосований до API.
    /// </summary>
    public class BookingApiClient : ApiClientBase
    {
        public BookingApiClient() : base(TestSettings.BookerBaseUrl)
        {
        }

        /// <summary>
        /// Перевірка доступності сервісу. Тіло відповіді не розбирається:
        /// сервіс повертає звичайний текст, а перевіряється тільки код.
        /// </summary>
        public ApiResponse Ping()
        {
            return Send(new RestRequest("ping", Method.Get));
        }

        /// <summary>Отримати токен доступу за логіном і паролем.</summary>
        public ApiResponse<AuthResponse> CreateToken(string username, string password)
        {
            var request = new RestRequest("auth", Method.Post);
            request.AddJsonBody(new AuthRequest { Username = username, Password = password });
            return Send<AuthResponse>(request);
        }

        /// <summary>Список ідентифікаторів усіх бронювань.</summary>
        public ApiResponse<List<BookingIdRef>> GetAllBookingIds()
        {
            return Send<List<BookingIdRef>>(new RestRequest("booking", Method.Get));
        }

        /// <summary>
        /// Пошук бронювань за іменем і прізвищем. Параметри додаються
        /// методом AddQueryParameter, а не склеюванням рядка, тому
        /// кодування спеціальних символів бібліотека робить сама.
        /// </summary>
        public ApiResponse<List<BookingIdRef>> FindBookingIds(string firstName, string lastName)
        {
            var request = new RestRequest("booking", Method.Get);
            request.AddQueryParameter("firstname", firstName);
            request.AddQueryParameter("lastname", lastName);
            return Send<List<BookingIdRef>>(request);
        }

        /// <summary>Прочитати одне бронювання за ідентифікатором.</summary>
        public ApiResponse<Booking> GetBooking(int bookingId)
        {
            return Send<Booking>(new RestRequest("booking/" + bookingId, Method.Get));
        }

        /// <summary>Створити бронювання з коректно заповненої моделі.</summary>
        public ApiResponse<CreateBookingResponse> CreateBooking(Booking booking)
        {
            var request = new RestRequest("booking", Method.Post);
            request.AddJsonBody(booking);
            return Send<CreateBookingResponse>(request);
        }

        /// <summary>
        /// Створити бронювання з готового тексту JSON.
        ///
        /// Потрібно для негативних сценаріїв, які не виражаються через
        /// модель: пропущене обов'язкове поле (модель надіслала б його
        /// зі значенням null, а не пропустила) або рядок там, де
        /// очікується число. Тест має надіслати рівно те, що написано
        /// у сценарії.
        /// </summary>
        public ApiResponse<CreateBookingResponse> CreateBookingFromJson(string json)
        {
            var request = new RestRequest("booking", Method.Post);
            request.AddStringBody(json, DataFormat.Json);
            return Send<CreateBookingResponse>(request);
        }

        /// <summary>Повністю замінити бронювання. Потребує токена.</summary>
        public ApiResponse<Booking> ReplaceBooking(int bookingId, Booking booking, string token)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Put);
            AddToken(request, token);
            request.AddJsonBody(booking);
            return Send<Booking>(request);
        }

        /// <summary>Повна заміна без токена — для перевірки захисту операції.</summary>
        public ApiResponse<Booking> ReplaceBookingWithoutToken(int bookingId, Booking booking)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Put);
            request.AddJsonBody(booking);
            return Send<Booking>(request);
        }

        /// <summary>
        /// Змінити лише перелічені поля бронювання.
        ///
        /// Набір полів передається словником, а не текстом JSON, щоб
        /// крок міг зібрати його з таблиці Gherkin без ручного
        /// складання рядків.
        /// </summary>
        public ApiResponse<Booking> UpdateBookingFields(
            int bookingId, Dictionary<string, object> fields, string token)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Patch);
            AddToken(request, token);
            request.AddJsonBody(fields);
            return Send<Booking>(request);
        }

        /// <summary>Видалити бронювання. Тіло відповіді сервіс не надсилає.</summary>
        public ApiResponse DeleteBooking(int bookingId, string token)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Delete);
            AddToken(request, token);
            return Send(request);
        }

        /// <summary>Видалення без токена — для перевірки захисту операції.</summary>
        public ApiResponse DeleteBookingWithoutToken(int bookingId)
        {
            return Send(new RestRequest("booking/" + bookingId, Method.Delete));
        }

        /// <summary>
        /// Сервіс приймає токен у заголовку Cookie у вигляді token=…
        /// Це нестандартний спосіб (зазвичай використовують заголовок
        /// Authorization), але він описаний у документації сервісу,
        /// тому саме його й застосовуємо.
        /// </summary>
        private static void AddToken(RestRequest request, string token)
        {
            request.AddHeader("Cookie", "token=" + token);
        }
    }
}
