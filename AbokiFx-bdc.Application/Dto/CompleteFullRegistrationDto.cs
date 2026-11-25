using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Dto
{
    public class CompleteFullRegistrationDto
    {
        [Required(ErrorMessage = "Tax Identification Number (TIN) is required")]
        public string Tin { get; set; } = string.Empty;

        [Required(ErrorMessage = "CAC Registration Number is required")]
        public string CacRegistrationNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "CAC Document (Certificate or Status Report) URL or file is required")]
        public string CacDocumentUrl { get; set; } = string.Empty;

        public string? CacDocumentFileName { get; set; }

        public string? TinDocumentUrl { get; set; }

        public string? TinDocumentFileName { get; set; }
    }
}
