using BlockchainWebApi.DTO;
using System.Net.Http.Json;

namespace BlockchainWebApi.IntegrationTests.Functional
{

    public class BlockchainWebApiTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public BlockchainWebApiTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Fetch_ReturnsOk()
        {
            var response = await _client.PostAsync("/api/blockchain/eth/fetch", null);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
        }

        [Fact]
        public async Task GetHistory_ReturnsData()
        {
            await _client.PostAsync("/api/blockchain/eth/fetch", null);

            var response = await _client.GetAsync("/api/blockchain/eth/history?page=1&pageSize=10");

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PageResponse<BlockchainResponseDto>>();

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Fetch_Invalid_Blockchain_ReturnsBadRequest()
        {
            var response = await _client.PostAsync("/api/blockchain/invalid/fetch", null);

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
