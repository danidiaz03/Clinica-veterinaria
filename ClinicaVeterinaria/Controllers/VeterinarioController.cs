using ClinicaVeterinaria.Filters;
using ClinicaVeterinaria.Helpers;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVeterinaria.Controllers
{
    [RoleAuthorization("Veterinario")]
    public class VeterinarioController : Controller
    {
        private readonly IRepositorioClientes _dataClientes;
        private readonly IRepositorioMascotas _dataMascotas;
        private readonly IRepositorioCitas _dataCitas;
        private readonly IRepositorioTiposMascota _dataTiposMascota;
        private readonly IRepositorioEmpleados _dataEmpleados;
        private readonly IRepositorioDiagnosticos _dataDiagnosticos;
        private readonly IOpenAIAgent _openAIAgent;
        public VeterinarioController(OpenAIAgent openAIAgent, IRepositorioClientes dataclientes, IRepositorioMascotas dataMascotas, IRepositorioCitas dataCitas, IRepositorioTiposMascota dataTiposMascotas, IRepositorioEmpleados dataEmpleados, IRepositorioDiagnosticos dataDiagnosticos)
        {
            _openAIAgent = openAIAgent;
            _dataClientes = dataclientes;
            _dataMascotas = dataMascotas;
            _dataCitas = dataCitas;
            _dataTiposMascota = dataTiposMascotas;
            _dataEmpleados = dataEmpleados;
            _dataDiagnosticos = dataDiagnosticos;
        }

        public IActionResult Index()
        {
            Empleado e = HttpContext.Session.GetObject<Empleado>("Empleado");
            CitayMascota c = new CitayMascota();
            List<Cita> Citas = this._dataCitas.getCitasHoybyIdEmple(e.IdEmple);
            c.citas = Citas;
            c.mascotas = this._dataMascotas.getAllMascotas();

            return View(c);
        }

        public IActionResult AtenderCita(int id)
        {
            Empleado e = HttpContext.Session.GetObject<Empleado>("Empleado");
            Cita c = this._dataCitas.getCitabyId(id);

            AtenderCitaViewModel a = new AtenderCitaViewModel();
            a.Cita = c;
            a.Atendercita = new AtenderCita();
            a.Atendercita.IdCita = id;
            a.Atendercita.IdEmpleado = e.IdEmple;
            a.Mascotas = this._dataMascotas.getAllMascotas();
            return View(a);
        }

        [HttpPost]
        public async Task<IActionResult> AtenderCita(AtenderCitaViewModel model)
        {

            await this._dataDiagnosticos.AddDiagnostico(model.Atendercita);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult DiagnosticoAsistido()
        {
            return View(new DiagnosticoAsistidoViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> DiagnosticoAsistido(DiagnosticoAsistidoViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.Sintomas))
            {
                model.RespuestaIA = await _openAIAgent.ObtenerDiagnosticoAsync(model.Sintomas);
            }
            return View(model);
        }

        public IActionResult VerCitas()
        {
            Empleado e = HttpContext.Session.GetObject<Empleado>("Empleado");
            List<Cita> citas = this._dataCitas.getCitasbyIdEmple(e.IdEmple);

            var idsMascotas = citas.Select(m => m.IdMascota).Distinct().ToList();
            List<Mascota> mascotas = this._dataMascotas.getMascotasporIdCitas(idsMascotas);
            List<Cliente> clientes = this._dataClientes.getClientes();

            CitasyMascotas c = new CitasyMascotas
            {
                Mascotas = mascotas,
                Citas = citas,
                Clientes = clientes
            };

            return View(c);
        }

        [HttpGet("Veterinario/VerDiagnostico/{IdCita}")]
        public IActionResult VerDiagnostico(int IdCita)
        {
            DiagnosticoViewModel diagnostico = new DiagnosticoViewModel();
            Diagnostico d = this._dataDiagnosticos.GetDiagnosticobyIdCita(IdCita);
            Empleado emple = this._dataEmpleados.getEmplebyId(d.IdEmpleado);

            String nombreEmple = emple.Nombre;
            Cita c = this._dataCitas.getCitabyId(d.IdCita);
            Mascota m = this._dataMascotas.getMascota(c.IdMascota);
            diagnostico.mascota = m;
            diagnostico.Nombre_Emple = nombreEmple;
            diagnostico.diagnostico = d;
            return View(diagnostico);
        }
        
        [HttpGet("Veterinario/VerHistorial/{id}")]
        public IActionResult VerHistorial(int id)
        {
            CitasViewModel c = new CitasViewModel();
            List<Cita> ListaCitas = this._dataCitas.getCitas(id);
            c.citas = ListaCitas;
            c.Mascota = this._dataMascotas.getMascota(id);
            return View(c);
        }



    }

}
