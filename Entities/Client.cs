using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace fiado_sys_back.Entities
{
    public class Client
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string FullName { get; set; }
        public string? Phone { get; set; }
        public bool IsSuspended { get; set; } = false;
        public ICollection<Debt> Debts { get; set; } = new List<Debt>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
