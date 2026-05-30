using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Bắt buộc phải thêm dòng này

namespace BusinessObjects
{
    [Table("AccountMember")] // Ép cứng tên bảng trong database (không có chữ s)
    public partial class AccountMember
    {
        [Key]
        public string MemberId { get; set; } = null!;
        public string MemberPassword { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? EmailAddress { get; set; }
        public int? MemberRole { get; set; }

        // (Nếu có các phần khác thì giữ nguyên)
    }
}