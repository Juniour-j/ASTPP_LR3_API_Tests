using System;
using System.Linq;
using ApiTests.Models;
using ApiTests.Support;
using ApiTests.Clients;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace ApiTests.StepDefinitions
{
    /// <summary>
    /// Кроки другого завдання — пошук у каталозі книг Open Library.
    ///
    /// Перевірки кодів відповіді й формату винесені у спільний клас
    /// CommonStepDefinitions, тому тут лишилися тільки кроки, що
    /// стосуються саме каталогу: скільки знайдено, які поля заповнені,
    /// чи не повторюються сторінки.
    /// </summary>
    [Binding]
    public class LibraryStepDefinitions
    {
        private readonly ScenarioState _state;
        private readonly OpenLibraryApiClient _client;

        public LibraryStepDefinitions(ScenarioState state, OpenLibraryApiClient client)
        {
            _state = state;
            _client = client;
        }

        // ====================================================================
        //  When
        // ====================================================================

        [When("I search the library for books titled {string}")]
        public void WhenISearchTheLibraryForBooksTitled(string title)
        {
            Search(title, null, null);
        }

        /// <summary>
        /// Розмір сторінки і зсув приймаються як текст, щоб сценарій міг
        /// надіслати й некоректне значення на зразок "-5" рівно в тому
        /// вигляді, в якому воно написане.
        /// </summary>
        [When("I search the library for books titled {string} with limit {string} and offset {string}")]
        public void WhenISearchTheLibraryForBooksTitledWithLimitAndOffset(
            string title, string limit, string offset)
        {
            Search(title, limit, offset);
        }

        [When("I remember the result as the first page")]
        public void WhenIRememberTheResultAsTheFirstPage()
        {
            _state.FirstPage = RequireSearchResult();
        }

        [When("I request the book with the ISBN {string}")]
        public void WhenIRequestTheBookWithTheIsbn(string isbn)
        {
            var response = _client.GetBookByIsbn(isbn);

            _state.LastResponse = response;
            _state.LastIsbnBook = response.Data;
        }

        // ====================================================================
        //  Then
        // ====================================================================

        [Then("at least one book was found")]
        public void ThenAtLeastOneBookWasFound()
        {
            var result = RequireSearchResult();

            Assert.IsTrue(result.NumFound > 0,
                "Сервіс повідомив, що знайдено 0 книг, хоча запит стосується відомого твору.");

            Assert.IsTrue(result.Docs != null && result.Docs.Count > 0,
                "Поле numFound дорівнює " + result.NumFound +
                ", але масив docs порожній — відповідь суперечить сама собі.");
        }

        [Then("no books were found")]
        public void ThenNoBooksWereFound()
        {
            var result = RequireSearchResult();

            Assert.AreEqual(0, result.NumFound,
                "Очікувалося 0 знайдених книг, а сервіс повідомив " + result.NumFound + ".");

            Assert.AreEqual(0, result.Docs == null ? 0 : result.Docs.Count,
                "Очікувався порожній масив docs.");
        }

        [Then("at least one of the found titles contains {string}")]
        public void ThenAtLeastOneOfTheFoundTitlesContains(string fragment)
        {
            var documents = RequireDocuments();
            var needle = fragment.ToLowerInvariant();

            var matches = documents.Any(document =>
                document.Title != null && document.Title.ToLowerInvariant().Contains(needle));

            Assert.IsTrue(matches,
                "Серед знайдених назв немає жодної, що містить \"" + fragment + "\". Знайдено: " +
                string.Join(" | ", documents.Select(document => document.Title)));
        }

        /// <summary>
        /// Ключ і назва — це те, чим твір узагалі ідентифікується, тому
        /// вони мають бути в кожному записі.
        ///
        /// Поля author_name тут навмисно немає. Перша версія перевірки
        /// вимагала автора в кожному записі й упала на десятому результаті:
        /// у відкритому каталозі, який наповнює спільнота, трапляються
        /// твори без зазначеного автора. Вимога «сервіс повертає
        /// запрошені поля» не означає «кожне поле завжди заповнене», і
        /// тест не повинен вимагати більше, ніж вимога. Той самий
        /// принцип, за яким у першому завданні перевіряється клас 4xx,
        /// а не конкретний код.
        /// </summary>
        [Then("every found record has a key and a title")]
        public void ThenEveryFoundRecordHasAKeyAndATitle()
        {
            var documents = RequireDocuments();

            for (var index = 0; index < documents.Count; index++)
            {
                var document = documents[index];
                var position = "запис №" + (index + 1);

                Assert.IsFalse(string.IsNullOrWhiteSpace(document.Key),
                    position + ": поле key порожнє");

                Assert.IsFalse(string.IsNullOrWhiteSpace(document.Title),
                    position + " (" + document.Key + "): поле title порожнє");
            }
        }

        /// <summary>
        /// Перевірка контракту параметра fields: сервіс має повернути
        /// саме запрошені поля й нічого зайвого. Без цього параметра
        /// кожен запис важив би десятки кілобайтів, тому обіцянка
        /// звузити відповідь — частина контракту, а не дрібниця.
        ///
        /// Перевірка робиться по сирому тексту відповіді, а не по
        /// моделі: модель мовчки ігнорує невідомі поля, тому зайве поле
        /// через неї не побачити.
        /// </summary>
        [Then("the records contain only the requested fields")]
        public void ThenTheRecordsContainOnlyTheRequestedFields()
        {
            var requested = new System.Collections.Generic.HashSet<string>(
                new[] { "key", "title", "author_name", "first_publish_year" });

            var content = _state.RequireLastResponse().Content;

            using (var parsed = System.Text.Json.JsonDocument.Parse(content))
            {
                var documents = parsed.RootElement.GetProperty("docs");
                var position = 0;

                foreach (var document in documents.EnumerateArray())
                {
                    position++;

                    foreach (var field in document.EnumerateObject())
                    {
                        Assert.IsTrue(requested.Contains(field.Name),
                            "Запис №" + position + " містить поле \"" + field.Name +
                            "\", якого запит не просив. Запитані поля: " +
                            string.Join(", ", requested) + ".");
                    }
                }
            }
        }

        [Then("exactly {int} records are returned")]
        public void ThenExactlyRecordsAreReturned(int expected)
        {
            var documents = RequireDocuments();

            Assert.AreEqual(expected, documents.Count,
                "Запрошено сторінку розміром " + expected + " записів, отримано " +
                documents.Count + ".");
        }

        [Then("the reported offset is {int}")]
        public void ThenTheReportedOffsetIs(int expected)
        {
            var result = RequireSearchResult();

            Assert.AreEqual(expected, result.Start,
                "Запрошено зсув " + expected + ", а у відповіді поле start дорівнює " +
                result.Start + ".");
        }

        [Then("the current page contains none of the records of the first page")]
        public void ThenTheCurrentPageContainsNoneOfTheRecordsOfTheFirstPage()
        {
            if (_state.FirstPage == null)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: першу сторінку не збережено.");
            }

            var firstPageKeys = (_state.FirstPage.Docs ?? new System.Collections.Generic.List<SearchDoc>())
                .Select(document => document.Key)
                .ToList();

            var repeated = RequireDocuments()
                .Select(document => document.Key)
                .Where(key => firstPageKeys.Contains(key))
                .ToList();

            Assert.AreEqual(0, repeated.Count,
                "Друга сторінка повторює записи першої: " + string.Join(", ", repeated) +
                ". Отже, зсув offset не зсуває вікно результатів.");
        }

        [Then("the found book has a title")]
        public void ThenTheFoundBookHasATitle()
        {
            Assert.IsNotNull(_state.LastIsbnBook,
                "Тіло відповіді не розібрано як книгу. Відповідь: " +
                _state.RequireLastResponse().Describe());

            Assert.IsFalse(string.IsNullOrWhiteSpace(_state.LastIsbnBook.Title),
                "Книга знайдена, але поле title порожнє.");
        }

        // ====================================================================
        //  Допоміжні методи
        // ====================================================================

        private void Search(string title, string limit, string offset)
        {
            var response = _client.SearchByTitle(title, limit, offset);

            _state.LastResponse = response;
            _state.LastSearch = response.Data;
        }

        private SearchResponse RequireSearchResult()
        {
            if (_state.LastSearch == null)
            {
                throw new InvalidOperationException(
                    "Тіло відповіді не розібрано як результат пошуку. Відповідь: " +
                    _state.RequireLastResponse().Describe());
            }

            return _state.LastSearch;
        }

        private System.Collections.Generic.List<SearchDoc> RequireDocuments()
        {
            var result = RequireSearchResult();

            if (result.Docs == null)
            {
                throw new InvalidOperationException(
                    "У відповіді немає масиву docs. Відповідь: " +
                    _state.RequireLastResponse().Describe());
            }

            return result.Docs;
        }
    }
}
