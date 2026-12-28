using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Api.Extensions;
using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Interfaces.iServices;
using SupportTicketSystem.Domain.Constants;

namespace SupportTicketSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET /api/users
        [HttpGet]
        [Authorize(Policy = PermissionNames.UsersRead)]
        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        public IActionResult GetUsers()
        {
            return Ok(_userService.GetUsers());
        }

        // GET /api/users/{id}
        [HttpGet("{id}")]
        [Authorize(Policy = PermissionNames.UsersRead)]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetUserById([FromRoute] Guid id)
        {
            var user = _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // POST /api/users
        [HttpPost]
        [Authorize(Policy = PermissionNames.UsersManage)]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateUser([FromBody] CreateUserDto createUserDto)
        {
            var result = _userService.CreateUser(createUserDto, User.IsInRole(RoleNames.SuperAdmin));

            if (result.Error != UserError.None)
            {
                return ToErrorResult(result.Error);
            }

            return CreatedAtAction(nameof(GetUserById), new { id = result.User!.Id }, result.User);
        }

        // PUT /api/users/{id}/roles
        [HttpPut("{id}/roles")]
        [Authorize(Policy = PermissionNames.RolesManage)]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateUserRoles([FromRoute] Guid id, [FromBody] UpdateUserRolesDto updateUserRolesDto)
        {
            var result = _userService.UpdateUserRoles(
                id, updateUserRolesDto.Roles, User.GetUserId(), User.IsInRole(RoleNames.SuperAdmin));

            if (result.Error != UserError.None)
            {
                return ToErrorResult(result.Error);
            }

            return Ok(result.User);
        }

        private IActionResult ToErrorResult(UserError error)
        {
            return error switch
            {
                UserError.EmailTaken => Conflict("A user with this email already exists."),
                UserError.UnknownRole => BadRequest("Unknown role name."),
                UserError.UserNotFound => NotFound(),
                _ => StatusCode(StatusCodes.Status403Forbidden, "You are not allowed to manage these roles.")
            };
        }
    }
}
