using GymDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDAL.DAO
{
    public interface IMembershipDao
    {
        //List<Membership> GetAll();

        Task<List<Membership>> GetAllAsync();

        void Add(Membership membership);

        //void RefreshActiveStatus();
        int CountActive();
        List<Membership> GetActiveMemberships();

        bool HasByMember(int memberId);
        bool HasByPackage(int packageId);

        bool HasActiveByMember(int memberId);

        void Deactivate(int membershipId);

        void Delete(int membershipId);

        Membership? GetActiveByMemberId(int memberId);

        
    }
}
