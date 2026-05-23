using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BimasaktiRepository.Backend.Engines
{
    public enum UserRole
    {
        Customer,
        Staff,
        Superior
    }

    public enum DocumentStatus
    {
        Pending,
        Approved,
        Rejected
    }

    [Table("users")]
    public class User
    {
        [Key]
        [Required]
        [MaxLength(100)]
        public string user_id { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string co_id { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string co_nm { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string user_nm { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string user_pass { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string email1 { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? email2 { get; set; }

        [Required]
        [MaxLength(50)]
        public string phone1 { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? phone2 { get; set; }

        [Required]
        [MaxLength(50)]
        public string job_id { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string job_nm { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string dept_id { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string dept_nm { get; set; } = string.Empty;

        [Required]
        public UserRole role { get; set; }

        [Required]
        [MaxLength(50)]
        public string status { get; set; } = "Active";

        public DateTime? last_access { get; set; }
    }

    public class Document
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

        [Required]
        [MaxLength(100)]
        public string SubmittedById { get; set; } = string.Empty;

        [ForeignKey("SubmittedById")]
        public User? SubmittedBy { get; set; }

        [MaxLength(100)]
        public string? ApprovedById { get; set; }

        [ForeignKey("ApprovedById")]
        public User? ApprovedBy { get; set; }

        [MaxLength(1000)]
        public string? Comments { get; set; }

        [Required]
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewedAt { get; set; }
    }
}
