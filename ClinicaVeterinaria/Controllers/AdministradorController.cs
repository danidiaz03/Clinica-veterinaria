using ClinicaVeterinaria.Filters;
using ClinicaVeterinaria.Helpers;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Repositorios;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVeterinaria.Controllers
{
    [RoleAuthorization("Administrador")]
    public class AdministradorController : Controller
    {

        private readonly IRepositorioEmpleados _dataEmpleados;
        private readonly IRepositorioTipos _dataTipos;

        public AdministradorController(IRepositorioEmpleados dataEmpleados, IRepositorioTipos dataTipos)
        {
            _dataEmpleados = dataEmpleados;
            _dataTipos = dataTipos;
        }

        public IActionResult Index()
        {
            Empleado e = HttpContext.Session.GetObject<Empleado>("Empleado");
            ViewBag.Empleado = e.Nombre;

            List<Empleado> list = this._dataEmpleados
            .GetEmpleados()
            .Where(emp => emp.IdEmple != e.IdEmple)
            .ToList();

            return View(list);
        }

        public IActionResult AddEmpleado()
        {
            List<TipoEmple> l = this._dataTipos.getTipos();
            RegistroViewModel model = new RegistroViewModel
            {
                tipos = l,
                registrar = new RegistroEmpleado()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddEmpleado(RegistroViewModel r)
        {

            if (!ModelState.IsValid || this._dataEmpleados.isDNIUsed(r.registrar.DNI) || this._dataEmpleados.isTlfnUsed(r.registrar.telefono) || this._dataEmpleados.isCorreoUsed(r.registrar.Correo))
            {
                List<TipoEmple> l = this._dataTipos.getTipos();
                r.tipos = l;
                if (this._dataEmpleados.isDNIUsed(r.registrar.DNI))
                    TempData["ErrorDNI"] = "DNI ya en uso";

                if (this._dataEmpleados.isTlfnUsed(r.registrar.telefono))
                    TempData["ErrorTFNO"] = "Teléfono ya en uso";

                if (this._dataEmpleados.isCorreoUsed(r.registrar.Correo))
                    TempData["ErrorCorreo"] = "Correo ya en uso";

                return View("AddEmpleado",r);
            }
            else
            {
                await this._dataEmpleados.addUser(r.registrar);
                return RedirectToAction("Index");
            }
        }


        public IActionResult Editar(int id)
        {
            Empleado e = this._dataEmpleados.getEmplebyId(id);
            List<TipoEmple> l = this._dataTipos.getTipos();

            EmpleViewModel em = new EmpleViewModel
            {
                IdEmple = e.IdEmple,
                Nombre = e.Nombre,
                telefono = e.telefono,
                DNI = e.DNI,
                Correo = e.Correo,
                Tipo = e.Tipo
            };

            EditEmple ed = new EditEmple();
            ed.tipos = l;
            ed.Empleado = em;

            return View(ed);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(EditEmple e)
        {
            if (!ModelState.IsValid)
            {
                e.tipos = this._dataTipos.getTipos();
                return View(e);
            }
            await this._dataEmpleados.UpdateEmple(e.Empleado);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Eliminar(int id)
        {

            await this._dataEmpleados.DeleteEmple(id);

            return RedirectToAction("Index");


        }
    }
}
