using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace fiado_sys_back.Entities
{
    public class Debt
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [StringLength(500)]
        public string? Description { get; set; } = "";
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }
        [Required]
        [ForeignKey(nameof(clientId))]
        public int clientId { get; set; }
        public Client Client { get; set; } = null!;
    }
}
