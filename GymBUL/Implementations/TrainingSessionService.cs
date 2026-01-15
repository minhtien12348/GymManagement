using GymDAL;
using GymDAL.DAO;
using GymDAL.DAO.Implements;
using GymDAL.DTO;
using GymDAL.Entities;
using Microsoft.EntityFrameworkCore;


namespace GymBUL.Implementations
{
    public class TrainingSessionService
    {
        private readonly ITrainingSessionDao _dao = new TrainingSessionDao();
        private readonly IMembershipDao _membershipDao = new MembershipDao();

        //public List<TrainingSession> GetAll() => _dao.GetAll(); xóa

        public async Task<List<TrainingSession>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }


        //public List<TrainingSession> GetByTrainer(int trainerId) => _dao.GetByTrainer(trainerId); xóa

        //public List<TrainingSession> GetByDate(DateTime date) => _dao.GetByDate(date); xóa


        public async Task<List<TrainingSession>> GetByTrainerAsync(int trainerId)
        {
            return await _dao.GetByTrainerAsync(trainerId);
        }

        public async Task<List<TrainingSession>> GetByDateAsync(DateTime date)
        {
            return await _dao.GetByDateAsync(date);
        }

        //cũ
        public void Create(TrainingSessionDto dto)
        {
            Validate(dto);

            var active = _membershipDao.GetActiveByMemberId(dto.MemberId);
            if (active == null)
                throw new Exception("Hội viên chưa đăng kí gói tập hoặc gói đã hết hạn.");

            _dao.Add(new TrainingSession
            {
                MemberId = dto.MemberId,
                TrainerId = dto.TrainerId,
                SessionDate = dto.SessionDate,
                Note = dto.Note,
                MembershipId = active.MembershipId
            });
        }


        //transaction
        public void CreateWithTransaction(TrainingSessionDto dto)
        {
            using var db = new GymDbContext();
            using var tx = db.Database.BeginTransaction();

            try
            {
                var now = DateTime.Now;

                var t = dto.SessionDate;
                var slotStart = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);
                var slotEnd = slotStart.AddMinutes(1);


                // (1) Lấy membership còn hạn
                var membership = db.Memberships
                    .FirstOrDefault(m =>
                     m.MemberId == dto.MemberId &&
                     m.EndDate >= now);

                if (membership == null)
                    throw new Exception("Hội viên chưa có gói tập còn hiệu lực.");

                // (2) Check ngày tập
                if (dto.SessionDate < now)
                    throw new Exception("Ngày tập phải từ thời điểm hiện tại.");

                if (dto.SessionDate > membership.EndDate)
                    throw new Exception("Ngày tập vượt quá thời hạn gói.");

                // (3) (Tuỳ chọn nâng cao) Check trùng lịch HLV

                var conflictTrainer = db.TrainingSessions.Any(ts =>
                                                ts.TrainerId == dto.TrainerId &&
                                                ts.SessionDate >= slotStart &&
                                                ts.SessionDate < slotEnd);

                if (conflictTrainer)
                    throw new Exception("HLV đã có lịch tại thời điểm này.");


                var conflictMember = db.TrainingSessions.Any(ts =>
                                                        ts.MemberId == dto.MemberId &&
                                                        ts.SessionDate >= slotStart &&
                                                        ts.SessionDate < slotEnd);

                if (conflictMember)
                    throw new Exception("Hội viên đã có lịch tại thời điểm này.");



                // (4) Thêm lịch tập
                db.TrainingSessions.Add(new TrainingSession
                {
                    MemberId = dto.MemberId,
                    TrainerId = dto.TrainerId,
                    SessionDate = slotStart,
                    Note = dto.Note,
                    MembershipId = membership.MembershipId
                });

                db.SaveChanges();
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }



        public void Update(TrainingSessionDto dto)
        {
            if (dto.TrainingSessionId <= 0) throw new Exception("SessionId không hợp lệ.");
            Validate(dto);

            _dao.Update(new TrainingSession
            {
                TrainingSessionId = dto.TrainingSessionId,
                MemberId = dto.MemberId,
                TrainerId = dto.TrainerId,
                SessionDate = dto.SessionDate,
                Note = dto.Note?.Trim()
            });
        }

        public void Delete(int id) => _dao.Delete(id);

        private static void Validate(TrainingSessionDto dto)
        {
            if (dto.MemberId <= 0) throw new Exception("Chưa chọn hội viên.");
            if (dto.TrainerId <= 0) throw new Exception("Chưa chọn huấn luyện viên.");
            if (dto.SessionDate == default) throw new Exception("Ngày tập không hợp lệ.");
        }
    }
}
