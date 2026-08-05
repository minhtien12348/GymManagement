using GymDAL.Entities;

namespace GymDAL.DAO
{
    public interface IPackageDao
    {
        List<Package> GetAll();

        Task<List<Package>> GetAllAsync();


        Package? GetById(int id);
        void Add(Package pkg);
        void Update(Package pkg);
        void Delete(int id);

        Task<List<Package>> SearchAsync(string keyword);

    }
}
