namespace BlockchainWebApi.Blockchain.Queries
{
    public class GetBlockchainHistoryQuery
    {
        public string BlockchainName { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
