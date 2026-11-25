using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Dto
{
    public class VerifyVerificationCodeDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Code { get; set; }
    }
}
