using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly object _lock = new();
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public string Ping() => "TicketService готов (ЛР8: REST in-memory)";

    public IReadOnlyList<Ticket> GetAll()
    {
        lock (_lock)
        {
            return _tickets.ToList();
        }
    }

    public Ticket? GetById(int id)
    {
        lock (_lock)
        {
            return _tickets.FirstOrDefault(t => t.Id == id);
        }
    }

    public Ticket Create(CreateTicketRequest request)
    {
        lock (_lock)
        {
            var id = _nextId++;
            var ticket = new Ticket
            {
                Id = id,
                Number = $"CF-2026-{id:D4}",
                Title = request.Title.Trim(),
                SiteId = request.SiteId,
                Description = request.Description.Trim(),
                Status = "New",
                AssigneeUserId = null
            };
            _tickets.Add(ticket);
            return ticket;
        }
    }

    public Ticket? Assign(int id, int assigneeUserId)
    {
        lock (_lock)
        {
            var ticket = _tickets.FirstOrDefault(t => t.Id == id);
            if (ticket is null) return null;

            ticket.AssigneeUserId = assigneeUserId;
            return ticket;
        }
    }

    public (Ticket? Ticket, string? ErrorCode) ChangeStatus(int id, string status, int? callerUserId)
    {
        lock (_lock)
        {
            var ticket = _tickets.FirstOrDefault(t => t.Id == id);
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
            return (ticket, null);
        }
    }
}