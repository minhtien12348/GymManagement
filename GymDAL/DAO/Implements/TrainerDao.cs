using GymDAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymDAL.DAO.Implements
{
    public class TrainerDao: ITrainerDao
    {
        public List<Trainer> GetAll()
        {
            using var db = new GymDbContext();
            return db.Trainers.ToList();
        }

        public async Task<List<Trainer>> GetAllAsync()
        {
            using var db = new GymDbContext();
            return await db.Trainers.ToListAsync();
        }

        public Trainer? GetById(int id)
        {
            using var db = new GymDbContext();
            return db.Trainers.FirstOrDefault(x=> x.TrainerId == id);
        }

        public void Add(Trainer trainer)
        {
            using var db = new GymDbContext();
            db.Trainers.Add(trainer);
            db.SaveChanges();
        }

        public void Update(Trainer trainer)
        {
            using var db = new GymDbContext();
            db.Trainers.Update(trainer);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new GymDbContext();
            var t = db.Trainers.FirstOrDefault(x => x.TrainerId == id);
            if (t == null) return;

            db.Trainers.Remove(t);
            db.SaveChanges();
        }
    }
}
