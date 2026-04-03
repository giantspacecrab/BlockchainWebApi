using BlockchainWebApi.Models;

namespace BlockchainWebApi.Blockchain.Queries
{
    public interface IGetBlockchainHistoryQueryHandler
    {
        Task<List<BlockchainData>> Handle(GetBlockchainHistoryQuery query);
    }
}
