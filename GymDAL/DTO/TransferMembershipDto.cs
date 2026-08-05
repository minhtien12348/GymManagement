using System;

namespace GymDAL.DTO
{
    public class TransferMembershipDto
    {
        public int OldMemberId { get; set; }     // ID người cho
        public int NewMemberId { get; set; }     // ID người nhận
        public int OldMembershipId { get; set; } // Mã số cái thẻ tập cũ đang xài
    }
}
