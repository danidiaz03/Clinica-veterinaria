using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Interfaces
{
    public interface IRepositorioClientes
    {
        public Boolean IsTLFNUsed(string tlfn);
        public Boolean IsDNIUsed(string dni);

        Task addCliente(CrearCliente c);

        public Cliente getClientebyDNI(string DNI);
        public Cliente getClientebyIdCliente(int id);
        int GetTotalClientes();

        public List<Cliente> getClientes();

    }
}
