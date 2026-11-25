using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Dto
{
    public class SendVerificationCodeDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
