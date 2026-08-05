using GymDAL.DAO;
using GymDAL.DAO.Implements;
using GymDAL.DTO;
using GymDAL.Entities;

namespace GymBUL.Implementations
{
    public class TrainerService
    {
        private readonly ITrainerDao _dao = new TrainerDao();
        private readonly ITrainingSessionDao _sessionDao = new TrainingSessionDao();


        public List<Trainer> GetAll() => _dao.GetAll();

        public async Task<List<Trainer>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }


        public void Create(TrainerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new Exception("Nhập đầy đủ họ tên.");

            _dao.Add(new Trainer 
            {
                FullName = dto.FullName,
                Phone= dto.Phone,
                Email= dto.Email
            });
        }

        public void Update(int id, TrainerDto dto)
        {
            _dao.Update(new Trainer 
            {
                TrainerId = id,
                FullName = dto.FullName,
                Phone = dto.Phone,
                Email = dto.Email
            });
        }

        public void Delete(int id)
        {
            if (_sessionDao.HasByTrainer(id))
                throw new Exception("Không thể xoá huấn luyện viên vì đang có lịch tập liên quan. Hãy xoá lịch tập trước.");

            _dao.Delete(id);
        }

        public async Task<List<Trainer>> SearchAsync(string keyword)
        {
            return await _dao.SearchAsync(keyword);
        }

    }
}
