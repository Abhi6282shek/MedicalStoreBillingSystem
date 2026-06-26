using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models
{
    [Table("billitems")]
    public class BillItem
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [Column("billId")]
        [JsonPropertyName("billId")]
        public int BillId { get; set; }

        [Required]
        [Column("medicineId")]
        [JsonPropertyName("medicineId")]
        public int MedicineId { get; set; }

        [Required]
        [Column("quantity")]
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [Required]
        [Column("price")]
        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [Required]
        [Column("total")]
        [JsonPropertyName("total")]
        public decimal Total { get; set; }

        [ForeignKey("MedicineId")]
        [JsonPropertyName("medicine")]
        public Medicine? Medicine { get; set; }
    }
}
