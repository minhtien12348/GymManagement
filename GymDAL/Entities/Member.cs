using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDAL.Entities
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public int DoB {  get; set; }
        public DateTime JoinDate { get; set; }
    }
}
