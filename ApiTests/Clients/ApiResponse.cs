namespace ApiTests.Clients
{
    /// <summary>
    /// Відповідь сервера у вигляді, незалежному від RestSharp.
    ///
    /// Навіщо власний тип, якщо RestSharp уже повертає свій RestResponse:
    /// у ЛР2 правило було «жодного локатора поза Pages». Тут прямий
    /// аналог — жодного типу RestSharp поза папкою Clients. Кроки
    /// працюють із простими полями: код, тіло, тип вмісту. Якщо завтра
    /// бібліотеку замінять, правити доведеться лише шар клієнтів.
    /// </summary>
    public class ApiResponse
    {
        /// <summary>Код стану HTTP, наприклад 200 або 404.</summary>
        public int StatusCode { get; set; }

        /// <summary>Текстовий опис коду, наприклад "OK" чи "Not Found".</summary>
        public string ReasonPhrase { get; set; }

        /// <summary>Тіло відповіді як текст — рівно те, що надіслав сервер.</summary>
        public string Content { get; set; }

        /// <summary>
        /// Значення заголовка Content-Type. Потрібне окремо, бо одна з
        /// перевірок другого завдання стосується саме того, що сервіс
        /// повертає HTML там, де обіцяв JSON.
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>Тривалість запиту в мілісекундах — лише для журналу прогону.</summary>
        public long ElapsedMilliseconds { get; set; }

        /// <summary>Рядок для повідомлень про помилки в тестах.</summary>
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
