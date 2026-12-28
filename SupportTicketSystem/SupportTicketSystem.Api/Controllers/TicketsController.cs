using Microsoft.AspNetCore.Authorization;
using SupportTicketSystem.Api.Extensions;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces.iServices;
using SupportTicketSystem.Domain.Constants;
using Microsoft.AspNetCore.Http;

namespace SupportTicketSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // POST /api/tickets
        [HttpPost]
        [Authorize(Roles = RoleNames.Customer)]
        [ProducesResponseType(typeof(TicketDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CreateTicket([FromBody] CreateTicketDto createTicketDto)
        {
            // The customer comes from the token, never from the request body.
            var createdTicket = _ticketService.CreateTicket(User.GetUserId(), createTicketDto);

            if (createdTicket == null)
            {
                return BadRequest($"Category '{createTicketDto.CategoryId}' does not exist.");
            }

            return CreatedAtAction(nameof(GetTicketById), new { id = createdTicket.Id }, createdTicket);
        }

        // GET /api/tickets/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetTicketById([FromRoute] Guid id)
        {
            var ticket = _ticketService.GetTicketById(id);
            var userId = User.GetUserId();

            // 404 for someone else's ticket, so its existence is not revealed.
            if (ticket == null ||
                !(User.IsInRole(RoleNames.SuperAdmin) || User.HasClaim(PermissionNames.ClaimType, PermissionNames.TicketsReadAll) || ticket.CustomerId == userId || ticket.AssignedAgentId == userId))
            {
                return NotFound();
            }

            return Ok(ticket);
        }

        // POST /api/tickets/{id}/attachments  (multipart/form-data, field name "file")
        [HttpPost("{id}/attachments")]
        [Authorize(Roles = RoleNames.Customer)]
        [RequestSizeLimit(6 * 1024 * 1024)]
        [ProducesResponseType(typeof(AttachmentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddAttachment([FromRoute] Guid id, IFormFile file)
        {
            using var content = file.OpenReadStream();

            var attachment = _ticketService.AddAttachment(id, User.GetUserId(), file.FileName, file.Length, content);

            if (attachment == null)
            {
                return BadRequest("Use your own ticket, a png, jpg, pdf or txt file up to 5 MB, and at most 5 files.");
            }

            return CreatedAtAction(nameof(GetTicketById), new { id }, attachment);
        }
    }
}
