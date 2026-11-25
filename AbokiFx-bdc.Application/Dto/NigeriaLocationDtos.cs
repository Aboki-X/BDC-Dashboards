namespace AbokiFx_bdc.Application.Dto
{
    public class NigeriaStateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Capital { get; set; } = string.Empty;
        public List<NigeriaLgaDto> Lgas { get; set; } = new List<NigeriaLgaDto>();
    }

    public class NigeriaLgaDto
    {
        public int Id { get; set; }
        public int StateId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
