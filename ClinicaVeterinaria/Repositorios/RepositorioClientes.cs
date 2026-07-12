using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Repositorios
{
    public class RepositorioClientes:IRepositorioClientes
    {
        private readonly AppDbContext _context;

        public RepositorioClientes(AppDbContext context)
        {
            _context = context;
        }

        public Boolean IsTLFNUsed(string tlfn)
        {
            Cliente c = this._context.clientes.FirstOrDefault<Cliente>(c=>c.Telefono==tlfn);
            if(c==null) return false;
            return true;
        }
        public Boolean IsDNIUsed(string dni)
        {
            Cliente c = this._context.clientes.FirstOrDefault<Cliente>(c => c.DNI == dni);
            if (c == null) return false;
            return true;
        }

        public async Task addCliente(CrearCliente cliente)
        {
            Cliente c = new Cliente();
            c.Nombre = cliente.Nombre;
            c.Telefono = cliente.Telefono;
            c.Fecha_Alta = DateTime.Now;
            c.DNI = cliente.DNI;
            c.Direccion = cliente.Direccion;

            this._context.clientes.Add(c);
            await this._context.SaveChangesAsync();

        }

        public Cliente getClientebyIdCliente(int id)
        {
            Cliente c = this._context.clientes.FirstOrDefault<Cliente>(c => c.IdCliente == id);
            if (c == null)
                return null;
            return c;
        }
        public Cliente getClientebyDNI(string dni)
        {
            Cliente c = this._context.clientes.FirstOrDefault<Cliente>(c => c.DNI == dni);
            if (c == null)
                return null;
            return c;
        }

        public int GetTotalClientes()
        {
            return _context.clientes.Count();
        }

        public List<Cliente> getClientes()
        {
            return _context.clientes.ToList();
        }

    }
}
