using Microsoft.Extensions.DependencyInjection;

namespace SupportTicketSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Services are registered here as they are added.
            return services;
        }
    }
}
