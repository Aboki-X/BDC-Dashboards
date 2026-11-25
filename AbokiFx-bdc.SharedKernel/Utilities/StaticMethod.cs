namespace AbokiFx_bdc.SharedKernel.Utilities
{
    public static class StaticMethod
    {
        public static string GenerateWalletNumber()
        {
            return $"WAL{DateTime.UtcNow:yyMMddHHmmssfff}{new Random().Next(100, 999)}";
        }

    }
}
