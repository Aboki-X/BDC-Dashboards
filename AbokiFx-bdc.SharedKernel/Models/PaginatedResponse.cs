namespace AbokiFx_bdc.SharedKernel
{
    public class PaginatedResponse<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);
        public List<T> Data { get; set; } = new();
        public string Message { get; set; }
        public bool Succeeded { get; set; } = true;
        public int Code { get; set; }
    }
}
