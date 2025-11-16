using Core.Security.JWT;
using Core.Security.OtpAuthenticator;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Security;

public static class SecurityServiceRegistration
{
    public static IServiceCollection AddSecurityServices(this IServiceCollection services)
    {
        services.AddScoped<ITokenHelper, JwtHelper>();
        services.AddScoped<IOtpAuthenticatorHelper, IOtpAuthenticatorHelper>();

        return services;
    }
}
