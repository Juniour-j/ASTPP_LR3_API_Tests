using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ApiTests.Models
{
    /// <summary>
    /// Відповідь пошуку Open Library.
    ///
    /// NumFound — скільки знайдено всього, Start — зсув поточної
    /// сторінки, Docs — самі знайдені записи. Саме ці три поля
    /// дозволяють перевірити посторінковий вивід.
    /// </summary>
    public class SearchResponse
    {
        [JsonPropertyName("numFound")]
        public int NumFound { get; set; }

        [JsonPropertyName("start")]
        public int Start { get; set; }

        [JsonPropertyName("docs")]
        public List<SearchDoc> Docs { get; set; }
    }

    /// <summary>
    /// Один знайдений твір. Полів у відповіді значно більше, але
    /// запит звужує їх параметром fields — описуємо лише ті, що
    /// насправді перевіряємо.
    /// </summary>
    public class SearchDoc
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("author_name")]
        public List<string> AuthorName { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }
    }

    /// <summary>
    /// Книга, отримана за номером ISBN (endpoint /isbn/{isbn}.json).
    /// Описано лише ті поля, що перевіряються у сценаріях.
    /// </summary>
    public class IsbnBook
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("publish_date")]
        public string PublishDate { get; set; }

        [JsonPropertyName("number_of_pages")]
        public int? NumberOfPages { get; set; }
    }
}
