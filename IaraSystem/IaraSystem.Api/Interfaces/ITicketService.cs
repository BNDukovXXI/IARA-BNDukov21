using IaraSystem.Api.Data.Entities;

namespace IaraSystem.Api.Interfaces
{
    public interface ITicketService
    {
        Task<List<Ticket>> GetAllTicketsAsync();
        Task<Ticket?> GetTicketByIdAsync(int id);
        Task<Ticket> PurchaseTicketAsync(Ticket ticket);
        Task<bool> ValidateTicketAsync(int ticketId);
        Task<decimal> CalculateTicketPriceAsync(string ageCategory, int validityDays);
    }
}
