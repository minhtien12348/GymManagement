using GymDAL.DAO.Implements;
using GymDAL.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymDAL.Entities;
using GymDAL.DTO;

namespace GymBUL.Implementations
{
   public class MemberService
    {
        private readonly IMemberDao _dao = new MemberDao();
        private readonly IMembershipDao _membershipDao = new MembershipDao();
        private readonly ITrainingSessionDao _sessionDao = new TrainingSessionDao();

        //public List<Member> GetAll()  => _dao.GetAll();

        public async Task<List<Member>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }


        public void Create(MemberDto dto)
        {
            _dao.Add(
                new Member
                {
                    FullName = dto.FullName,
                    Phone = dto.Phone,
                    DoB=dto.DoB,
                    JoinDate = DateTime.Now
                }
                
                );
        }

        public void Update(int id, MemberDto dto)
        {
            _dao.Update( 
            new Member
            {
                MemberId = id,
                FullName = dto.FullName,
                Phone = dto.Phone,
                DoB=dto.DoB
            }
            );
        }

        public void Delete(int id)  
        {
            var hasMembership = _membershipDao.HasByMember(id);
            var hasSession = _sessionDao.HasByMember(id);

            if (hasMembership)
                throw new Exception("Không thể xoá hội viên vì đang đăng ký gói tập. Hãy xoá đăng ký trước.");
            if (hasSession)
                throw new Exception("Không thể xoá hội viên vì đang có lịch tập với HLV. Hãy xoá lịch tập trước.");

            _dao.Delete(id);
        }

        public async Task<List<Member>> SearchAsync(string keyword)
        {
            return await _dao.SearchAsync(keyword);
        }

    }
}
