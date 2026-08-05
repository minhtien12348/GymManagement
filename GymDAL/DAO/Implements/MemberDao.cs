using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymDAL.Entities;
using Microsoft.EntityFrameworkCore;
using GymDAL;


namespace GymDAL.DAO.Implements
{
    public class MemberDao : IMemberDao
    {
        /*private readonly GymDbContext _db;

        public MemberDao(GymDbContext db)
        {
            _db = db;
        }*/

        public List<Member> GetAll()
        {
            using var db = new GymDbContext();
            return db.Members.ToList();
        }


        public async Task<List<Member>> GetAllAsync()
        {
            using var db = new GymDbContext();
            return await db.Members.ToListAsync();
        }



        public Member? GetById(int id)
        {
            using var db = new GymDbContext();
            return db.Members.FirstOrDefault(x => x.MemberId == id);
        }

        public void Add(Member member)
        {
            using var db = new GymDbContext();
            db.Members.Add(member);
            db.SaveChanges();
        }

        public void Update(Member member)
        {
            using var db = new GymDbContext();
            db.Members.Update(member);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new GymDbContext();
            var m= db.Members.FirstOrDefault(x => x.MemberId == id);
            if (m != null) 
                db.Members.Remove(m);
                db.SaveChanges() ;
        }


   


        public async Task<List<Member>> SearchAsync(string keyword)
        {

            using var db = new GymDbContext();
            if (string.IsNullOrWhiteSpace(keyword))
                return await db.Members.ToListAsync();

            keyword = keyword.Trim().ToLower();

            return await db.Members
                .Where(m =>
                    m.FullName.ToLower().Contains(keyword) || //Kiểm tra xem tên gói tập có chứa từ khóa nhập hay không
                    m.Phone.Contains(keyword))
                .ToListAsync();
        }


    }


}
