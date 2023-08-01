using Hkn.Application.Common;
using Hkn.Domain;
using Hkn.Domain.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System.Net.Mail;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Hkn.Presentation.WebApi.AuthHandlers;

public class DemoAuthHandler : AuthenticationHandler<DemoAuthOptions>
{
    private readonly DemoAuthOptions _options;
    private readonly IHokenDbContext _context;

    public DemoAuthHandler(
        IOptionsMonitor<DemoAuthOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IHokenDbContext context) : base(options, logger, encoder, clock)
    {
        _options = options.CurrentValue;
        _context = context;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if(Request.Query.Any(x => x.Key == "access_token"))
        {
            StringValues access_token = Request.Query.Where(x => x.Key == "access_token").Single().Value;
            if (MailAddress.TryCreate(access_token, out MailAddress? mail))
            {
                UserEntity? user = await _context.Set<UserEntity>()
                    .Where(x => x.Email == mail.Address)
                    .SingleOrDefaultAsync();

                if (user is not null)
                {
                    List<Claim> claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Email, user.Email.ToString()),
                        new Claim(ClaimTypes.GivenName, user.Prenom.ToString()),
                        new Claim(ClaimTypes.Surname, user.Nom.ToString())
                    };

                    ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims,
                            nameof(DemoAuthHandler));

                    AuthenticationTicket ticket = new AuthenticationTicket(
                    new ClaimsPrincipal(claimsIdentity), this.Scheme.Name);

                    return AuthenticateResult.Success(ticket);
                }
            }

            return AuthenticateResult.Fail("Token is invalid.");
        }

        if (Request.Headers.TryGetValue("Authorization", out StringValues values))
        {
            foreach (string? token in values)
            {
                if(MailAddress.TryCreate(token?.Replace("Bearer ", string.Empty), out MailAddress? mail))
                {
                    UserEntity? user = await _context.Set<UserEntity>()
                        .Where(x => x.Email == mail.Address)
                        .SingleOrDefaultAsync();

                    if (user is not null)
                    {
                        List<Claim> claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Email, user.Email.ToString()),
                            new Claim(ClaimTypes.GivenName, user.Prenom.ToString()),
                            new Claim(ClaimTypes.Surname, user.Nom.ToString())
                        };

                        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims,
                                nameof(DemoAuthHandler));

                        AuthenticationTicket ticket = new AuthenticationTicket(
                        new ClaimsPrincipal(claimsIdentity), this.Scheme.Name);

                        return AuthenticateResult.Success(ticket);
                    }
                }
            }

            return AuthenticateResult.Fail("Token is invalid.");
        }

        return AuthenticateResult.NoResult();
    }
}
