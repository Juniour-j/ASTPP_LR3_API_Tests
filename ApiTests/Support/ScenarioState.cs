using System;
using System.Collections.Generic;
using ApiTests.Clients;
using ApiTests.Models;

namespace ApiTests.Support
{
    /// <summary>
    /// Пам'ять одного сценарію: те, що крок Given підготував, крок When
    /// надіслав, а крок Then має перевірити.
    ///
    /// Чому окремий клас, а не статичні поля: Reqnroll створює новий
    /// екземпляр цього класу для кожного сценарію й передає його в
    /// конструктор класів кроків. Тому сценарії не бачать даних один
    /// одного, і їх можна запускати паралельно. Статичне поле, навпаки,
    /// було б спільним для всіх і давало б випадкові падіння.
    /// </summary>
    public class ScenarioState
    {
        /// <summary>Токен, отриманий у кроці авторизації.</summary>
        public string Token { get; set; }

        /// <summary>Бронювання, яке підготував крок Given і надішле крок When.</summary>
        public Booking RequestBooking { get; set; }

        /// <summary>Готовий текст JSON для негативних сценаріїв.</summary>
        public string RequestJson { get; set; }

        /// <summary>
        /// Дані, якими сценарій замінює бронювання у кроці PUT.
        /// Зберігаються окремо від RequestBooking, щоб перевірка могла
        /// порівняти результат саме із заміною, а не з початковими даними.
        /// </summary>
        public Booking ReplacementBooking { get; set; }

        /// <summary>
        /// Імена полів, які сценарій змінив частковим оновленням PATCH.
        /// Потрібні перевірці «решта полів лишилася незмінною»: вона
        /// порівнює всі поля, крім перелічених тут.
        /// </summary>
        public List<string> PatchedFields { get; private set; }

        /// <summary>Перша сторінка пошуку — для порівняння з наступною.</summary>
        public SearchResponse FirstPage { get; set; }

        /// <summary>Ідентифікатор бронювання, з яким працює сценарій.</summary>
        public int? BookingId { get; set; }

        /// <summary>
        /// Усе, що сценарій створив на сервері. Після сценарію хуки
        /// видаляють ці записи, щоб прогін не залишав по собі смітника
        /// і щоб повторний запуск давав той самий результат.
        /// </summary>
        public List<int> CreatedBookingIds { get; private set; }

        /// <summary>Остання відповідь сервера: код, тіло, тип вмісту.</summary>
        public ApiResponse LastResponse { get; set; }

        public CreateBookingResponse LastCreateResult { get; set; }

        public Booking LastBooking { get; set; }

        public AuthResponse LastAuthResult { get; set; }

        public List<BookingIdRef> LastIdList { get; set; }

        public SearchResponse LastSearch { get; set; }

        public IsbnBook LastIsbnBook { get; set; }

        public ScenarioState()
        {
            CreatedBookingIds = new List<int>();
            PatchedFields = new List<string>();
        }

        /// <summary>
        /// Повернути ідентифікатор бронювання або впасти з явним
        /// повідомленням про невиконану передумову.
        ///
        /// Той самий підхід, що й у ЛР2: якщо підготовка сценарію не
        /// склалася, падіння має прямо про це сказати, а не виглядати
        /// як знайдений дефект.
        /// </summary>
        public int RequireBookingId()
        {
            if (!BookingId.HasValue)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: сценарій не має ідентифікатора бронювання. " +
                    "Крок створення або пошуку бронювання не виконався.");
            }

            return BookingId.Value;
        }

        /// <summary>Повернути токен або впасти з явним повідомленням.</summary>
        public string RequireToken()
        {
            if (string.IsNullOrEmpty(Token))
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: сценарій не має токена доступу. " +
                    "Крок авторизації не виконався.");
            }

            return Token;
        }

        /// <summary>Повернути останню відповідь або впасти з явним повідомленням.</summary>
        public ApiResponse RequireLastResponse()
        {
            if (LastResponse == null)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: жодного запиту в сценарії не виконано, " +
                    "перевіряти нічого.");
            }

            return LastResponse;
        }
    }
}
