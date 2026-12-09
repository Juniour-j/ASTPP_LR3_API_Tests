namespace ApiTests.Clients
{

    public class ApiResponse
    {
       
        public int StatusCode { get; set; }
        public string ReasonPhrase { get; set; }
        public string Content { get; set; }
        public string ContentType { get; set; }

        public string Describe()
        {
            var body = Content ?? string.Empty;
            if (body.Length > 500)
            {
                body = body.Substring(0, 500) + "… (скорочено)";
            }

            return "HTTP " + StatusCode + " " + ReasonPhrase +
                   ", Content-Type: " + (ContentType ?? "немає") +
                   ", тіло: " + body;
        }
    }

    /// <summary>
    /// Та сама відповідь, але з тілом, розібраним у об'єкт типу T.
    /// Якщо розібрати не вдалося (сервер повернув не JSON), Data
    /// дорівнює null, а Content і ContentType лишаються доступними —
    /// саме це й дозволяє перевірити формат відповіді.
    /// </summary>
    public class ApiResponse<T> : ApiResponse
    {
        public T Data { get; set; }
    }
}
