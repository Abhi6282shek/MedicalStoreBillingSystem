using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models
{
    [Table("bills")]
    public class Bill
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [Column("customerName")]
        [JsonPropertyName("customerName")]
        public string CustomerName { get; set; } = string.Empty;

        [Column("phone")]
        [JsonPropertyName("phone")]
        public string? Phone { get; set; }

        [Column("doctorName")]
        [JsonPropertyName("doctorName")]
        public string? DoctorName { get; set; }

        [Required]
        [Column("billDate")]
        [JsonPropertyName("billDate")]
        public DateTime BillDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("total")]
        [JsonPropertyName("total")]
        public decimal Total { get; set; }

        [Column("discount")]
        [JsonPropertyName("discount")]
        public decimal Discount { get; set; } = 0;

        [Column("gst")]
        [JsonPropertyName("gst")]
        public decimal Gst { get; set; } = 0;

        [Required]
        [Column("grandTotal")]
        [JsonPropertyName("grandTotal")]
        public decimal GrandTotal { get; set; }

        [Required]
        [Column("paymentMethod")]
        [JsonPropertyName("paymentMethod")]
        public string PaymentMethod { get; set; } = "Cash";

        [JsonPropertyName("items")]
        public List<BillItem> BillItems { get; set; } = new List<BillItem>();
    }
}
