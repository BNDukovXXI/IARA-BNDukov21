using IaraSystem.Api.Data;
using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Services
{
    public class TicketService : ITicketService
    {
        private readonly IaraContext _context;

        public TicketService(IaraContext context)
        {
            _context = context;
        }

        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            return await _context.Tickets
                .Include(t => t.Person)
                .OrderByDescending(t => t.PurchaseDate)
                .ToListAsync();
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            return await _context.Tickets
                .Include(t => t.Person)
                .Include(t => t.RecCatches)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Ticket> PurchaseTicketAsync(Ticket ticket)
        {
            // Автоматично изчисляване на цена
            var validityDays = (ticket.ValidTo - ticket.ValidFrom).Days;
            ticket.Price = await CalculateTicketPriceAsync(ticket.AgeCategory, validityDays);
            ticket.PurchaseDate = DateTime.Now;

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return ticket;
        }

        public async Task<bool> ValidateTicketAsync(int ticketId)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return false;

            var now = DateTime.Now;
            return ticket.ValidFrom <= now && ticket.ValidTo >= now;
        }

        public async Task<decimal> CalculateTicketPriceAsync(string ageCategory, int validityDays)
        {
            // Базова цена според възрастова категория
            decimal basePrice = ageCategory switch
            {
                "Disabled" => 0m, // Безплатно за инвалиди
                "Under14" => 5m,  // Намалена цена за деца
                "Elderly" => 10m, // Намалена цена за пенсионери
                "Adult" => 20m,   // Пълна цена за възрастни
                _ => 20m
            };

            // Множител според срока на валидност
            decimal multiplier = validityDays switch
            {
                <= 1 => 1m,      // Дневен билет
                <= 7 => 5m,      // Седмичен билет
                <= 30 => 15m,    // Месечен билет
                <= 365 => 100m,  // Годишен билет
                _ => 100m
            };

            return await Task.FromResult(basePrice * multiplier);
        }
    }
}
