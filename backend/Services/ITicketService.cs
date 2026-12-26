using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    string Ping();
    IReadOnlyList<Ticket> GetAll();
    Ticket? GetById(int id);
    Ticket Create(CreateTicketRequest request);
    Ticket? Assign(int id, int assigneeUserId);
    (Ticket? Ticket, string? ErrorCode) ChangeStatus(int id, string status, int? callerUserId);
}