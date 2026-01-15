using GymDAL.DTO;
using GymDAL.Entities;

namespace GymDAL.DAO
{
    public interface ITrainingSessionDao
    {
        //List<TrainingSession> GetAll(); xóa

        Task<List<TrainingSession>> GetAllAsync();


        TrainingSession? GetById(int id);
        void Add(TrainingSession entity);
        void Update(TrainingSession entity);
        void Delete(int id);

        List<TrainingSession> GetByTrainer(int trainerId);// xóa
        List<TrainingSession> GetByDate(DateTime date);// xóa

        Task<List<TrainingSession>> GetByTrainerAsync(int trainerId);
        Task<List<TrainingSession>> GetByDateAsync(DateTime date);


        bool HasByTrainer(int trainerId);

        bool HasByMember(int memberId);
    }
}
