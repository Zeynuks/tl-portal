using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.RateLimiting;
using PortalApi.Mappings;
using PortalApi.Security;
using Application.CQRSInterfaces;
using Application.Extensions;
using Application.Interfaces;
using Domain.Identity;
using Infrastructure.Extensions;
using Infrastructure.Foundation.Database;
using Infrastructure.Foundation.Database.Seeding;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder( args );

builder.Services.AddInfrastructure( builder.Configuration );
builder.Services.AddApplication();
builder.Services.AddSingleton<AuthMapper>();
builder.Services.AddSingleton<CandidateInvitationMapper>();
builder.Services.AddSingleton<DepartmentMapper>();
builder.Services.AddSingleton<EmployeeMapper>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen( options =>
{
    options.AddSecurityDefinition( "Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    } );
    options.OperationFilter<BearerOperationFilter>();
} );

builder.Services.AddAuthentication( JwtBearerDefaults.AuthenticationScheme ).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>( JwtBearerDefaults.AuthenticationScheme )
    .Configure<JwtSettings>( ( options, jwt ) =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwt.Key,
            ValidAlgorithms = [ SecurityAlgorithms.HmacSha256 ]
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                IIdentityStore store = context.HttpContext.RequestServices.GetRequiredService<IIdentityStore>();
                if ( !Guid.TryParse( context.Principal?.FindFirstValue( JwtRegisteredClaimNames.Sub ), out Guid id ) ||
                     ( await store.FindAccountAsync( id ) )?.Status != UserStatus.Active )
                {
                    context.Fail( "Inactive account." );
                }
            }
        };
    } );

builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();
builder.Services.AddAuthorization( options =>
{
    foreach ( string code in new[] { Permission.ManageCandidateInvitations, Permission.ManageDepartments, Permission.ManageEmployees } )
    {
        options.AddPolicy( code, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.AddRequirements( new PermissionRequirement( code ) );
        } );
    }
} );
builder.Services.AddRateLimiter( options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy( "identity", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes( 1 ) }
    ) );
} );

WebApplication app = builder.Build();
app.UseExceptionHandler( pipeline => pipeline.Run( async context =>
{
    Exception? exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    int status = exception is IdentityWriteConflictException ? StatusCodes.Status409Conflict : StatusCodes.Status500InternalServerError;
    await Results.Problem( statusCode: status ).ExecuteAsync( context );
} ) );

if ( app.Environment.IsDevelopment() )
{
    await using ( AsyncServiceScope scope = app.Services.CreateAsyncScope() )
    {
        await scope.ServiceProvider.GetRequiredService<TlPortalDbContext>().Database.MigrateAsync();
    }

    await DefaultAdminSeeder.SeedAsync( app.Services, builder.Configuration );
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();