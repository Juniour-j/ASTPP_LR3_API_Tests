using System;
using ApiTests.Support;
using RestSharp;

namespace ApiTests.Clients
{
    public abstract class ApiClientBase : IDisposable
    {
        private readonly RestClient _client;
        protected string BaseUrl { get; private set; }

        protected ApiClientBase(string baseUrl)
        {
            BaseUrl = baseUrl;

            var options = new RestClientOptions(baseUrl)
            {
                
                ThrowOnAnyError = false,

                Timeout = TestSettings.RequestTimeout
            };

            _client = new RestClient(options);
        }

        /// <summary>
        /// Виконати запит, тіло не потрібне
        /// (ping, видалення).
        /// </summary>
        protected ApiResponse Send(RestRequest request)
        {
            return Send<object>(request);
        }

        protected ApiResponse<T> Send<T>(RestRequest request)
        {
           //No im not a teapot xd
            request.AddOrUpdateHeader("Accept", "application/json");

            var response = _client.Execute<T>(request);

            EnsureServerAnswered(request, response);

            return new ApiResponse<T>
            {
                StatusCode = (int)response.StatusCode,
                ReasonPhrase = response.StatusDescription,
                Content = response.Content,
                ContentType = response.ContentType,
                Data = response.Data
            };
        }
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
