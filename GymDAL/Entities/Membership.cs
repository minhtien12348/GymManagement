using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDAL.Entities
{
    public class Membership
    {
        public int MembershipId { get; set; }

        public int MemberId { get; set; }
        public int PackageId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        public Member Member { get; set; } = null!;
        public Package Package { get; set; } = null!;
    }
}
