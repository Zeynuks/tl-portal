using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PortalApi.Security
{
    internal sealed class BearerOperationFilter : IOperationFilter
    {
        public void Apply( OpenApiOperation operation, OperationFilterContext context )
        {
            IList<object> metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
            IAuthorizeData[] requirements = metadata.OfType<IAuthorizeData>().ToArray();
            if ( metadata.OfType<IAllowAnonymous>().Any() || requirements.Length == 0 )
            {
                return;
            }

            operation.Responses.TryAdd( "401", new OpenApiResponse
            {
                Description = "Access token отсутствует, недействителен или сессия завершена."
            } );
            if ( requirements.Any( requirement => requirement.Policy is not null || requirement.Roles is not null ) )
            {
                operation.Responses.TryAdd( "403", new OpenApiResponse
                {
                    Description = "У текущего аккаунта нет требуемых полномочий."
                } );
            }

            operation.Security.Add( new OpenApiSecurityRequirement
            {
                [ new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                } ] = Array.Empty<string>()
            } );
        }
    }
}