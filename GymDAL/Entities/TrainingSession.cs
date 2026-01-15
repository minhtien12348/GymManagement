using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDAL.Entities
{
    public class TrainingSession
    {
        public int TrainingSessionId { get; set; }

        public int MemberId { get; set; }
        public int TrainerId { get; set; }

        public int MembershipId { get; set; }

        public DateTime SessionDate { get; set; }
        public string? Note { get; set; } //?: cho phép null cũng được

        public Member Member { get; set; } = null!;
        public Trainer Trainer { get; set; } = null!;

        public Membership Membership { get; set; } = null!;
    }
}
