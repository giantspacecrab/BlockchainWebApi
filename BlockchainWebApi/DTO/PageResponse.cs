namespace BlockchainWebApi.DTO
{
    public class PageResponse<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<T> Data { get; set; }
    }
}
