using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcDocument
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public DocumentType DocumentType { get; set; } // e.g. CacCertificate, TinCertificate, CacStatusReport, CbnLicense
        public string? DocumentNumber { get; set; } // e.g. CAC RC Number, TIN
        public string DocumentName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string? FileExtension { get; set; }
        public long? FileSizeBytes { get; set; }

        public DocumentVerificationStatus Status { get; set; } = DocumentVerificationStatus.Pending;
        public string? RejectionReason { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DateTime? VerifiedAt { get; set; }
        public string? VerifiedByUserId { get; set; }
    }
}
