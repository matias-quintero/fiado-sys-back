using fiado_sys_back.Entities;

namespace fiado_sys_back.Repositorys.Interfaces
{
    public interface IClientRepository
    {
        int CreateClient(Client dto);
        Client GetClientById(int id);
        IEnumerable<Client> GetAllClients();
        void UpdateClient(User dto);
        void SetSuspendedClient(int id);
    }
}
