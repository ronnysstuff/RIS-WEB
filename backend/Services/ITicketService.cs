using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    string Ping();
    Task<IReadOnlyList<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(int id);
    Task<Ticket> CreateAsync(CreateTicketRequest request, int createdByUserId);
    Task<Ticket?> AssignAsync(int id, int assigneeUserId);
    Task<(Ticket? Ticket, string? ErrorCode)> ChangeStatusAsync(int id, string status, int? callerUserId);
}