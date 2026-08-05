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

       

        public async Task<List<TrainingSession>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }


        


        public async Task<List<TrainingSession>> GetByTrainerAsync(int trainerId)
        {
            return await _dao.GetByTrainerAsync(trainerId);
        }

        public async Task<List<TrainingSession>> GetByDateAsync(DateTime date)
        {
            return await _dao.GetByDateAsync(date);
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
                var slotStart = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0); //bỏ s, làm tròn phút
                var slotEnd = slotStart.AddHours(2);


                //  Lấy membership còn hạn
                var membership = db.Memberships
                    .FirstOrDefault(m =>  //Lấy bản ghi đầu tiên thỏa điều kiện
                     m.MemberId == dto.MemberId &&
                     m.EndDate >= now);

                if (membership == null)
                    throw new Exception("Hội viên chưa có gói tập còn hiệu lực.");

               

                if (t > membership.EndDate)
                    throw new Exception("Ngày tập vượt quá thời hạn gói.");

                int hour = t.Hour;
                if (hour < 6 || hour >= 22) // Từ 6:00 đến 21:59
                {
                    throw new Exception("Giờ tập phải trong khoảng 6:00 - 22:00.");
                }

                // Check ngày tập
                if (t < now)
                    throw new Exception("Ngày tập phải bắt đầu từ thời điểm hiện tại.");


                //  Check trùng lịch HLV

                var conflictTrainer = db.TrainingSessions.Any(ts =>
                    ts.TrainerId == dto.TrainerId &&
                    ts.SessionDate < slotEnd &&                    
                    ts.SessionDate.AddHours(2) > slotStart);      

                if (conflictTrainer)
                    throw new Exception("HLV đã có lịch tại thời điểm này.");

                // Check trùng lịch hội viên
                var conflictMember = db.TrainingSessions.Any(ts =>
                        ts.MemberId == dto.MemberId &&
                        ts.SessionDate < slotEnd &&                   
                        ts.SessionDate.AddHours(2) > slotStart);     

                if (conflictMember)
                    throw new Exception("Hội viên đã có lịch tại thời điểm này.");


                //  Thêm lịch tập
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

        private static void Validate(TrainingSessionDto dto)
        {
            if (dto.MemberId <= 0) throw new Exception("Chưa chọn hội viên.");
            if (dto.TrainerId <= 0) throw new Exception("Chưa chọn huấn luyện viên.");
            //if (dto.SessionDate == default) throw new Exception("Ngày tập không hợp lệ.");
            int hour = dto.SessionDate.Hour;
            if (hour < 6 || hour >= 22)
            {
                throw new Exception("Giờ tập phải trong khoảng 6:00 - 22:00.");
            }
        }

        public void Update(TrainingSessionDto dto)
        {
            if (dto.TrainingSessionId <= 0) throw new Exception("Mã lịch tập không hợp lệ.");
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

       
    }
}
