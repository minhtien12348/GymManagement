using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDAL.DTO
{
    public class MemberDto
    {
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public int DoB { get; set; }
    }
}
