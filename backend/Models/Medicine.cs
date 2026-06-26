using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models
{
    [Table("medicines")]
    public class Medicine
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [Column("medicineName")]
        [JsonPropertyName("name")]
        public string MedicineName { get; set; } = string.Empty;

        [Required]
        [Column("category")]
        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;

        [Column("disease")]
        [JsonPropertyName("disease")]
        public string? Disease { get; set; }

        [Column("company")]
        [JsonPropertyName("company")]
        public string? Company { get; set; }

        [Column("batchNumber")]
        [JsonPropertyName("batchNumber")]
        public string? BatchNumber { get; set; }

        [Column("manufactureDate")]
        [JsonPropertyName("manufactureDate")]
        public DateTime? ManufactureDate { get; set; }

        [Column("expiryDate")]
        [JsonPropertyName("expiry")]
        public DateTime? ExpiryDate { get; set; }

        [Required]
        [Column("price")]
        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [Required]
        [Column("quantity")]
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [Column("description")]
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [Column("barcode")]
        [JsonPropertyName("barcode")]
        public string? Barcode { get; set; }

        [Column("image")]
        [JsonPropertyName("image")]
        public string? Image { get; set; }

        [Column("createdAt")]
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updatedAt")]
        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
