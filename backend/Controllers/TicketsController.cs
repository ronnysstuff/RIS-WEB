using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("ping")]
    [AllowAnonymous]
    public IActionResult Ping()
    {
        return Ok(new { message = _ticketService.Ping(), note = "ЛР11: JWT и роли" });
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketResponse>>> GetAll()
    {
        var list = await _ticketService.GetAllAsync();

        if (User.IsInRole("Электромонтёр"))
        {
            var userId = CurrentUserId;
            list = list.Where(t => t.AssigneeUserId == userId).ToList();
        }

        return Ok(list.Select(TicketResponse.FromTicket).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> GetById(int id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);
        if (ticket is null)
            return Problem(statusCode: 404, title: "Заявка не найдена");

        if (User.IsInRole("Электромонтёр") && ticket.AssigneeUserId != CurrentUserId)
            return Problem(statusCode: 403, title: "Нет доступа к чужой заявке");

        return Ok(TicketResponse.FromTicket(ticket));
    }

    [HttpPost]
    [Authorize(Roles = "Диспетчер")]
    public async Task<ActionResult<TicketResponse>> Create([FromBody] CreateTicketRequest request)
    {
        try
        {
            var created = await _ticketService.CreateAsync(request, CurrentUserId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, TicketResponse.FromTicket(created));
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "CreateTicket validation/FK failed; siteId={SiteId}", request.SiteId);
            return Problem(statusCode: 400, title: "Проверьте поля запроса (например, siteId)");
        }
        catch (Exception ex)
        {
            _logger.LogError("CreateTicket failed; siteId={SiteId}; error={ErrorType}", request.SiteId, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось обработать запрос");
        }
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Диспетчер")]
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
    [Authorize(Roles = "Электромонтёр")]
    public async Task<ActionResult<TicketResponse>> ChangeStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var (ticket, error) = await _ticketService.ChangeStatusAsync(id, request.Status, CurrentUserId);

        if (error == "NotFound")
            return Problem(statusCode: 404, title: "Заявка не найдена");
        if (error == "InvalidStatus")
            return Problem(statusCode: 400, title: "Недопустимый статус");
        if (error == "Forbidden")
            return Problem(statusCode: 403, title: "Нельзя менять чужую заявку");
        if (error == "Conflict")
            return Problem(statusCode: 409, title: "Действие противоречит состоянию заявки");

        return Ok(TicketResponse.FromTicket(ticket!));
    }
}