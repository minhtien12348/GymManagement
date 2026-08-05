using GymDAL.DAO;
using GymDAL.DAO.Implements;
using GymDAL.DTO;
using GymDAL.Entities;

namespace GymBUL.Implementations
{
    public class PackageService
    {
        private readonly IPackageDao _dao = new PackageDao();
        private readonly IMembershipDao _membershipDao = new MembershipDao();

        public List<Package> GetAll() => _dao.GetAll();


        public async Task<List<Package>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }

        public Package? GetById(int id) => _dao.GetById(id);

        public void Create(PackageDto dto)
        {
            _dao.Add(new Package
            {
                PackageName=dto.PackageName,
                DurationDays=dto.DurationDays,
                Price=dto.Price
            }
                
                );
        }

        public void Update(int id, PackageDto dto)
        {
            _dao.Update(new Package
            {
                PackageId=id,
                PackageName=dto.PackageName,
                DurationDays=dto.DurationDays,
                Price=dto.Price
            }
                );
        }


        public void Delete(int id)
        {
            if (_membershipDao.HasByPackage(id))
                throw new Exception("Không thể xoá gói tập vì đang có hội viên đăng ký gói này.");

            _dao.Delete(id);
        }

        public async Task<List<Package>> SearchAsync(string keyword)
        {
            return await _dao.SearchAsync(keyword);
        }

    }
}
