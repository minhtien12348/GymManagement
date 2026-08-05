using GymDAL.DAO.Implements;
using GymDAL.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymDAL.DTO;
using GymDAL.Entities;
using Microsoft.EntityFrameworkCore;
using GymDAL;

namespace GymBUL.Implementations
{
    public class MembershipService
    {
        private readonly IMembershipDao _membershipDao = new MembershipDao();
        private readonly IPackageDao _packageDao = new PackageDao();

        public void Register(MembershipDto dto)
        {
            if (_membershipDao.HasActiveByMember(dto.MemberId))
                throw new Exception("Hội viên đang có gói tập còn hiệu lực. Không thể đăng ký thêm.");


            var package= _packageDao.GetById(dto.PackageId);

            if (package == null)
                throw new Exception("Gói tập không tồn tại.");

            var membership = new Membership
            { 
                MemberId=dto.MemberId,
                PackageId=dto.PackageId,
                StartDate=dto.StartDate,

                //tính ngày kết thúc bằng cách cộng ngày start với số ngày của gói
                EndDate=dto.StartDate.AddDays(package.DurationDays),

                IsActive=true
            };

            _membershipDao.Add(membership);
        }

        //public List<Membership> GetAll() => _membershipDao.GetAll();

        //transaction
        public void RegisterWithTransaction(MembershipDto dto)
        {
            using var db = new GymDbContext();
            using var tx = db.Database.BeginTransaction();

            try
            {
                var now = DateTime.Now;

                // (1) Check còn gói active không
                var hasActive = db.Memberships
                    .Any(m => m.MemberId == dto.MemberId && m.EndDate >= now);

                if (hasActive)
                    throw new Exception("Hội viên đang có gói tập còn hiệu lực. Không thể đăng ký thêm!");

                // (2) Lấy package để tính EndDate
                var package = db.Packages
                    .FirstOrDefault(p => p.PackageId == dto.PackageId);

                if (package == null)
                    throw new Exception("Gói tập không tồn tại.");

                var start = dto.StartDate;
                var end = start.AddDays(package.DurationDays);

                // (3) Thêm membership mới
                db.Memberships.Add(new Membership
                {
                    MemberId = dto.MemberId,
                    PackageId = dto.PackageId,
                    StartDate = start,
                    EndDate = end,
                    IsActive = true
                });

                db.SaveChanges();

               
                tx.Commit(); // Hoàn tất giao dịch
            }
            catch
            {
                tx.Rollback(); // Nếu có bất kỳ lỗi nào ở trên, hủy bỏ mọi thay đổi
                throw;
            }
        }



        public async Task<List<Membership>> GetAllAsync()
        {
            return await _membershipDao.GetAllAsync();
        }



        //public void RefreshActiveStatus() => _membershipDao.RefreshActiveStatus();
        public int CountActive()=> _membershipDao.CountActive();

        public List<Membership> GetActiveMemberships() => _membershipDao.GetActiveMemberships();


        

        public void Cancel(int membershipId)
        {
            _membershipDao.Delete(membershipId);
        }

        //chuyển entity thành dto để form lấy
        public List<ActiveMemberForSessionDto> GetActiveMembersForSession()
        {
            var list = _membershipDao.GetActiveMemberships(); 

            return list.Select(m => new ActiveMemberForSessionDto
            {
                MemberId = m.MemberId,
                MembershipId = m.MembershipId,
                MemberName = m.Member.FullName,
                PackageName = m.Package.PackageName,
                EndDate = m.EndDate
            }).ToList();
        }

        public void TransferMembershipWithTransaction(TransferMembershipDto dto)
        {
            // Mở kết nối Database
            using var db = new GymDbContext();

            // Bắt đầu Giao dịch (Sai 1 ly là hoàn tác toàn bộ)
            using var tx = db.Database.BeginTransaction();

            try
            {
                var now = DateTime.Now;

                // 1. Tìm thẻ tập cũ của người cho
                var oldMembership = db.Memberships
                    .FirstOrDefault(m => m.MembershipId == dto.OldMembershipId && m.MemberId == dto.OldMemberId);

                if (oldMembership == null || !oldMembership.IsActive || oldMembership.EndDate <= now)
                {
                    throw new Exception("Thẻ tập không tồn tại hoặc đã hết hạn, không thể chuyển nhượng.");
                }

                // Tính số ngày còn dư của thẻ cũ
                TimeSpan remainingTime = oldMembership.EndDate - now;
                if (remainingTime.TotalDays <= 0)
                {
                    throw new Exception("Thẻ không còn ngày dư để chuyển nhượng.");
                }

                // 2. KHÓA thẻ cũ lại (UPDATE)
                oldMembership.IsActive = false;
                oldMembership.EndDate = now; // Cắt thẻ ngay thời điểm hiện tại

                // 3. TẠO thẻ mới cho người nhận (INSERT)
                var newMembership = new Membership
                {
                    MemberId = dto.NewMemberId,
                    PackageId = oldMembership.PackageId, // Giữ nguyên gói tập
                    StartDate = now,
                    EndDate = now.AddDays(remainingTime.TotalDays), // Cộng số ngày còn dư vào
                    IsActive = true
                };

                db.Memberships.Add(newMembership);

                // 4. Lưu tất cả thay đổi xuống Database
                db.SaveChanges();

                // 5. Nếu lưu thành công cả UPDATE và INSERT -> Xác nhận Giao dịch!
                tx.Commit();
            }
            catch
            {
                // Nếu có bất kỳ lỗi nào (mất điện, lỗi SQL, tính toán sai...) -> Xóa bỏ mọi thay đổi!
                tx.Rollback();
                throw; // Ném lỗi văng lên màn hình cho người dùng biết
            }
        }


    }
}
