using System.Collections.Generic;
using ApiTests.Models;
using ApiTests.Support;
using RestSharp;

namespace ApiTests.Clients
{

    public class BookingApiClient : ApiClientBase
    {
        public BookingApiClient() : base(TestSettings.BookerBaseUrl)
        {
        }

        public ApiResponse Ping()
        {
            return Send(new RestRequest("ping", Method.Get));
        }

        public ApiResponse<AuthResponse> CreateToken(string username, string password)
        {
            var request = new RestRequest("auth", Method.Post);
            request.AddJsonBody(new AuthRequest { Username = username, Password = password });
            return Send<AuthResponse>(request);
        }
        public ApiResponse<List<BookingIdRef>> GetAllBookingIds()
        {
            return Send<List<BookingIdRef>>(new RestRequest("booking", Method.Get));
        }

        
        public ApiResponse<List<BookingIdRef>> FindBookingIds(string firstName, string lastName)
        {
            var request = new RestRequest("booking", Method.Get);
            request.AddQueryParameter("firstname", firstName);
            request.AddQueryParameter("lastname", lastName);
            return Send<List<BookingIdRef>>(request);
        }

        public ApiResponse<Booking> GetBooking(int bookingId)
        {
            return Send<Booking>(new RestRequest("booking/" + bookingId, Method.Get));
        }

        public ApiResponse<CreateBookingResponse> CreateBooking(Booking booking)
        {
            var request = new RestRequest("booking", Method.Post);
            request.AddJsonBody(booking);
            return Send<CreateBookingResponse>(request);
        }

        public ApiResponse<CreateBookingResponse> CreateBookingFromJson(string json)
        {
            var request = new RestRequest("booking", Method.Post);
            request.AddStringBody(json, DataFormat.Json);
            return Send<CreateBookingResponse>(request);
        }

        public ApiResponse<Booking> ReplaceBooking(int bookingId, Booking booking, string token)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Put);
            AddToken(request, token);
            request.AddJsonBody(booking);
            return Send<Booking>(request);
        }

        public ApiResponse<Booking> ReplaceBookingWithoutToken(int bookingId, Booking booking)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Put);
            request.AddJsonBody(booking);
            return Send<Booking>(request);
        }
        public ApiResponse<Booking> UpdateBookingFields(
            int bookingId, Dictionary<string, object> fields, string token)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Patch);
            AddToken(request, token);
            request.AddJsonBody(fields);
            return Send<Booking>(request);
        }

        public ApiResponse DeleteBooking(int bookingId, string token)
        {
            var request = new RestRequest("booking/" + bookingId, Method.Delete);
            AddToken(request, token);
            return Send(request);
        }

        public ApiResponse DeleteBookingWithoutToken(int bookingId)
        {
            return Send(new RestRequest("booking/" + bookingId, Method.Delete));
        }
        private static void AddToken(RestRequest request, string token)
        {
            request.AddHeader("Cookie", "token=" + token);
        }
    }
}
