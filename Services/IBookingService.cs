using HotelBookingApi.DTOs.Bookings;

namespace HotelBookingApi.Services
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBooking(int userId, CreateBookingDto dto);
        Task<BookingResponseDto> ConfirmBooking(int bookingId);
        Task<BookingResponseDto> RejectBooking(int bookingId);
        Task<BookingResponseDto> CancelBooking(int bookingId, int userId);
    }
}
