using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ClinicaVeterinaria.Repositorios
{
    public class RepositorioMascotas:IRepositorioMascotas
    {
        private readonly AppDbContext _context;
        public RepositorioMascotas(AppDbContext context)
        {
            _context = context;
        }

        public List<Mascota> getMascotasbyCliente(int id)
        {
            List<Mascota> l = this._context.mascotas.Where<Mascota>(m=>m.IdCliente==id).ToList();
            if (l == null) { 
                return null;
            }
            return l;
        }

        public Mascota getMascota(int id)
        {
            Mascota m = this._context.mascotas.FirstOrDefault<Mascota>(m => m.IdMascota == id);
            return m;
        }

        public async Task EliminarMascota(int id)
        {
            Mascota m = this._context.mascotas.FirstOrDefault(m => m.IdMascota == id);
            Cita c = this._context.citas.FirstOrDefault(c => c.IdMascota == id);
            Diagnostico d = null;

            if (c != null)
            {
                d = this._context.diagnosticos.FirstOrDefault(diag => diag.IdCita == c.IdCita);

                if (d != null)
                {
                    this._context.diagnosticos.Remove(d);
                }

                this._context.citas.Remove(c);
            }

            if (m != null)
            {
                this._context.mascotas.Remove(m);
            }

            await this._context.SaveChangesAsync();
        }


        public async Task addMascota(AddMascota a)
        {
            Mascota m = new Mascota();
            m.IdCliente = a.mascota.IdCliente;
            m.Tipo = a.mascota.Tipo;
            m.Nombre = a.mascota.Nombre;
            m.FechaNacimiento = a.mascota.FechaNacimiento;
            m.Sexo = a.mascota.Sexo;
            m.Peso = a.mascota.Peso;

            this._context.mascotas.Add(m);
            await this._context.SaveChangesAsync();

        }

        public int GetTotalMascotas()
        {
            return _context.mascotas.Count();
        }

        public List<Mascota> getAllMascotas()
        {
            List<Mascota> l = this._context.mascotas.ToList();
            return l;
        }

        public List<Mascota> getMascotasporIdCitas(List<int> ids)
        {
            return _context.mascotas
        .Where(c => ids.Contains(c.IdMascota))
        .ToList();
        }
    }
}
