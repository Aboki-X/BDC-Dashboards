using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Dto
{
    public class NigeriaStateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class SaveNigeriaStateDto
    {
        [Required(ErrorMessage = "State name is required")]
        public string Name { get; set; } = string.Empty;
    }
}
