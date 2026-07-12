using ClinicaVeterinaria.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using ClinicaVeterinaria.Helpers;
namespace ClinicaVeterinaria.Filters
{
    public class RoleAuthorizationAttribute : Attribute, IActionFilter
    {
        private readonly string _role;

        public RoleAuthorizationAttribute(string role)
        {
            _role = role;


        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var empleado = session.GetObject<Empleado>("Empleado");

            if (empleado == null || empleado.Tipo != _role)
            {
                // Si no hay sesión o el tipo no coincide, redirigir al login
                context.Result = new RedirectToActionResult("Index", "Home", null);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
