using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymAPP.Common
{
    public static class AppSession
    {
        public static string Username { get; set; } = "";
        public static string Role { get; set; } = ""; // Admin / Staff
    }
}
