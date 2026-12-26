using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class AssignTicketRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "assigneeUserId должен быть больше 0")]
    public int AssigneeUserId { get; set; }
}