using ApiTests.Models;
using ApiTests.Support;
using RestSharp;

namespace ApiTests.Clients
{
    /// <summary>
    /// Клієнт відкритого каталогу книг Open Library — друге завдання
    /// роботи. Категорія «Books» зі списку public-api-lists.
    ///
    /// Сервіс працює без реєстрації й без ключа, тому перевіряються
    /// лише операції читання: пошук, посторінковий вивід і отримання
    /// книги за номером ISBN.
    /// </summary>
    public class OpenLibraryApiClient : ApiClientBase
    {
        public OpenLibraryApiClient() : base(TestSettings.OpenLibraryBaseUrl)
        {
        }

        /// <summary>
        /// Пошук книг за назвою.
        ///
        /// Параметри limit і offset приймаються рядками навмисно: тест
        /// має надіслати рівно те, що написано у сценарії, включно з
        /// некоректними значеннями на зразок «-5». Якби тип був int,
        /// сценарій не міг би надіслати, скажімо, «abc». Значення null
        /// означає, що параметр не надсилається взагалі.
        ///
        /// Параметр fields звужує відповідь до потрібних полів: без
        /// нього сервіс повертає десятки кілобайтів на кожну книгу.
        /// </summary>
        public ApiResponse<SearchResponse> SearchByTitle(string title, string limit, string offset)
        {
            var request = new RestRequest("search.json", Method.Get);

            // Документація Search API описує параметр q — сам запит,
            // fields — перелік потрібних полів, offset і limit — посторінковий
            // вивід. Пошук саме за назвою задається синтаксисом title:"…"
            // всередині q, тому всі параметри запиту — задокументовані.
            request.AddQueryParameter("q", "title:\"" + title + "\"");
            request.AddQueryParameter("fields", "key,title,author_name,first_publish_year");

            if (limit != null)
            {
                request.AddQueryParameter("limit", limit);
            }

            if (offset != null)
            {
                request.AddQueryParameter("offset", offset);
            }

            return Send<SearchResponse>(request);
        }

        /// <summary>Пошук без обмеження кількості та без зсуву.</summary>
        public ApiResponse<SearchResponse> SearchByTitle(string title)
        {
            return SearchByTitle(title, null, null);
        }

        /// <summary>
        /// Книга за номером ISBN.
        ///
        /// Розширення .json в адресі вимагає відповіді у форматі JSON,
        /// і заголовок Accept: application/json (його базовий клієнт
        /// додає до кожного запиту) вимагає того самого. Тому відповідь
        /// із Content-Type: text/html буде порушенням обіцяного
        /// контракту — саме це перевіряє один із сценаріїв.
        /// </summary>
        public ApiResponse<IsbnBook> GetBookByIsbn(string isbn)
        {
            return Send<IsbnBook>(new RestRequest("isbn/" + isbn + ".json", Method.Get));
        }
    }
}
