using System;
using System.Collections.Generic;
using ApiTests.Clients;
using ApiTests.Models;

namespace ApiTests.Support
{
    /// <summary>
    /// Пам'ять одного сценарію
    /// </summary>
    public class ScenarioState
    {
        /// <summary>авторизація отримали токен - записаои </summary>
        public string Token { get; set; }

        public Booking RequestBooking { get; set; }
        public string RequestJson { get; set; }

        public Booking ReplacementBooking { get; set; }

        /// <summary>
        /// штука для перевірки PATCH
        /// </summary>
        public List<string> PatchedFields { get; private set; }
        public SearchResponse FirstPage { get; set; }

        /// <summary>Ідентифікатор бронювання, з яким працює сценарій.</summary>
        public int? BookingId { get; set; }

        public List<int> CreatedBookingIds { get; private set; }

       
        public ApiResponse LastResponse { get; set; }

        public CreateBookingResponse LastCreateResult { get; set; }

        public Booking LastBooking { get; set; }

        public AuthResponse LastAuthResult { get; set; }

        public List<BookingIdRef> LastIdList { get; set; }

        public SearchResponse LastSearch { get; set; }

        public IsbnBook LastIsbnBook { get; set; }

        public ScenarioState()
        {
            CreatedBookingIds = new List<int>();
            PatchedFields = new List<string>();
        }

        public int RequireBookingId()
        {
            if (!BookingId.HasValue)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: сценарій не має ідентифікатора бронювання. " +
                    "Крок створення або пошуку бронювання не виконався.");
            }

            return BookingId.Value;
        }
        public string RequireToken()
        {
            if (string.IsNullOrEmpty(Token))
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: сценарій не має токена доступу. " +
                    "Крок авторизації не виконався.");
            }

            return Token;
        }

        
        public ApiResponse RequireLastResponse()
        {
            if (LastResponse == null)
            {
                throw new InvalidOperationException(
                    "ПЕРЕДУМОВА НЕ ВИКОНАНА: жодного запиту в сценарії не виконано, " +
                    "перевіряти нічого.");
            }

            return LastResponse;
        }
    }
}
