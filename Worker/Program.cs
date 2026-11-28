using Infrastructure.Extensions;
using Infrastructure.Foundation.Database;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Worker;

HostApplicationBuilder builder = Host.CreateApplicationBuilder( args );
IConfiguration config = builder.Configuration;
string connection = config.GetConnectionString( "DefaultConnection" )
                    ?? throw new InvalidOperationException( "Configure ConnectionStrings:DefaultConnection." );
builder.Services.AddDbContext<TlPortalDbContext>( options => options.UseNpgsql(
    connection, postgres => postgres.SetPostgresVersion( 16, 0 ) ) );
builder.Services.AddS3Storage( config );
builder.Services.AddScoped<Inbox>();
builder.Services.AddScoped<AdvancementEmail>();
builder.Services.AddScoped<OutboxPublisher>();
builder.Services.AddHostedService<OutboxService>();
builder.Services.AddMassTransit( registration =>
{
    registration.AddConsumer<AdvancementConsumer>();
    registration.AddConsumer<DeletionConsumer>();
    registration.UsingRabbitMq( ( context, rabbit ) =>
    {
        rabbit.Host( config[ "RabbitMq:Host" ] ?? "localhost", "/", host =>
        {
            host.Username( config[ "RabbitMq:Username" ] ?? "tlportal" );
            host.Password( config[ "RabbitMq:Password" ]
                           ?? throw new InvalidOperationException( "Configure RabbitMq:Password." ) );
        } );
        rabbit.ReceiveEndpoint( QueueNames.Advancement, endpoint =>
        {
            endpoint.UseMessageRetry( retry => retry.Intervals( TimeSpan.FromSeconds( 5 ),
                TimeSpan.FromSeconds( 15 ), TimeSpan.FromSeconds( 30 ), TimeSpan.FromSeconds( 60 ) ) );
            endpoint.ConfigureConsumer<AdvancementConsumer>( context );
        } );
        rabbit.ReceiveEndpoint( QueueNames.Deletion, endpoint =>
        {
            endpoint.UseMessageRetry( retry => retry.Intervals( TimeSpan.FromSeconds( 5 ),
                TimeSpan.FromSeconds( 15 ), TimeSpan.FromSeconds( 30 ), TimeSpan.FromSeconds( 60 ) ) );
            endpoint.ConfigureConsumer<DeletionConsumer>( context );
        } );
    } );
} );
await builder.Build().RunAsync();

internal static class QueueNames
{
    public const string Advancement = "tlportal-candidate-advancement-email";
    public const string Deletion = "tlportal-delete-stored-object";
}