using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Application.Dto
{
    public class BdcDocumentDto
    {
        public string Id { get; set; } = string.Empty;
        public string CompanyId { get; set; } = string.Empty;
        public DocumentType DocumentType { get; set; }
        public string DocumentTypeName => DocumentType.ToString();
        public string? DocumentNumber { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public DocumentVerificationStatus Status { get; set; }
        public string StatusName => Status.ToString();
        public string? RejectionReason { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
