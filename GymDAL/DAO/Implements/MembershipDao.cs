using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymDAL.Entities;

namespace GymDAL.DAO.Implements
{
    public class MembershipDao : IMembershipDao
    {
        public List<Membership> GetAll()
        {
            using var db = new GymDbContext();
            return db.Memberships.Include(x => x.Member) .Include(x => x.Package) .ToList();
                
        }


        public async Task<List<Membership>> GetAllAsync()
        {
            using var db = new GymDbContext();
            return await db.Memberships.Include(x => x.Member).Include(x => x.Package).ToListAsync();
        }



        public void Add(Membership membership)
        {
            using var db = new GymDbContext();
            db.Memberships.Add(membership);
            db.SaveChanges();
        }


        //cập nhật lại cột IsActive
        /*public void RefreshActiveStatus()
        {
            using var db = new GymDbContext();
            var list= db.Memberships.ToList();

            foreach (var m in list)
                m.IsActive = m.EndDate >= DateTime.Today;

            db.SaveChanges();
        }*/


        //đếm IsActive
        public int CountActive()
        {
            using var db = new GymDbContext();
            return db.Memberships
                .AsNoTracking()
                .Count(m => m.EndDate >= DateTime.Today);
        }

        //danh sách hội viên đang hoạt động
        public List<Membership> GetActiveMemberships()
        {
            using var db = new GymDbContext();
            return db.Memberships
                 .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Package)
                .Where(m => m.EndDate >= DateTime.Today)
                .ToList();
        }

        
        public bool HasByMember(int memberId)
        {
            using var db = new GymDbContext();
            return db.Memberships.Any(x => x.MemberId == memberId);
        }

        public bool HasByPackage(int packageId)
        {
            using var db = new GymDbContext();
            return db.Memberships.Any(x => x.PackageId == packageId);
        }


        public bool HasActiveByMember(int memberId)
        {
            using var db = new GymDbContext();
            return db.Memberships.Any(m =>
                m.MemberId == memberId &&
                m.EndDate >= DateTime.Today &&
                m.IsActive
            );
        }

        public void Deactivate(int membershipId)
        {
            using var db = new GymDbContext();
            var membership = db.Memberships.FirstOrDefault(x => x.MembershipId == membershipId);
            if (membership == null) return;

            membership.IsActive = false;
            membership.EndDate = DateTime.Today;

            db.SaveChanges();
        }

        public void Delete(int membershipId)
        {
            using var db = new GymDbContext();
            var m = db.Memberships.FirstOrDefault(x => x.MembershipId == membershipId);
            if (m == null) return;

            db.Memberships.Remove(m);
            db.SaveChanges();
        }


        //Lấy membership còn hạn của 1 member
        /*public Membership? GetActiveByMemberId(int memberId)
        {
            using var db = new GymDbContext();
            var now = DateTime.Now;

            return db.Memberships
                .Where(x => x.MemberId == memberId && x.EndDate >= now)
                .OrderByDescending(x => x.EndDate)
                .FirstOrDefault();
        }*/


        //Lấy membership còn hạn của 1 member
        public Membership? GetActiveByMemberId(int memberId)
        {
            using var db = new GymDbContext();

            return db.Memberships
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Package)
                .Where(m => m.MemberId == memberId
                         && m.EndDate >= DateTime.Today)
                .OrderByDescending(m => m.EndDate)
                .FirstOrDefault();
        }


    }
}
