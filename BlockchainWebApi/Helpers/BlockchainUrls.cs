namespace BlockchainWebApi.Helpers
{
    public static class BlockchainUrls
    {
        private static readonly Dictionary<string, string> Urls = new()
        {
            { "eth", "https://api.blockcypher.com/v1/eth/main" },
            { "btc", "https://api.blockcypher.com/v1/btc/main" },
            { "btc-test3", "https://api.blockcypher.com/v1/btc/test3" },
            { "dash", "https://api.blockcypher.com/v1/dash/main" },
            { "ltc", "https://api.blockcypher.com/v1/ltc/main" },
        };

        private static readonly IReadOnlyList<string> _validNames = Urls.Keys.OrderBy(x => x).ToList();

        public static bool IsValid(string blockchain)
        {
            return Urls.ContainsKey(blockchain.ToLower());
        }

        public static IReadOnlyList<string> GetValidNames()
        {
            return _validNames;
        }

        public static string GetUrl(string blockchain)
        {
            if (!Urls.TryGetValue(blockchain.ToLower(), out var url))
            {
                throw new ArgumentException("Unsupported blockchain");
            }

            return url;
        }
    }
}
