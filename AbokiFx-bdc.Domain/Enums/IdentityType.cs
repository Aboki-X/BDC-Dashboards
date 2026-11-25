using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Domain.Enums
{
    public enum IdentityType
    {
        [Display(Name = "National ID")]
        NationalId,

        [Display(Name = "Driver's License")]
        DriversLicense,

        [Display(Name = "International Passport")]
        InternationalPassport,

        [Display(Name = "Voter's Card")]
        VotersCard,

        [Display(Name = "Others")]
        Others
    }

}
