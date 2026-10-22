using System;
using System.Collections.Generic;
using System.Linq;
using ApiTests.Clients;
using ApiTests.Models;
using ApiTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace ApiTests.StepDefinitions
{
    /// <summary>
    /// Кроки першого завдання — CRUD-операції сервісу бронювань.
    ///
    /// Жоден крок не звертається до RestSharp і не знає адрес endpoint-ів:
    /// він лише викликає метод клієнта й зберігає результат у пам'яті
    /// сценарію. Це той самий поділ, що й у ЛР2 між кроками та Page Object.
    ///
    /// Reqnroll сам створює цей клас для кожного сценарію й передає в
    /// конструктор пам'ять сценарію та клієнта — тому поля можна
    /// позначити readonly і не думати про їхній життєвий цикл.
    /// </summary>
    [Binding]
    public class BookingStepDefinitions
    {
        private readonly ScenarioState _state;
        private readonly BookingApiClient _client;

        public BookingStepDefinitions(ScenarioState state, BookingApiClient client)
        {
            _state = state;
            _client = client;
        }

        // ====================================================================
        //  Given — підготовка сценарію
        //
        //  Жоден крок Given не записує відповідь у LastResponse. Це зроблено
        //  навмисно: інакше перевірка «код відповіді 200» могла б випадково
        //  перевірити результат підготовки замість результату дії. Замість
        //  перевірок підготовка використовує «сторожові» винятки з текстом
        //  «ПЕРЕДУМОВА НЕ ВИКОНАНА», щоб невдала підготовка ніколи не
        //  виглядала як знайдений дефект.
        // ====================================================================

        [Given("a booking payload:")]
        public void GivenABookingPayload(DataTable table)
        {
            _state.RequestBooking = BookingFactory.FromTable(table);
        }

        [Given("the raw booking body:")]
        public void GivenTheRawBookingBody(string body)
        {
            _state.RequestJson = body;
        }

        [Given("the booking has been created")]
        public void GivenTheBookingHasBeenCreated()
        {
            var response = _client.CreateBooking(RequirePayload());

            if (response.StatusCode != 200 || response.Data == null || response.Data.BookingId <= 0)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: не вдалося створити бронювання, з яким має " +
                    "працювати сценарій. Відповідь: " + response.Describe());
            }

            RememberCreatedBooking(response.Data.BookingId);
        }

        [Given("I am authorised as the administrator")]
        public void GivenIAmAuthorisedAsTheAdministrator()
        {
            var response = _client.CreateToken(
                TestSettings.AdminUsername, TestSettings.AdminPassword);

            if (response.StatusCode != 200 || response.Data == null
                || string.IsNullOrWhiteSpace(response.Data.Token))
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: не вдалося отримати токен адміністратора. " +
                    "Відповідь: " + response.Describe());
            }

            _state.Token = response.Data.Token;
        }

        // ====================================================================
        //  When — дія, результат якої перевіряють кроки Then
        // ====================================================================

        [When("I ping the service")]
        public void WhenIPingTheService()
        {
            _state.LastResponse = _client.Ping();
        }

        [When("I send the booking to the service")]
        public void WhenISendTheBookingToTheService()
        {
            var response = _client.CreateBooking(RequirePayload());
            StoreCreateResult(response);
        }

        [When("I send the raw booking body to the service")]
        public void WhenISendTheRawBookingBodyToTheService()
        {
            if (_state.RequestJson == null)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: сценарій не задав тіла запиту.");
            }

            var response = _client.CreateBookingFromJson(_state.RequestJson);
            StoreCreateResult(response);
        }

        [When("I request the booking by its identifier")]
        public void WhenIRequestTheBookingByItsIdentifier()
        {
            var response = _client.GetBooking(_state.RequireBookingId());
            _state.LastResponse = response;
            _state.LastBooking = response.Data;
        }

        [When("I request the list of all booking identifiers")]
        public void WhenIRequestTheListOfAllBookingIdentifiers()
        {
            var response = _client.GetAllBookingIds();
            _state.LastResponse = response;
            _state.LastIdList = response.Data;
        }

        [When("I search for bookings of the guest {string} {string}")]
        public void WhenISearchForBookingsOfTheGuest(string firstName, string lastName)
        {
            var response = _client.FindBookingIds(firstName, lastName);
            _state.LastResponse = response;
            _state.LastIdList = response.Data;
        }

        [When("I replace the booking with:")]
        public void WhenIReplaceTheBookingWith(DataTable table)
        {
            _state.ReplacementBooking = BookingFactory.FromTable(table);

            var response = _client.ReplaceBooking(
                _state.RequireBookingId(), _state.ReplacementBooking, _state.RequireToken());

            _state.LastResponse = response;
            _state.LastBooking = response.Data;
        }

        [When("I try to replace the booking without a token with:")]
        public void WhenITryToReplaceTheBookingWithoutATokenWith(DataTable table)
        {
            var attempt = BookingFactory.FromTable(table);

            var response = _client.ReplaceBookingWithoutToken(_state.RequireBookingId(), attempt);

            _state.LastResponse = response;
            _state.LastBooking = response.Data;
        }

        /// <summary>
        /// Часткова зміна. Значення з таблиці надсилаються як текст — саме
        /// так, як їх написано у сценарії, без спроби вгадати тип. Для
        /// сценарію, що змінює ім'я, це природно; якщо колись знадобиться
        /// змінити число, це вимагатиме окремого кроку, і так і має бути —
        /// тест не повинен тихо перетворювати дані за спиною сценарію.
        /// </summary>
        [When("I change only the following fields of the booking:")]
        public void WhenIChangeOnlyTheFollowingFieldsOfTheBooking(DataTable table)
        {
            var fields = new Dictionary<string, object>();

            foreach (var row in table.Rows)
            {
                var name = row["field"];
                fields[name] = row["value"];
                _state.PatchedFields.Add(name);
            }

            var response = _client.UpdateBookingFields(
                _state.RequireBookingId(), fields, _state.RequireToken());

            _state.LastResponse = response;
            _state.LastBooking = response.Data;
        }

        [When("I delete the booking")]
        public void WhenIDeleteTheBooking()
        {
            var bookingId = _state.RequireBookingId();

            _state.LastResponse = _client.DeleteBooking(bookingId, _state.RequireToken());

            // Запис уже видалено самим сценарієм, тому прибирання після
            // сценарію не повинно намагатися видалити його вдруге.
            _state.CreatedBookingIds.Remove(bookingId);
        }

        [When("I try to delete the booking without a token")]
        public void WhenITryToDeleteTheBookingWithoutAToken()
        {
            _state.LastResponse = _client.DeleteBookingWithoutToken(_state.RequireBookingId());
        }

        [When("I request a token for {string} and {string}")]
        public void WhenIRequestATokenFor(string username, string password)
        {
            var response = _client.CreateToken(username, password);

            _state.LastResponse = response;
            _state.LastAuthResult = response.Data;

            if (response.Data != null && !string.IsNullOrWhiteSpace(response.Data.Token))
            {
                _state.Token = response.Data.Token;
            }
        }

        // ====================================================================
        //  Then — перевірки
        // ====================================================================

        [Then("the response contains a booking identifier")]
        public void ThenTheResponseContainsABookingIdentifier()
        {
            Assert.IsNotNull(_state.LastCreateResult,
                "У тілі відповіді немає об'єкта зі створеним бронюванням. Відповідь: " +
                _state.RequireLastResponse().Describe());

            Assert.IsTrue(_state.LastCreateResult.BookingId > 0,
                "Поле bookingid має містити додатне число, отримано " +
                _state.LastCreateResult.BookingId);
        }

        [Then("the returned booking matches the payload")]
        public void ThenTheReturnedBookingMatchesThePayload()
        {
            BookingComparison.AssertEqual(
                RequirePayload(), _state.LastBooking, "бронювання у відповіді");
        }

        [Then("the returned booking matches the replacement")]
        public void ThenTheReturnedBookingMatchesTheReplacement()
        {
            BookingComparison.AssertEqual(
                RequireReplacement(), _state.LastBooking, "бронювання у відповіді");
        }

        /// <summary>
        /// Повторне читання після зміни. Потрібне тому, що відповідь на PUT
        /// могла б показати нові дані, фактично їх не зберігши: сервіс
        /// просто повернув би назад те, що отримав. Перевіркою є саме
        /// окремий запит GET.
        /// </summary>
        [Then("reading the booking again returns the replacement")]
        public void ThenReadingTheBookingAgainReturnsTheReplacement()
        {
            BookingComparison.AssertEqual(
                RequireReplacement(), ReadBookingAgain(), "бронювання, прочитане повторно");
        }

        [Then("reading the booking again returns the original payload")]
        public void ThenReadingTheBookingAgainReturnsTheOriginalPayload()
        {
            BookingComparison.AssertEqual(
                RequirePayload(), ReadBookingAgain(), "бронювання, прочитане повторно");
        }

        [Then("the list contains the identifier of the created booking")]
        public void ThenTheListContainsTheIdentifierOfTheCreatedBooking()
        {
            var list = RequireIdList();
            var bookingId = _state.RequireBookingId();

            Assert.IsTrue(list.Any(item => item.BookingId == bookingId),
                "У списку з " + list.Count + " записів немає ідентифікатора " + bookingId + ".");
        }

        [Then("the list of found bookings is empty")]
        public void ThenTheListOfFoundBookingsIsEmpty()
        {
            var list = RequireIdList();

            Assert.AreEqual(0, list.Count,
                "Очікувався порожній список, а знайдено записів: " + list.Count +
                ". Перші з них: " +
                string.Join(", ", list.Take(5).Select(item => item.BookingId.ToString())));
        }

        [Then("the returned booking field {string} is {string}")]
        public void ThenTheReturnedBookingFieldIs(string field, string expected)
        {
            Assert.IsNotNull(_state.LastBooking,
                "У відповіді немає бронювання. Відповідь: " + _state.RequireLastResponse().Describe());

            Assert.AreEqual(expected, ReadField(_state.LastBooking, field),
                "Поле " + field + " у відповіді");
        }

        [Then("the returned booking keeps the other fields of the payload")]
        public void ThenTheReturnedBookingKeepsTheOtherFieldsOfThePayload()
        {
            BookingComparison.AssertEqual(
                RequirePayload(), _state.LastBooking,
                "бронювання після часткової зміни", _state.PatchedFields);
        }

        [Then("the response contains a non-empty token")]
        public void ThenTheResponseContainsANonEmptyToken()
        {
            Assert.IsNotNull(_state.LastAuthResult,
                "Тіло відповіді не розібрано як об'єкт авторизації. Відповідь: " +
                _state.RequireLastResponse().Describe());

            Assert.IsFalse(string.IsNullOrWhiteSpace(_state.LastAuthResult.Token),
                "Документація обіцяє в успішній відповіді поле token, але воно порожнє. " +
                "Відповідь: " + _state.RequireLastResponse().Describe());
        }

        [Then("the response contains no token")]
        public void ThenTheResponseContainsNoToken()
        {
            var token = _state.LastAuthResult == null ? null : _state.LastAuthResult.Token;

            Assert.IsTrue(string.IsNullOrWhiteSpace(token),
                "Невдала спроба входу не повинна повертати токен, а отримано \"" + token + "\".");
        }

        // ====================================================================
        //  Допоміжні методи
        // ====================================================================

        private Booking RequirePayload()
        {
            if (_state.RequestBooking == null)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: сценарій не задав даних бронювання.");
            }

            return _state.RequestBooking;
        }

        private Booking RequireReplacement()
        {
            if (_state.ReplacementBooking == null)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: сценарій не задав даних для заміни бронювання.");
            }

            return _state.ReplacementBooking;
        }

        private List<BookingIdRef> RequireIdList()
        {
            if (_state.LastIdList == null)
            {
                throw new InvalidOperationException(
                    "Тіло відповіді не розібрано як список ідентифікаторів. Відповідь: " +
                    _state.RequireLastResponse().Describe());
            }

            return _state.LastIdList;
        }

        private Booking ReadBookingAgain()
        {
            var response = _client.GetBooking(_state.RequireBookingId());

            Assert.AreEqual(200, response.StatusCode,
                "Не вдалося повторно прочитати бронювання для перевірки. Відповідь: " +
                response.Describe());

            return response.Data;
        }

        private void StoreCreateResult(ApiResponse<CreateBookingResponse> response)
        {
            _state.LastResponse = response;
            _state.LastCreateResult = response.Data;
            _state.LastBooking = response.Data == null ? null : response.Data.Booking;

            // Навіть якщо сценарій очікував відмови, а сервіс усе одно
            // створив запис, цей запис треба прибрати після сценарію.
            if (response.Data != null && response.Data.BookingId > 0)
            {
                RememberCreatedBooking(response.Data.BookingId);
            }
        }

        private void RememberCreatedBooking(int bookingId)
        {
            _state.BookingId = bookingId;

            if (!_state.CreatedBookingIds.Contains(bookingId))
            {
                _state.CreatedBookingIds.Add(bookingId);
            }
        }

        private static string ReadField(Booking booking, string field)
        {
            switch (field.Trim().ToLowerInvariant())
            {
                case "firstname":
                    return booking.FirstName;
                case "lastname":
                    return booking.LastName;
                case "totalprice":
                    return booking.TotalPrice.HasValue
                        ? booking.TotalPrice.Value.ToString(
                            System.Globalization.CultureInfo.InvariantCulture)
                        : null;
                case "depositpaid":
                    return booking.DepositPaid ? "true" : "false";
                case "additionalneeds":
                    return booking.AdditionalNeeds;
                case "checkin":
                    return booking.BookingDates == null ? null : booking.BookingDates.CheckIn;
                case "checkout":
                    return booking.BookingDates == null ? null : booking.BookingDates.CheckOut;
                default:
                    throw new InvalidOperationException(
                        "Сценарій посилається на невідоме поле бронювання: \"" + field + "\".");
            }
        }
    }
}
