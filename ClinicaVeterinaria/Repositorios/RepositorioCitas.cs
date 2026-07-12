using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Repositorios
{
    public class RepositorioCitas : IRepositorioCitas
    {
        private readonly AppDbContext _context;
        public RepositorioCitas(AppDbContext context)
        {
            _context = context;
        }
        public List<Cita> getCitas(int id)
        {
            List<Cita> c = this._context.citas.Where<Cita>(c => c.IdMascota == id).OrderBy(c => c.FechaCita).ToList();
            if (c == null)
            {
                return null;
            }
            return c;
        }

        public List<Cita> getAllCitas()
        {
            List<Cita> c = this._context.citas.ToList();
            if (c == null)
            {
                return null;
            }
            return c;
        }
        public List<Cita> GetCitasDeHoy()
        {
            return _context.citas
                .Where(c => c.FechaCita.Date == DateTime.Today && !c.Completada)
                .ToList();
        }

        public int GetCitasPendientes()
        {
            return _context.citas
                .Where(c => c.Completada==false && c.FechaCita >= DateTime.Today.AddDays(1))
                .Count();
        }

        public List<Cita> GetCitasPorFecha(DateTime fecha)
        {
            return _context.citas
                .Where(c => c.FechaCita.Date == fecha.Date)
                .ToList();
        }

        public async Task<bool> AddCita(CrearCita cita)
        {
 
                var newCita = new Cita
                {
                    IdMascota = cita.IdMascota,
                    IdEmple = cita.IdEmple,
                    FechaCita = cita.FechaCita,
                    Motivo = cita.Motivo,
                    Observaciones = cita.Observaciones,
                    Completada = cita.Completada,
                    CreadaEn = DateTime.Now
                };

                _context.citas.Add(newCita);
                await _context.SaveChangesAsync();
                return true;


        }

        public List<Cita> getCitasNoCompletadas()
        {
            List<Cita> c = this._context.citas.Where<Cita>(c => c.FechaCita < DateTime.Now && !c.Completada).ToList();

            return c;
            
        }

        public void EliminarCita(int id)
        {
            Cita c = _context.citas.FirstOrDefault<Cita>(c => c.IdCita == id);

            if (c != null)
            {
                Diagnostico d = _context.diagnosticos.FirstOrDefault<Diagnostico>(d => d.IdCita == c.IdCita);
                if (d != null)
                {
                    _context.diagnosticos.Remove(d);
                }

                _context.citas.Remove(c);
                _context.SaveChanges();
            }
        }


        public List<Cita> getCitasbyIdEmple(int id)
        {
            List<Cita> c = this._context.citas.Where<Cita>(c => c.IdEmple == id).ToList();
            if (c == null)
            {
                return null;
            }
            return c;
        }


        public List<Cita> getCitasHoybyIdEmple(int id)
        {
            DateTime hoy = DateTime.Today;
            DateTime mañana = hoy.AddDays(1);

            List<Cita> c = _context.citas.Where(c => c.IdEmple == id && c.FechaCita >= hoy && c.FechaCita < mañana && !c.Completada).OrderBy(c => c.FechaCita).ToList();

            if (c == null)
            {
                return null;
            }
            return c;
        }

        public Cita getCitabyId(int id) 
        {
            Cita c = _context.citas.FirstOrDefault<Cita>(c => c.IdCita == id);

            if (c == null)
            {
                return null;
            }
            return c;

        }


    }
}
