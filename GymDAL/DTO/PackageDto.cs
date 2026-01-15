using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDAL.DTO
{
    public class PackageDto
    {
        public string PackageName { get; set; } = "";
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
    }
}
