using BlockchainWebApi.Blockchain.Commands;
using BlockchainWebApi.Blockchain.Queries;
using BlockchainWebApi.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace BlockchainWebApi.Controllers
{
    [Route("api/blockchain")]
    [ApiController]
    public class BlockchainController : ControllerBase
    {
        private readonly IFetchBlockchainCommandHandler _fetchHandler;
        private readonly IGetBlockchainHistoryQueryHandler _historyHandler;

        public BlockchainController(IFetchBlockchainCommandHandler fetchHandler,
        IGetBlockchainHistoryQueryHandler historyHandler)
        {
            _fetchHandler = fetchHandler;
            _historyHandler = historyHandler;
        }

        /// <summary>
        /// Fetch blockchain data
        /// </summary>
        /// <param name="blockchain">
        /// Blockchain name (allowed: eth, btc, btc-test3, dash, ltc)
        /// </param>
        [HttpPost("{blockchain}/fetch")]
        public async Task<IActionResult> Fetch(string blockchain)
        {
            var blockchainName = blockchain.ToLower();

            var command = new FetchBlockchainCommand
            {
                BlockchainName = blockchainName
            };

            var result = await _fetchHandler.Handle(command);

            return Ok(result.ToDto());
        }

        /// <summary>
        /// Shows the history of fetched data in descending order
        /// </summary>
        /// <param name="blockchain">
        /// Blockchain name (allowed: eth, btc, btc-test3, dash, ltc)
        /// </param>
        [HttpGet("{blockchain}/history")]
        public async Task<IActionResult> GetHistory(string blockchain)
        {
            var blockchainName = blockchain.ToLower();

            var query = new GetBlockchainHistoryQuery
            {
                BlockchainName = blockchainName
            };

            var result = await _historyHandler.Handle(query);

            return Ok(result.Select(x => x.ToDto()));
        }
    }
}
