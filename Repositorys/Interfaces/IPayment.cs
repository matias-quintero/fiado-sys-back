using fiado_sys_back.Entities;

namespace fiado_sys_back.Repositorys.Interfaces
{
    public interface IPayment
    {
        int CreatePayment(Payment dto);
        Payment GetPaymentById(int id);
        IEnumerable<Payment> GetAllPayments();
        IEnumerable<Client> GetAllPaymentsByClientId(int ClientId);
        void UpdatePayment(Payment dto);
        void SetSuspendedPayment(int id);
    }
}
