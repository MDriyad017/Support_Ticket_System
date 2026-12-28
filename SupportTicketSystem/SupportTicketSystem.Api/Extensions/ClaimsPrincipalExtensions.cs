using System.Security.Claims;

namespace SupportTicketSystem.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            return Guid.Parse(user.FindFirstValue("sub")!);
        }
    }
}
