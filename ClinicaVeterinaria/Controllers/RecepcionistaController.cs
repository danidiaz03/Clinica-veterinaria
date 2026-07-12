using ClinicaVeterinaria.Filters;
using ClinicaVeterinaria.Helpers;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Repositorios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace ClinicaVeterinaria.Controllers
{
    [RoleAuthorization("Recepcionista")]
    public class RecepcionistaController : Controller
    {
        private readonly IRepositorioClientes _dataClientes;
        private readonly IRepositorioMascotas _dataMascotas;
        private readonly IRepositorioCitas _dataCitas;
        private readonly IRepositorioTiposMascota _dataTiposMascota;
        private readonly IRepositorioEmpleados _dataEmpleados;
        private readonly IRepositorioDiagnosticos _dataDiagnosticos;
        public RecepcionistaController(IRepositorioClientes dataclientes, IRepositorioMascotas dataMascotas, IRepositorioCitas dataCitas, IRepositorioTiposMascota dataTiposMascotas, IRepositorioEmpleados dataEmpleados, IRepositorioDiagnosticos dataDiagnosticos)
        {
            _dataClientes = dataclientes;
            _dataMascotas = dataMascotas;
            _dataCitas = dataCitas;
            _dataTiposMascota = dataTiposMascotas;
            _dataEmpleados = dataEmpleados;
            _dataDiagnosticos = dataDiagnosticos;
            _dataDiagnosticos = dataDiagnosticos;
        }
        public IActionResult Index()
        {
            var totalClientes = _dataClientes.GetTotalClientes();
            var totalMascotas = _dataMascotas.GetTotalMascotas();
            var citasHoy = _dataCitas.GetCitasDeHoy().Count();
            var citasPendientes = _dataCitas.GetCitasPendientes();

            ViewBag.TotalClientes = totalClientes;
            ViewBag.TotalMascotas = totalMascotas;
            ViewBag.CitasHoy = citasHoy;
            ViewBag.CitasPendientes = citasPendientes;

            return View();
        }

        public IActionResult CrearCliente()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CrearCliente(CrearCliente c)
        {
            if (!ModelState.IsValid || this._dataClientes.IsDNIUsed(c.DNI) || this._dataClientes.IsTLFNUsed(c.Telefono))
            {
                if (this._dataClientes.IsDNIUsed(c.DNI))
                    TempData["ErrorTFNO"] = "Teléfono ya registrado";
                if (this._dataClientes.IsTLFNUsed(c.Telefono))
                    TempData["ErrorDNI"] = "DNI ya registrado";
                return View(c);
            }
            else
            {
                await this._dataClientes.addCliente(c);
                return RedirectToAction("Index");
            }
        }

        public IActionResult AddMascota(int id)
        {
            AddMascota a = new AddMascota();
            a.id = id;
            a.tipos = this._dataTiposMascota.getTiposMascotas();
            a.mascota = new Mascota();
            a.mascota.IdCliente = id;

            return View(a);
        }


        [HttpPost]
        public async Task<IActionResult> AddMascota(AddMascota c)
        {
            if (!ModelState.IsValid)
            {
                if (c.tipos == null)
                {
                    c.tipos = this._dataTiposMascota.getTiposMascotas();
                }
                return View(c);
            }
            else
            {
                await this._dataMascotas.addMascota(c);
                ClienteInfoView cl = new ClienteInfoView();
                cl.cliente = this._dataClientes.getClientebyIdCliente(c.id);
                cl.mascotas = this._dataMascotas.getMascotasbyCliente(c.id);
                return View("ClienteInfoView", cl);
            }
        }

        public IActionResult BuscarCliente()
        {
            return View();
        }
        [HttpPost]
        public IActionResult BuscarCliente(BuscarCliente b)
        {
            if (!ModelState.IsValid || (b.DNI == null))
            {
                if (b.DNI == null)
                    TempData["Error"] = "Introduce un DNI para buscar";
                return View();
            }
            Cliente c = new Cliente();
            if (b.DNI != null)
                c = this._dataClientes.getClientebyDNI(b.DNI);
            if (c == null)
            {
                TempData["Error"] = "DNI no encontrado";
                return View();
            }

            List<Mascota> list = this._dataMascotas.getMascotasbyCliente(c.IdCliente);
            ClienteInfoView cliente = new ClienteInfoView();
            cliente.cliente = c;
            if (list != null && list.Count > 0)
                cliente.mascotas = list;
            return View("ClienteInfoView", cliente);

        }

        public async Task<IActionResult> EliminarMascota(int id)
        {
            Mascota m = this._dataMascotas.getMascota(id);

            await this._dataMascotas.EliminarMascota(id);
            ClienteInfoView cliente = new ClienteInfoView();
            Cliente c = this._dataClientes.getClientebyIdCliente(m.IdCliente); ;
            List<Mascota> list = this._dataMascotas.getMascotasbyCliente(c.IdCliente);
            cliente.cliente = c;
            if (list != null && list.Count > 0)
                cliente.mascotas = list;
            return View("ClienteInfoView", cliente);

        }

        public IActionResult VerMascota(int id)
        {
            Mascota m = this._dataMascotas.getMascota(id);
            return View(m);
        }

        public IActionResult ListaMascotas(int id)
        {
            Cliente c = this._dataClientes.getClientebyIdCliente(id);
            List<Mascota> list = this._dataMascotas.getMascotasbyCliente(c.IdCliente);
            ClienteInfoView cliente = new ClienteInfoView();
            cliente.cliente = c;
            if (list != null && list.Count > 0)
                cliente.mascotas = list;
            return View("ClienteInfoView", cliente);
        }

        public IActionResult VerCitas(int id)
        {
            CitasViewModel c = new CitasViewModel();
            List<Cita> ListaCitas = this._dataCitas.getCitas(id);
            c.citas = ListaCitas;
            c.Mascota = this._dataMascotas.getMascota(id);
            return View(c);
        }

        public IActionResult CrearCita(int id, DateTime? fecha)
        {
            var modelo = new CrearCita
            {
                IdMascota = id
            };

            DateTime dia = fecha ?? DateTime.Today;

            var horasPosibles = Enumerable.Range(10, 4)
                .Concat(Enumerable.Range(16, 4))
                .Select(h => new DateTime(dia.Year, dia.Month, dia.Day, h, 0, 0))
                .ToList();

            var citasFecha = _dataCitas.GetCitasPorFecha(dia);
            var veterinarios = _dataEmpleados.getVeterinarios();

            var horasDisponibles = new List<DateTime>();
            var vetDisponiblesPorHora = new Dictionary<string, List<Empleado>>();

            foreach (var hora in horasPosibles)
            {
                var ocupadas = citasFecha
                    .Where(c => c.FechaCita.Hour == hora.Hour)
                    .Select(c => c.IdEmple)
                    .ToList();

                var disponibles = veterinarios
                    .Where(v => !ocupadas.Contains(v.IdEmple))
                    .ToList();

                if (disponibles.Any())
                {
                    horasDisponibles.Add(hora);
                    vetDisponiblesPorHora[hora.ToString("yyyy-MM-ddTHH:mm")] = disponibles;
                }
            }

            ViewBag.HorasDisponibles = horasDisponibles;
            ViewBag.VeterinariosPorHora = vetDisponiblesPorHora;
            ViewBag.FechaSeleccionada = dia.ToString("yyyy-MM-dd");

            return View(modelo);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCita(CrearCita cita)
        {
            if (!ModelState.IsValid || cita.FechaCita < DateTime.Now)
            {
                DateTime dia = DateTime.Today;

                var horasPosibles = Enumerable.Range(10, 4)
                    .Concat(Enumerable.Range(16, 4))
                    .Select(h => new DateTime(dia.Year, dia.Month, dia.Day, h, 0, 0))
                    .ToList();

                var citasFecha = _dataCitas.GetCitasPorFecha(dia);
                var veterinarios = _dataEmpleados.getVeterinarios();

                var horasDisponibles = new List<DateTime>();
                var vetDisponiblesPorHora = new Dictionary<string, List<Empleado>>();

                foreach (var hora in horasPosibles)
                {
                    var ocupadas = citasFecha
                        .Where(c => c.FechaCita.Hour == hora.Hour)
                        .Select(c => c.IdEmple)
                        .ToList();

                    var disponibles = veterinarios
                        .Where(v => !ocupadas.Contains(v.IdEmple))
                        .ToList();

                    if (disponibles.Any())
                    {
                        horasDisponibles.Add(hora);
                        vetDisponiblesPorHora[hora.ToString("yyyy-MM-ddTHH:mm")] = disponibles;
                    }
                }
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Rellena todos los campos...";
                }
                if (cita.FechaCita < DateTime.Now)
                {
                    TempData["Error"] = "La fecha de la cita tiene que ser posterior a la hora actual...";
                }
                ViewBag.HorasDisponibles = horasDisponibles;
                ViewBag.VeterinariosPorHora = vetDisponiblesPorHora;
                ViewBag.FechaSeleccionada = dia.ToString("yyyy-MM-dd");
                return View(cita);
            }



            await _dataCitas.AddCita(cita);

            return RedirectToAction("Index");
        }

        public IActionResult CitasNoCompletadas()
        {
            List<Cita> citas = this._dataCitas.getCitasNoCompletadas();

            var idsMascotas = citas.Select(m => m.IdMascota).Distinct().ToList();
            List<Mascota> mascotas = this._dataMascotas.getMascotasporIdCitas(idsMascotas);
            List<Cliente> clientes = this._dataClientes.getClientes();
            List<Empleado> veterinarios = this._dataEmpleados.getVeterinarios();

            CitasMascotasEmpleados c = new CitasMascotasEmpleados
            {
                Mascotas = mascotas,
                Citas = citas,
                Clientes = clientes,
                Empleados = veterinarios
            };

            return View(c);

        }

        [HttpPost]
        public IActionResult EliminarCitasNoCompletadas()
        {
            List<Cita> citas = this._dataCitas.getCitasNoCompletadas();

            foreach (var cita in citas)
            {
                _dataCitas.EliminarCita(cita.IdCita);
            }

            return RedirectToAction("Index");
        }

        [HttpGet("Recepcionista/VerDiagnostico/{IdCita}")]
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

        public IActionResult VerCitasTotales()
        {
            List<Cita> citas = this._dataCitas.getAllCitas();

            var idsMascotas = citas.Select(m => m.IdMascota).Distinct().ToList();
            List<Mascota> mascotas = this._dataMascotas.getMascotasporIdCitas(idsMascotas);
            List<Cliente> clientes = this._dataClientes.getClientes();
            List<Empleado> veterinarios = this._dataEmpleados.getVeterinarios();

            CitasMascotasEmpleados c = new CitasMascotasEmpleados
            {
                Mascotas = mascotas,
                Citas = citas,
                Clientes = clientes,
                Empleados = veterinarios
            };

            return View(c);
        }

        [HttpGet("Recepcionista/VerHistorial/{id}")]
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
