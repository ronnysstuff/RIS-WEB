using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public string Ping() => "TicketService на EF Core + PostgreSQL (ЛР10)";

    public async Task<IReadOnlyList<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket> CreateAsync(CreateTicketRequest request, int createdByUserId)
    {
        var nextId = (await _context.Tickets.MaxAsync(t => (int?)t.Id) ?? 0) + 1;

        var ticket = new Ticket
        {
            Number = $"CF-2026-{nextId:D4}",
            Title = request.Title.Trim(),
            SiteId = request.SiteId,
            Description = request.Description.Trim(),
            Status = "New",
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<Ticket?> AssignAsync(int id, int assigneeUserId)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return null;

        ticket.AssigneeUserId = assigneeUserId;
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<(Ticket? Ticket, string? ErrorCode)> ChangeStatusAsync(
        int id, string status, int? callerUserId)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return (null, "NotFound");

        var allowed = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (!allowed.Contains(status)) return (ticket, "InvalidStatus");

        if (status == "InProgress")
        {
            if (ticket.AssigneeUserId is null) return (ticket, "Conflict");
            if (callerUserId is not null && callerUserId != ticket.AssigneeUserId)
                return (ticket, "Conflict");
        }

        ticket.Status = status;
        await _context.SaveChangesAsync();
        return (ticket, null);
    }
}