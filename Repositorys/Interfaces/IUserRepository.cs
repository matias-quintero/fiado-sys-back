using fiado_sys_back.Entities;

namespace fiado_sys_back.Repositorys.Interfaces
{
    public interface IUserRepository
    {
        int CreateUser(User dto);
        User GetUserById(int id);
        IEnumerable<User> GetAllUsers();
        void UpdateUser(User dto);
        void SetSuspendedUser(int id);
    }
}
