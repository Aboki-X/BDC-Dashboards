namespace AbokiFx_bdc.Domain.Entities
{
    public class NigeriaState
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Capital { get; set; } = string.Empty;

        public ICollection<NigeriaLga> Lgas { get; set; } = new List<NigeriaLga>();
    }

    public class NigeriaLga
    {
        public int Id { get; set; }
        public int StateId { get; set; }
        public string Name { get; set; } = string.Empty;

        public NigeriaState State { get; set; } = null!;
    }
}
