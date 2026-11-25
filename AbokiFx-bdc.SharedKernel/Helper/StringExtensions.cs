namespace TechArt
{
    public static class StringExtensions
    {
        public static string GenerateRef(this string? prefix)
        {
            var id = Guid.NewGuid().ToString("N");
            return string.IsNullOrEmpty(prefix) ? $"REF_{id[..16]}" : $"{prefix}_{id[..16]}";
        }
    }
}
