using BlockchainWebApi.Models;

namespace BlockchainWebApi.Repositories
{
    public interface IBlockchainRepository
    {
        Task AddAsync(BlockchainData data);
        Task<List<BlockchainData>> GetByBlockchainAsync(string blockchainName, int page, int pageSize);
    }
}
