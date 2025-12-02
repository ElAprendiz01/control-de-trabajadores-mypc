using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;

namespace API_Registro_de_empleados_MYPC.Security
{
    public enum OperationType { Create, Update }

    public class HasGlobalPermissionAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        private readonly OperationType _operation;

        public HasGlobalPermissionAttribute(OperationType operation)
        {
            _operation = operation;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new ForbidResult();
                return;
            }

            var permiso = user.Claims.FirstOrDefault(c => c.Type == "permission")?.Value;

            if (string.IsNullOrWhiteSpace(permiso))
            {
                context.Result = new ForbidResult();
                return;
            }

            bool accesoPermitido = permiso switch
            {
                "ADMIN" => true,
                "SUPERVISOR" => _operation == OperationType.Update,
                _ => false
            };

            if (!accesoPermitido)
                context.Result = new ForbidResult();
        }
    }
}