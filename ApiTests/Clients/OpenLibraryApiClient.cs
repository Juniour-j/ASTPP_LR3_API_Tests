using ApiTests.Models;
using ApiTests.Support;
using RestSharp;

namespace ApiTests.Clients
{
    public class OpenLibraryApiClient : ApiClientBase
    {
        public OpenLibraryApiClient() : base(TestSettings.OpenLibraryBaseUrl)
        {
        }
        public ApiResponse<SearchResponse> SearchByTitle(string title, string limit, string offset)
        {
            var request = new RestRequest("search.json", Method.Get);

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

        public ApiResponse<SearchResponse> SearchByTitle(string title)
        {
            return SearchByTitle(title, null, null);
        }
        public ApiResponse<IsbnBook> GetBookByIsbn(string isbn)
        {
            return Send<IsbnBook>(new RestRequest("isbn/" + isbn + ".json", Method.Get));
        }
    }
}
