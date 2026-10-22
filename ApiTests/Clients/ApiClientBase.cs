using System;
using System.Diagnostics;
using System.Text.Json;
using ApiTests.Support;
using RestSharp;

namespace ApiTests.Clients
{
    /// <summary>
    /// Спільна основа всіх клієнтів API. Тут і лише тут створюється
    /// RestClient, задається таймаут і виконуються запити.
    ///
    /// Аналогія з ЛР2: там BasePage тримав драйвер і методи очікування,
    /// а конкретні сторінки лише описували свої елементи. Тут базовий
    /// клієнт тримає з'єднання, а конкретні клієнти лише описують свої
    /// endpoint-и.
    /// </summary>
    public abstract class ApiClientBase : IDisposable
    {
        private readonly RestClient _client;

        /// <summary>
        /// Налаштування розбору JSON. Назви полів задані в моделях
        /// атрибутами JsonPropertyName, тож автоматичні перетворення
        /// не потрібні; нечутливість до регістру ввімкнено як запас
        /// міцності.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions =
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        /// <summary>Базова адреса сервісу — потрібна для повідомлень про помилки.</summary>
        protected string BaseUrl { get; private set; }

        protected ApiClientBase(string baseUrl)
        {
            BaseUrl = baseUrl;

            var options = new RestClientOptions(baseUrl)
            {
                // Критично для тестування: код 500 або 404 — це результат
                // перевірки, а не збій виконання. Якби бібліотека кидала
                // виняток на кожну невдалу відповідь, негативні сценарії
                // не можна було б написати взагалі.
                ThrowOnAnyError = false,

                // Так само критично. За замовчуванням RestSharp позначає
                // відповідь як невдалу, якщо не зміг розібрати її тіло.
                // Нам це заважало б: один зі сценаріїв перевіряє саме те,
                // що сервіс повертає HTML там, де обіцяв JSON.
                FailOnDeserializationError = false,
                ThrowOnDeserializationError = false,

                Timeout = TestSettings.RequestTimeout,
                FollowRedirects = true
            };

            _client = new RestClient(options);
        }

        /// <summary>Виконати запит без розбору тіла — коли перевіряється лише код.</summary>
        protected ApiResponse Send(RestRequest request)
        {
            PrepareHeaders(request);

            var watch = Stopwatch.StartNew();
            var response = _client.Execute(request);
            watch.Stop();

            EnsureServerAnswered(request, response);

            return new ApiResponse
            {
                StatusCode = (int)response.StatusCode,
                ReasonPhrase = response.StatusDescription,
                Content = response.Content,
                ContentType = response.ContentType,
                ElapsedMilliseconds = watch.ElapsedMilliseconds
            };
        }

        /// <summary>
        /// Виконати запит і додатково розібрати тіло у об'єкт типу T.
        ///
        /// Розбір робиться вручну, а не методом Execute&lt;T&gt; бібліотеки,
        /// і на це є причина. RestSharp обирає засіб розбору за заголовком
        /// Content-Type відповіді, і текст HTML він віддає розбирачеві XML.
        /// На сторінці помилки Open Library це давало виняток «DTD is
        /// prohibited», тобто тест падав із повідомленням про XML там, де
        /// мав спокійно зафіксувати: сервіс відповів у форматі HTML.
        /// Власний розбір прибирає цей клас проблем: якщо тіло не JSON
        /// або не розбирається, Data лишається порожнім, а код, тип вмісту
        /// й текст відповіді доступні перевіркам.
        /// </summary>
        protected ApiResponse<T> Send<T>(RestRequest request)
        {
            var response = Send(request);

            return new ApiResponse<T>
            {
                StatusCode = response.StatusCode,
                ReasonPhrase = response.ReasonPhrase,
                Content = response.Content,
                ContentType = response.ContentType,
                ElapsedMilliseconds = response.ElapsedMilliseconds,
                Data = Deserialize<T>(response)
            };
        }

        /// <summary>
        /// Заголовок Accept задається явно для кожного запиту.
        ///
        /// Без цього RestSharp надсилає власний перелік усіх форматів,
        /// які вміє розбирати: «application/json, text/json, text/x-json,
        /// text/javascript, application/xml, text/xml». Сервіс
        /// restful-booker такого переліку не розуміє й відповідає кодом
        /// 418 I'm a Teapot на будь-який запит. Це було б легко прийняти
        /// за дефект сервісу, хоча насправді причина в налаштуваннях
        /// клієнта: з заголовком «application/json» той самий запит
        /// проходить нормально. Документація сервісу прямо описує Accept
        /// серед заголовків запиту, тож значення взято з неї.
        /// </summary>
        private static void PrepareHeaders(RestRequest request)
        {
            request.AddOrUpdateHeader("Accept", "application/json");
        }

        private static T Deserialize<T>(ApiResponse response)
        {
            if (string.IsNullOrWhiteSpace(response.Content))
            {
                return default(T);
            }

            var contentType = (response.ContentType ?? string.Empty).ToLowerInvariant();

            if (!contentType.Contains("json"))
            {
                return default(T);
            }

            try
            {
                return JsonSerializer.Deserialize<T>(response.Content, JsonOptions);
            }
            catch (JsonException)
            {
                // Тіло оголошене як JSON, але розібрати його не вдалося.
                // Це не привід падати: нехай перевірка сама вирішить,
                // чи є це порушенням вимоги.
                return default(T);
            }
        }

        /// <summary>
        /// Захист від найнебезпечнішої помилки в автотестах — коли збій
        /// мережі виглядає як знайдений дефект.
        ///
        /// Ознака того, що сервер відповів, — наявність коду стану.
        /// Коди 4xx і 5xx теж є відповіддю і теж є результатом перевірки,
        /// тому пропускаються далі. А ось відсутність коду взагалі
        /// (немає мережі, сервіс не піднявся, таймаут) означає, що
        /// перевіряти нічого: без цієї перевірки тест упав би з
        /// повідомленням «очікувалось 200, отримано 0», і збій зв'язку
        /// виглядав би як дефект API.
        ///
        /// Окремо зазначимо: властивість ResponseStatus для цього не
        /// годиться. RestSharp виставляє їй значення Error на будь-яку
        /// невдалу відповідь, зокрема на очікувані 404 і 422, — тобто
        /// саме на ті випадки, які негативні сценарії й перевіряють.
        /// </summary>
        private void EnsureServerAnswered(RestRequest request, RestResponse response)
        {
            if ((int)response.StatusCode != 0)
            {
                return;
            }

            throw new InvalidOperationException(
                "ЗАПИТ НЕ ДІЙШОВ ДО СЕРВЕРА. " +
                request.Method.ToString().ToUpperInvariant() + " " +
                BaseUrl + "/" + request.Resource +
                " — стан: " + response.ResponseStatus +
                ". Повідомлення: " + (response.ErrorMessage ?? "немає") +
                ". Це збій зв'язку або недоступність сервісу, а не дефект API.",
                response.ErrorException);
        }

        public void Dispose()
        {
            _client.Dispose();
        }
    }
}
