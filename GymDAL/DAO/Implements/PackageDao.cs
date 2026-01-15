using GymDAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymDAL.DAO.Implements
{
    public class PackageDao : IPackageDao
    {
        public List<Package> GetAll()
        {
            using var db = new GymDbContext();
            return db.Packages.ToList();
        }


        public async Task<List<Package>> GetAllAsync()
        {
            using var db = new GymDbContext();
            return await db.Packages.ToListAsync();
        }


        public Package? GetById(int id)
        {
            using var db = new GymDbContext();
            return db.Packages.FirstOrDefault(x => x.PackageId == id);
        }

        public void Add(Package pck)
        {
            using var db = new GymDbContext();
            db.Packages.Add(pck);
            db.SaveChanges();
        }

        public void Update(Package pkg)
        {
            using var db = new GymDbContext();
            db.Packages.Update(pkg);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new GymDbContext();
            var p= db.Packages.FirstOrDefault(x => x.PackageId==id);
            if(p != null) 
                db.Packages.Remove(p);
                db.SaveChanges();
        }

    }
}
