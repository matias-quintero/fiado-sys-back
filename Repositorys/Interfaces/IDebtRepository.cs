using fiado_sys_back.Entities;

namespace fiado_sys_back.Repositorys.Interfaces
{
    public interface IDebtRepository
    {
        int CreateDebt(Debt dto);
        Debt GetDebtById(int id);
        IEnumerable<Debt> GetAllDebts();
        IEnumerable<Debt> GetAllDebtsByClientId(int clientId);
        void UpdateDebt(Debt dto);
        void SetSuspendedDebt(int id);
    }
}
