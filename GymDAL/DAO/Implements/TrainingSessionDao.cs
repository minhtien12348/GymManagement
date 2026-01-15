using GymDAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymDAL.DAO.Implements
{
    public class TrainingSessionDao : ITrainingSessionDao
    {
        public List<TrainingSession> GetAll()
        {
            using var db = new GymDbContext();

            return db.TrainingSessions
                .Include(x => x.Member)
                .Include(x => x.Trainer)
                 .OrderByDescending(x => x.SessionDate)
                  .ToList();
        }


        //lấy tất cả list 
        public async Task<List<TrainingSession>> GetAllAsync()
        {
            using var db = new GymDbContext();
            return await db.TrainingSessions
                 .Include(x => x.Member)
                .Include(x => x.Trainer)
                 .OrderByDescending(x => x.SessionDate)
                .ToListAsync();
        }


        //lấy theo id lịch tập
        public TrainingSession? GetById(int id)
        {
            using var db = new GymDbContext();
            return db.TrainingSessions
                  .Include(x => x.Member)
                .Include(x => x.Trainer)
                 .FirstOrDefault(x => x.TrainingSessionId == id);
        }

        public void Add(TrainingSession entity)
        {
            using var db = new GymDbContext();
            db.TrainingSessions.Add(entity);
            db.SaveChanges();
        }

        public void Update(TrainingSession entity)
        {
            using var db = new GymDbContext();
            db.TrainingSessions.Update(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new GymDbContext();
            var item = db.TrainingSessions.FirstOrDefault(x => x.TrainingSessionId == id);
            if (item == null) return;

            db.TrainingSessions.Remove(item);
            db.SaveChanges();


        }

        //cũ
        public List<TrainingSession> GetByTrainer(int trainerId)
        {
            using var db = new GymDbContext();
            return db.TrainingSessions
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .Where(x => x.TrainerId == trainerId)
            .OrderByDescending(x => x.SessionDate)
            .ToList();
        }

        
        //async
        //lấy theo id hlv
        public async Task<List<TrainingSession>> GetByTrainerAsync(int trainerId)
        {
            using var db = new GymDbContext();

            return await db.TrainingSessions
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .Where(x => x.TrainerId == trainerId)
            .OrderByDescending(x => x.SessionDate)
            .ToListAsync();
        }


        //async
        //lấy theo ngày
        public async Task<List<TrainingSession>> GetByDateAsync(DateTime date)
        {
            var d = date.Date;
            var next = d.AddDays(1);

            using var db = new GymDbContext();
            return await db.TrainingSessions
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .Where(x => x.SessionDate >= d && x.SessionDate < next)
            .OrderByDescending(x => x.SessionDate)
            .ToListAsync();
        }



        //cũ
        public List<TrainingSession> GetByDate(DateTime date)
        {
            var d = date.Date;
            var next = d.AddDays(1);

            using var db = new GymDbContext();
            return db.TrainingSessions
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .Where(x => x.SessionDate >= d && x.SessionDate < next)
            .OrderByDescending(x => x.SessionDate)
            .ToList();
        }

        //lấy hlv đã tồn tại
        public bool HasByTrainer(int trainerId)
        {
            using var db = new GymDbContext();
            return db.TrainingSessions.Any(s => s.TrainerId == trainerId);
        }

        //lấy hội viên đã tồn tại
        public bool HasByMember(int memberId)
        {
            using var db = new GymDbContext();
            return db.TrainingSessions.Any(s => s.MemberId == memberId);
        }

    }
}
