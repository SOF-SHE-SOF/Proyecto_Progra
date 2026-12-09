using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProyectoProgra.Filtros
{
    // Se coloca encima de un controlador o de una acción: si nadie ha iniciado sesión, regresa al login
    public class ValidarSesion : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string? usuario = context.HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
                context.Result = new RedirectToActionResult("Login", "Usuario", null);
        }
    }
}
