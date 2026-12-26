using Microsoft.AspNetCore.Mvc;
using backend.Dtos;
using backend.Services;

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
            note = "ЛР8: REST заявок в памяти"
        });
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<TicketResponse>> GetAll()
    {
        var list = _ticketService.GetAll().Select(TicketResponse.FromTicket).ToList();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public ActionResult<TicketResponse> GetById(int id)
    {
        var ticket = _ticketService.GetById(id);
        if (ticket is null)
            return Problem(statusCode: 404, title: "Заявка не найдена");

        return Ok(TicketResponse.FromTicket(ticket));
    }

    [HttpPost]
    public ActionResult<TicketResponse> Create([FromBody] CreateTicketRequest request)
    {
        try
        {
            var created = _ticketService.Create(request);
            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                TicketResponse.FromTicket(created)
            );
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
    public ActionResult<TicketResponse> Assign(int id, [FromBody] AssignTicketRequest request)
    {
        var updated = _ticketService.Assign(id, request.AssigneeUserId);
        if (updated is null)
            return Problem(statusCode: 404, title: "Заявка не найдена");

        return Ok(TicketResponse.FromTicket(updated));
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<TicketResponse> ChangeStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        int? callerUserId = null;
        if (Request.Headers.TryGetValue("X-User-Id", out var headerValue) &&
            int.TryParse(headerValue, out var parsed))
        {
            callerUserId = parsed;
        }

        var (ticket, error) = _ticketService.ChangeStatus(id, request.Status, callerUserId);

        if (error == "NotFound")
            return Problem(statusCode: 404, title: "Заявка не найдена");
        if (error == "InvalidStatus")
            return Problem(statusCode: 400, title: "Недопустимый статус");
        if (error == "Conflict")
            return Problem(statusCode: 409, title: "Действие противоречит состоянию заявки");

        return Ok(TicketResponse.FromTicket(ticket!));
    }
}