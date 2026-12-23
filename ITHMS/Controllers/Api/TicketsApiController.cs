using System.Security.Claims;
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Api;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ITHMS.Controllers.Api;

[ApiController]
[Route("api/tickets")]
[Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme, Roles = nameof(UserRole.Employee))]
public class TicketsApiController : ControllerBase
{
    private readonly HelpdeskDbContext _context;
    private readonly IMemoryCache _cache;

    public TicketsApiController(HelpdeskDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET api/tickets?search=network
    [HttpGet]
    public async Task<IActionResult> Search(string? search)
    {
        int userId = CurrentUserId;
        var query = _context.Tickets.AsNoTracking().Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();
            bool isStatus = Enum.TryParse<TicketStatus>(term, true, out var status)
                && Enum.IsDefined(status);
            query = query.Where(t => t.Title.Contains(term) ||
                t.Description.Contains(term) || t.Category.Contains(term) ||
                (isStatus && t.Status == status));
        }

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return Ok(tickets);
    }

    // GET api/tickets/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTicket(int id)
    {
        int userId = CurrentUserId;
        var ticket = await _context.Tickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.TicketId == id && t.UserId == userId);
        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        return Ok(ticket);
    }

    // POST api/tickets
    [HttpPost]
    public async Task<IActionResult> Create(TicketRequest request)
    {
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Category = request.Category,
            Priority = request.Priority!.Value,
            Status = TicketStatus.Open,
            CreatedAt = DateTimeOffset.UtcNow,
            UserId = CurrentUserId
        };

        _context.Tickets.Add(ticket);
        try
        {
            await _context.SaveChangesAsync();
            _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);
            return CreatedAtAction(nameof(GetTicket), new { id = ticket.TicketId }, ticket);
        }
        catch (DbUpdateException)
        {
            return Problem("Unable to create the ticket. Please try again.", statusCode: 500);
        }
    }

    // PUT api/tickets/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TicketRequest request)
    {
        int userId = CurrentUserId;
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.TicketId == id && t.UserId == userId);
        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });
        if (ticket.Status != TicketStatus.Open)
            return Conflict(new { message = "Only open tickets can be edited." });

        ticket.Title = request.Title.Trim();
        ticket.Description = request.Description.Trim();
        ticket.Category = request.Category;
        ticket.Priority = request.Priority!.Value;

        try
        {
            await _context.SaveChangesAsync();
            _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);
            return Ok(ticket);
        }
        catch (DbUpdateException)
        {
            return Problem("Unable to update the ticket. Please try again.", statusCode: 500);
        }
    }

    // DELETE api/tickets/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int userId = CurrentUserId;
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.TicketId == id && t.UserId == userId);
        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });
        if (ticket.Status != TicketStatus.Open)
            return Conflict(new { message = "Only open tickets can be deleted." });

        _context.Tickets.Remove(ticket);
        try
        {
            await _context.SaveChangesAsync();
            _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Problem("Unable to delete the ticket. Please try again.", statusCode: 500);
        }
    }
}
