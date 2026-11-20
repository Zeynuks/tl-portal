using Application.UseCases.Chats.Commands.SendChatMessageWithAttachments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.OpenApi.Models;
using PortalApi.Controllers;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PortalApi.Documentation
{
    internal sealed class ApiDocumentationOperationFilter : IOperationFilter
    {
        private static readonly IReadOnlyDictionary<string, string> _parameterDescriptions =
            new Dictionary<string, string>
            {
                [ "id" ] = "Идентификатор ресурса.",
                [ "candidateId" ] = "Идентификатор кандидата.",
                [ "vacancyId" ] = "Идентификатор вакансии.",
                [ "stageId" ] = "Идентификатор этапа воронки.",
                [ "departmentId" ] = "Идентификатор подразделения.",
                [ "employeeId" ] = "Идентификатор профиля сотрудника.",
                [ "recruiterEmployeeId" ] = "Идентификатор профиля назначенного рекрутера.",
                [ "applicationId" ] = "Идентификатор отклика.",
                [ "fileId" ] = "Идентификатор сохранённого файла.",
                [ "messageId" ] = "Идентификатор сообщения чата.",
                [ "beforeMessageId" ] = "Вернуть сообщения, отправленные до указанного сообщения.",
                [ "email" ] = "Полный email кандидата. Регистр не учитывается.",
                [ "search" ] = "Подстрока названия вакансии.",
                [ "status" ] = "Статус вакансии: Draft, Open, Paused или Closed.",
                [ "activeOnly" ] = "При true возвращаются только отклики без финального решения.",
                [ "offset" ] = "Число пропускаемых записей, от нуля.",
                [ "limit" ] = "Размер страницы, от 1 до 100.",
                [ "roleCode" ] = "Код роли: Admin, Recruiter, Mentor или Candidate.",
                [ "permissionCode" ] = "Код разрешения из GET /api/roles."
            };

        public void Apply( OpenApiOperation operation, OperationFilterContext context )
        {
            DocumentParameters( operation, context.ApiDescription.RelativePath ?? string.Empty );
            DocumentRequestBody( operation );

            IList<object> metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
            if ( metadata.OfType<EnableRateLimitingAttribute>().Any() )
            {
                operation.Responses.TryAdd( "429", new OpenApiResponse() );
            }

            if ( operation.Responses.TryGetValue( "400", out OpenApiResponse? badRequest ) &&
                 badRequest.Content.TryGetValue( "application/problem+json", out OpenApiMediaType? problem ) &&
                 problem.Schema is { } schema )
            {
                problem.Schema = new OpenApiSchema
                {
                    AnyOf =
                    [
                        schema,
                        context.SchemaGenerator.GenerateSchema(
                            typeof( ValidationProblemDetails ),
                            context.SchemaRepository
                        )
                    ]
                };
            }

            foreach ( ( string code, OpenApiResponse response ) in operation.Responses )
            {
                response.Description = DescribeResponse( code, response );
            }

            if ( metadata.OfType<RequestSizeLimitAttribute>().Any() &&
                 operation.Responses.TryGetValue( "400", out OpenApiResponse? invalidUpload ) )
            {
                invalidUpload.Description =
                    "Некорректные данные формы, неподдерживаемый файл или превышение лимита загрузки.";
            }

            if ( context.MethodInfo.DeclaringType == typeof( AuthController ) )
            {
                DocumentSessionCookie( operation, context.MethodInfo.Name );
            }
        }

        private static void DocumentParameters( OpenApiOperation operation, string relativePath )
        {
            HashSet<string> routeParameters = RoutePatternFactory.Parse( relativePath )
                .Parameters
                .Select( parameter => parameter.Name )
                .ToHashSet( StringComparer.OrdinalIgnoreCase );
            operation.Parameters = operation.Parameters
                .Where( parameter =>
                    parameter.In != ParameterLocation.Path || routeParameters.Contains( parameter.Name ) )
                .ToList();

            foreach ( OpenApiParameter parameter in operation.Parameters )
            {
                if ( _parameterDescriptions.TryGetValue( parameter.Name, out string? description ) )
                {
                    parameter.Description ??= description;
                }

                switch ( parameter.Name )
                {
                    case "offset":
                        parameter.Schema.Minimum = 0;
                        break;
                    case "limit":
                        parameter.Schema.Minimum = 1;
                        parameter.Schema.Maximum = 100;
                        break;
                }
            }
        }

        private static void DocumentRequestBody( OpenApiOperation operation )
        {
            if ( operation.RequestBody is not { } body )
            {
                return;
            }

            body.Required = true;
            if ( body.Content.TryGetValue( "multipart/form-data", out OpenApiMediaType? mediaType ) &&
                 mediaType.Schema is { } schema &&
                 schema.Properties.TryGetValue(
                     nameof( SendChatMessageWithAttachmentsForm.Files ),
                     out OpenApiSchema? files
                 ) )
            {
                schema.Required.Add( nameof( SendChatMessageWithAttachmentsForm.Files ) );
                files.MinItems = 1;
                files.MaxItems = SendChatMessageWithAttachmentsCommand.MaxFiles;
            }
        }

        private static string DescribeResponse( string code, OpenApiResponse response )
        {
            return code switch
            {
                "200" => "Запрос выполнен.",
                "201" => "Ресурс создан.",
                "204" => "Операция выполнена. Тело ответа отсутствует.",
                "400" => "Запрос не прошёл проверку входных данных или правил операции.",
                "401" when response.Content.Count > 0 => "Не удалось подтвердить данные для входа или refresh-сессию.",
                "403" when response.Content.Count > 0 => "Операция запрещена.",
                "404" => "Ресурс не найден или недоступен текущему аккаунту.",
                "409" => "Операция конфликтует с текущим состоянием ресурса или изменением другого запроса.",
                "415" => "Формат тела запроса не поддерживается.",
                "429" when response.Content.Count > 0 =>
                    "Превышен лимит запросов или не истёк интервал до повторной отправки.",
                "429" => "Превышен лимит запросов.",
                "503" when response.Content.ContainsKey( "application/json" ) =>
                    "Приглашение сохранено, но письмо не отправлено. В ответе указан ID приглашения.",
                "503" => "Хранилище файлов временно недоступно.",
                _ => response.Description
            };
        }

        private static void DocumentSessionCookie( OpenApiOperation operation, string action )
        {
            bool logout = action == nameof( AuthController.Logout );
            if ( action != nameof( AuthController.Login ) )
            {
                operation.Parameters.Add( new OpenApiParameter
                {
                    Name = AuthController.RefreshCookieName,
                    In = ParameterLocation.Cookie,
                    Required = !logout,
                    Description = "Refresh token из HttpOnly-cookie, установленной при входе.",
                    Schema = new OpenApiSchema
                    {
                        Type = "string"
                    }
                } );
            }

            operation.Responses[ logout ? "204" : "200" ].Headers[ "Set-Cookie" ] = new OpenApiHeader
            {
                Description = logout
                    ? "Удаляет refresh-cookie."
                    : "Устанавливает новую HttpOnly-cookie с refresh token.",
                Schema = new OpenApiSchema
                {
                    Type = "string"
                }
            };
        }
    }
}