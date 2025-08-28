using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTicketAPI.Data;
using SupportTicketAPI.DTOs;
using SupportTicketAPI.Models;
using System.Security.Claims;

namespace SupportTicketAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TicketController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Helper: Get current user ID from JWT
    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    private string GetUserRole() => User.FindFirstValue(ClaimTypes.Role) ?? "Customer";

    // 1. Create Ticket (Customer Only)
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CreateTicket(TicketCreateDto dto)
    {
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            CustomerId = GetUserId()
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return Ok(ticket);
    }

    // 2. Get All Tickets (Admin can see all, Agent sees assigned, Customer sees own)
    [HttpGet]
    public async Task<IActionResult> GetTickets()
    {
        var role = GetUserRole();
        var userId = GetUserId();

        IQueryable<Ticket> query = _context.Tickets
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent);

        if (role == "Customer")
            query = query.Where(t => t.CustomerId == userId);
        else if (role == "Agent")
            query = query.Where(t => t.AssignedAgentId == userId);

        var tickets = await query.ToListAsync();
        return Ok(tickets);
    }

    // 3. Update Ticket Status / Assign Agent (Agent/Admin only)
    [HttpPut("{id}")]
    [Authorize(Roles = "Agent,Admin")]
    public async Task<IActionResult> UpdateTicket(int id, TicketUpdateDto dto)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        if (!string.IsNullOrEmpty(dto.Status))
            ticket.Status = dto.Status;

        if (dto.AssignedAgentId.HasValue)
            ticket.AssignedAgentId = dto.AssignedAgentId;

        await _context.SaveChangesAsync();
        return Ok(ticket);
    }

    // 4. Delete Ticket (Admin only)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return Ok("Ticket deleted successfully");
    }
}
