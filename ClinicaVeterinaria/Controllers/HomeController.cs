using System.Diagnostics;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Helpers;
using Microsoft.AspNetCore.Mvc;


namespace ClinicaVeterinaria.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepositorioTipos _dataTipos;
        private readonly IRepositorioEmpleados _dataEmpleados;

        public HomeController(IRepositorioTipos dataTipos, IRepositorioEmpleados dataEmpleados)
        {
            _dataTipos = dataTipos;
            _dataEmpleados = dataEmpleados;
        }   

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult FastLogin()
        {

            Empleado e = HttpContext.Session.GetObject<Empleado>("Empleado");

            if (e != null)
            {
                if (e.Tipo == "Recepcionista")
                {
                    return RedirectToAction("Index", "Recepcionista");
                }
                else if (e.Tipo == "Veterinario")
                {
                    return RedirectToAction("Index", "Veterinario");
                } else if (e.Tipo == "Administrador")
                {
                    return RedirectToAction("Index", "Administrador");
                }
            }
           TempData["ErrorMessage"] = "Debe iniciar sesi�n primero.";
            return RedirectToAction("Index"); 
        }
        [HttpPost]
        public IActionResult Index(LoginViewModel l)
        {
            if (!ModelState.IsValid || !this._dataEmpleados.isDNIUsed(l.DNI))
            {
                if(!this._dataEmpleados.isDNIUsed(l.DNI))
                    TempData["Error"] = "DNI no encontrado";
                return View(l);
            }
            else
            {
                Empleado e = this._dataEmpleados.LogInUser(l);
                if (e != null)
                {
                    HttpContext.Session.SetObject("Empleado", e);
                    if(e.Tipo=="Recepcionista")
                        return RedirectToAction("Index","Recepcionista");
                    else if (e.Tipo == "Veterinario")
                    {
                        return RedirectToAction("Index", "Veterinario");
                    }else if (e.Tipo == "Administrador")
                    {
                        return RedirectToAction("Index", "Administrador");
                    }
                }
                else {
                    TempData["ErrorMessage"] = "Credenciales incorrectas";
                    
                }
                
            }
            return View("Index");

        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
