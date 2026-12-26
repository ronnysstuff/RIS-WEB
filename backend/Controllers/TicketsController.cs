using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new
        {
            message = _ticketService.Ping(),
            note = "ЛР10: EF Core + PostgreSQL"
        });
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketResponse>>> GetAll()
    {
        var list = await _ticketService.GetAllAsync();
        return Ok(list.Select(TicketResponse.FromTicket).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> GetById(int id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);
        if (ticket is null)
            return Problem(statusCode: 404, title: "Заявка не найдена");

        return Ok(TicketResponse.FromTicket(ticket));
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> Create([FromBody] CreateTicketRequest request)
    {
        var createdBy = 1;
        if (Request.Headers.TryGetValue("X-User-Id", out var headerVal) &&
            int.TryParse(headerVal, out var parsedUser))
        {
            createdBy = parsedUser;
        }

        try
        {
            var created = await _ticketService.CreateAsync(request, createdBy);
            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                TicketResponse.FromTicket(created)
            );
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "CreateTicket validation/FK failed; siteId={SiteId}", request.SiteId);
            return Problem(statusCode: 400, title: "Проверьте поля запроса (например, siteId)");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "CreateTicket failed; siteId={SiteId}; error={ErrorType}",
                request.SiteId,
                ex.GetType().Name
            );
            return Problem(statusCode: 500, title: "Не удалось обработать запрос");
        }
    }

    [HttpPatch("{id:int}/assignee")]
    public async Task<ActionResult<TicketResponse>> Assign(int id, [FromBody] AssignTicketRequest request)
    {
        try
        {
            var updated = await _ticketService.AssignAsync(id, request.AssigneeUserId);
            if (updated is null)
                return Problem(statusCode: 404, title: "Заявка не найдена");

            return Ok(TicketResponse.FromTicket(updated));
        }
        catch (DbUpdateException)
        {
            return Problem(statusCode: 400, title: "Проверьте assigneeUserId");
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketResponse>> ChangeStatus(
        int id, [FromBody] UpdateStatusRequest request)
    {
        int? callerUserId = null;
        if (Request.Headers.TryGetValue("X-User-Id", out var headerValue) &&
            int.TryParse(headerValue, out var parsed))
        {
            callerUserId = parsed;
        }

        var (ticket, error) = await _ticketService.ChangeStatusAsync(id, request.Status, callerUserId);

        if (error == "NotFound")
            return Problem(statusCode: 404, title: "Заявка не найдена");
        if (error == "InvalidStatus")
            return Problem(statusCode: 400, title: "Недопустимый статус");
        if (error == "Conflict")
            return Problem(statusCode: 409, title: "Действие противоречит состоянию заявки");

        return Ok(TicketResponse.FromTicket(ticket!));
    }
}