using System.Threading.Tasks;

using GymDAL.Entities;

namespace GymDAL.DAO
{
    public interface IMemberDao
    {
        //List<Member> GetAll();

        Task<List<Member>> GetAllAsync();


        Member? GetById(int id);
        void Add(Member member);
        void Update(Member member);
        void Delete(int id);

        Task<List<Member>> SearchAsync(string keyword);
    }
}
