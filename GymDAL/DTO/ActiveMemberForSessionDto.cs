namespace GymDAL.DTO
{

    //Danh sách hội viên hợp lệ để thêm lịch tập
    public class ActiveMemberForSessionDto
    {
        public int MemberId { get; set; }        // để thêm lịch
        public int MembershipId { get; set; }    // gắn lịch vào gói
        public string MemberName { get; set; } = "";  // hiển thị
        public string PackageName { get; set; } = ""; // hiện label
        public DateTime EndDate { get; set; }    // khóa DateTimePicker

        public string Display => MemberName;     // ComboBox dùng
    }

}
