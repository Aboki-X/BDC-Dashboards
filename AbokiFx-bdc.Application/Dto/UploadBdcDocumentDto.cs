using System.ComponentModel.DataAnnotations;
using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Application.Dto
{
    public class UploadBdcDocumentDto
    {
        [Required(ErrorMessage = "Document type is required")]
        public DocumentType DocumentType { get; set; }

        public string? DocumentNumber { get; set; }

        [Required(ErrorMessage = "Document name is required")]
        public string DocumentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "File URL or storage path is required")]
        public string FileUrl { get; set; } = string.Empty;

        public string? FileExtension { get; set; }
        public long? FileSizeBytes { get; set; }
    }
}
