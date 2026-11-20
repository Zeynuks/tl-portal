using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.RateLimiting;
using PortalApi.Documentation;
using PortalApi.Mappings;
using PortalApi.Security;
using PortalApi.Realtime;
using Application.CQRSInterfaces;
using Application.Extensions;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Infrastructure.Extensions;
using Infrastructure.Foundation.Database;
using Infrastructure.Foundation.Database.Seeding;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder( args );

builder.Services.AddInfrastructure( builder.Configuration );
builder.Services.AddApplication();
builder.Services.AddSingleton<AuthMapper>();
builder.Services.AddSingleton<CandidateInvitationMapper>();
builder.Services.AddSingleton<CandidateMapper>();
builder.Services.AddSingleton<DepartmentMapper>();
builder.Services.AddSingleton<EmployeeMapper>();
builder.Services.AddSingleton<VacancyMapper>();
builder.Services.AddSingleton<JobApplicationMapper>();
builder.Services.AddSingleton<ChatMapper>();
builder.Services.AddSingleton<CandidateDocumentMapper>();
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, SessionUserIdProvider>();
builder.Services.AddScoped<ChatNotifications>();
builder.Logging.AddFilter( "Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning );
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen( options =>
{
    options.SwaggerDoc( "v1", new OpenApiInfo
    {
        Title = "TL Portal API",
        Version = "v1",
        Description = "API для работы с вакансиями, кандидатами и процессом найма."
    } );
    options.MapType<FileStreamResult>( () => new OpenApiSchema
    {
        Type = "string",
        Format = "binary"
    } );
    options.AddSecurityDefinition( "Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    } );
    options.OperationFilter<BearerOperationFilter>();
    options.OperationFilter<ApiDocumentationOperationFilter>();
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
            OnMessageReceived = context =>
            {
                if ( context.Request.Path == ChatHub._path &&
                     !context.Request.Headers.ContainsKey( "Authorization" ) &&
                     context.Request.Query.TryGetValue( "access_token",
                         out Microsoft.Extensions.Primitives.StringValues token ) &&
                     token.Count == 1 )
                {
                    context.Token = token[ 0 ];
                }

                return Task.CompletedTask;
            },
            OnTokenValidated = async context =>
            {
                IRefreshSessionRepository refreshSessionRepository =
                    context.HttpContext.RequestServices.GetRequiredService<IRefreshSessionRepository>();
                TimeProvider clock = context.HttpContext.RequestServices.GetRequiredService<TimeProvider>();
                if ( !Guid.TryParse( context.Principal?.FindFirstValue( JwtRegisteredClaimNames.Sub ),
                         out Guid accountId ) ||
                     !Guid.TryParse( context.Principal?.FindFirstValue( JwtRegisteredClaimNames.Sid ),
                         out Guid sessionId ) ||
                     !await refreshSessionRepository.HasActiveSessionAsync(
                         accountId,
                         sessionId,
                         clock.GetUtcNow().UtcDateTime
                     ) )
                {
                    context.Fail( "Inactive session." );
                }
            }
        };
    } );

builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();
builder.Services.AddAuthorization( options =>
{
    foreach ( PermissionName code in Enum.GetValues<PermissionName>() )
    {
        options.AddPolicy( code.ToString(), policy =>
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
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 30,
            Window = TimeSpan.FromMinutes( 1 )
        }
    ) );
} );

WebApplication app = builder.Build();
app.UseExceptionHandler( pipeline => pipeline.Run( async context =>
{
    Exception? exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    int status = exception switch
    {
        WriteConflictException => StatusCodes.Status409Conflict,
        FileStorageException => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status500InternalServerError
    };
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
app.MapHub<ChatHub>( ChatHub._path, options => options.CloseOnAuthenticationExpiration = true );
app.Run();