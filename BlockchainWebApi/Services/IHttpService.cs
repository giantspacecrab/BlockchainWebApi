namespace BlockchainWebApi.Services
{
    public interface IHttpService
    {
        Task<string> GetStringAsync(string url);
    }
}
