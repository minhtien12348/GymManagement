

namespace GymDAL.DTO
{
    public class TrainingSessionDto
    {
        public int TrainingSessionId { get; set; }      // dùng cho Update
        public int MemberId { get; set; }
        public int TrainerId { get; set; }

        public int MembershipId { get; set; }

        public DateTime SessionDate { get; set; }
        public string? Note { get; set; }
    }
}
