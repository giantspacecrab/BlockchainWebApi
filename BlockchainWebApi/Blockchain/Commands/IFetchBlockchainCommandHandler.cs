using BlockchainWebApi.Models;

namespace BlockchainWebApi.Blockchain.Commands
{
    public interface IFetchBlockchainCommandHandler
    {
        Task<BlockchainData> Handle(FetchBlockchainCommand command);
    }
}
