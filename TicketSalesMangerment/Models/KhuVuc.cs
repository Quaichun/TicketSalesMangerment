using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("KhuVuc")]
public partial class KhuVuc
{
    [Key]
    [Column("MaKhuVuc")] // ✅ khớp với cột hiện có trong SQL
    public int AreaID { get; set; }

    [Required]
    [StringLength(200)]
    [Column("TenKhuVuc")] // ✅ khớp với SQL cũ
    public string AreaName { get; set; }
}
