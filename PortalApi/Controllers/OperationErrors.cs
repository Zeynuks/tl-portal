using Application.CQRSInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace PortalApi.Controllers
{
    internal static class OperationErrors
    {
        public static ObjectResult ToProblem( this ControllerBase controller, OperationError error )
        {
            return error switch
            {
                OperationError.Invalid => controller.Problem( statusCode: 400, title: "Некорректные данные запроса." ),
                OperationError.Unauthorized => controller.Problem( statusCode: 401,
                    title: "Неверные данные для входа или сессия истекла." ),
                OperationError.Forbidden => controller.Problem( statusCode: 403 ),
                OperationError.NotFound => controller.Problem( statusCode: 404 ),
                OperationError.Conflict => controller.Problem( statusCode: 409 ),
                OperationError.RateLimited => controller.Problem( statusCode: 429 ),
                OperationError.Unavailable => controller.Problem( statusCode: 503,
                    title: "Не удалось отправить письмо." ),
                _ => throw new ArgumentOutOfRangeException( nameof( error ) )
            };
        }
    }
}