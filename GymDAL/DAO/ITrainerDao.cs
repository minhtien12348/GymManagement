using GymDAL.Entities;


namespace GymDAL.DAO
{
    public interface ITrainerDao
    {
        List<Trainer> GetAll();

        Task<List<Trainer>> GetAllAsync();

        Trainer? GetById(int id);
        void Add(Trainer trainer);
        void Update(Trainer trainer);
        void Delete(int id);

        Task<List<Trainer>> SearchAsync(string keyword);
    }
}
