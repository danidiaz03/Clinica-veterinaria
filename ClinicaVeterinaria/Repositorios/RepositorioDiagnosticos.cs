using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Helpers;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;
using System;

namespace ClinicaVeterinaria.Repositorios
{
    public class RepositorioDiagnosticos:IRepositorioDiagnosticos
    {
        private readonly AppDbContext _context;

        public RepositorioDiagnosticos(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddDiagnostico(AtenderCita a)
        {
            Diagnostico d = new Diagnostico();
            d.IdCita = a.IdCita;
            d.IdEmpleado = a.IdEmpleado;
            d.Descripcion = a.Descripcion;
            d.Tratamiento = a.Tratamiento;
            this._context.diagnosticos.Add(d);

            Cita c = _context.citas.FirstOrDefault<Cita>(c => c.IdCita == a.IdCita);
            c.Completada = true;
            this._context.citas.Attach(c);

            await this._context.SaveChangesAsync();

        }

        public List<Diagnostico> getAllDiagnosticos()
        {
            List<Diagnostico> d = this._context.diagnosticos.ToList();
            return d;
        }

        public Diagnostico GetDiagnosticobyIdCita(int id)
        {
            Diagnostico d = this._context.diagnosticos.FirstOrDefault<Diagnostico>(d => d.IdCita == id); 
            return d;
        }
    }
}
