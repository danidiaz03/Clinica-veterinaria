using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;
using System.Drawing;
using ClinicaVeterinaria.Helpers;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVeterinaria.Repositorios
{
    public class RepositorioEmpleados:IRepositorioEmpleados
    {
        private readonly AppDbContext _context;
        public RepositorioEmpleados(AppDbContext context)
        {
            _context = context;
        }

        public List<Empleado> getVeterinarios()
        {
            return this._context.empleados.Where<Empleado>(e => e.Tipo == "Veterinario").ToList();
        }

        public Empleado LogInUser(LoginViewModel l)
        {
            Empleado e = this._context.empleados.FirstOrDefault<Empleado>(e => e.DNI == l.DNI);

            if (e == null)
                return null;
            else
            {
                byte[] passEmple = e.Password;
                string salt = e.Salt;
                byte[] temp = Cifrado.EncryptPassword(l.Password, salt);
                if (Cifrado.CompareArrays(passEmple, temp))
                {
                    return e;
                }
                else
                    return null;
            }
        }
        public List<Empleado> GetEmpleados()
        {
            return this._context.empleados.ToList();
        }
        public Boolean isTlfnUsed(string tlfn)
        {
            Empleado e = this._context.empleados.FirstOrDefault<Empleado>(e=> e.telefono == tlfn);
            if (e == null)
                return false;
            return true;

        }

        public Boolean isCorreoUsed(string correo)
        {
            Empleado e = this._context.empleados.FirstOrDefault<Empleado>(e => e.Correo == correo);
            if (e == null)
                return false;
            return true;

        }
        public Boolean isDNIUsed(string dni)
        {
            Empleado e = this._context.empleados.FirstOrDefault<Empleado>(e => e.DNI == dni);
            if (e == null)
                return false;
            return true;
        }
        
        public async Task addUser(RegistroEmpleado r)
        {
            Empleado e = new Empleado();
            e.telefono = r.telefono;
            e.Nombre = r.Nombre;
            e.DNI = r.DNI;
            e.Tipo = r.Tipo;
            e.Correo = r.Correo;
            e.Salt = Cifrado.GenerateSalt();
            e.Password = Cifrado.EncryptPassword(r.Password,e.Salt);

            this._context.empleados.Add(e);
            await this._context.SaveChangesAsync();

        }

        public Empleado getEmplebyId(int id)
        {
            Empleado e = this._context.empleados.FirstOrDefault<Empleado>(e => e.IdEmple == id);
            if (e != null){
                return e;
            }
            return null;
        }

        public async Task UpdateEmple(EmpleViewModel e)
        {

            var Emple = _context.empleados.FirstOrDefault<Empleado>(c => c.IdEmple == e.IdEmple);
            if (Emple != null)
            {
                Emple.Nombre = e.Nombre;
                Emple.telefono = e.telefono;
                Emple.DNI = e.DNI;
                Emple.Correo = e.Correo;
                Emple.Tipo = e.Tipo;
                _context.empleados.Attach(Emple);
                await _context.SaveChangesAsync();

            }

        }

        public Empleado getEmplebyCorreo(string correo)
        {
            Empleado e = this._context.empleados.FirstOrDefault<Empleado>(e => e.Correo == correo);
            if (e != null)
            {
                return e;
            }
            return null;
        }

        public async Task DeleteEmple(int id)
        {

            var citas = await _context.citas.Where(c => c.IdEmple == id).ToListAsync();
            if (citas.Any())
            {
                _context.citas.RemoveRange(citas);
            }

            var empleado = await _context.empleados.FindAsync(id);
            if (empleado != null)
            {
                _context.empleados.Remove(empleado);
            }

            await _context.SaveChangesAsync();
        }








    }
}
