using Bitget.Net.Interfaces.Clients;
using Bitget.Net.Interfaces.Clients.FuturesApiV2;
using Bitget.Net.Interfaces.Clients.SpotApiV2;
using Bitget.Net.Interfaces.Clients.UnifiedApi;
using Bitget.Net.Objects.Options;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Options;

namespace Bitget.Net.Clients
{
    /// <inheritdoc />
    public class BitgetSharedApiClient : SharedApiClientBase, IBitgetSharedApiClient
    {
        /// <inheritdoc />
        public IBitgetRestClientSpotSharedApi SpotRest { get; }
        /// <inheritdoc />
        public IBitgetRestClientFuturesSharedApi FuturesRest { get; }
        /// <inheritdoc />
        public IBitgetSocketClientSpotSharedApi SpotSocket { get; }
        /// <inheritdoc />
        public IBitgetSocketClientFuturesSharedApi FuturesSocket { get; }
        /// <inheritdoc />
        public IBitgetRestClientUnifiedSharedApi UnifiedRest { get; }
        /// <inheritdoc />
        public IBitgetSocketClientUnifiedSharedApi UnifiedSocket { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public BitgetSharedApiClient(
            IBitgetRestClient restClient,
            IBitgetSocketClient socketClient,
            IOptions<BitgetOptions> options)
            : base(options.Value.SharedApi.PreferredTransport,
                restClient.SpotApiV2.SharedApi,
                socketClient.SpotApiV2.SharedApi,
                restClient.FuturesApiV2.SharedApi,
                socketClient.FuturesApiV2.SharedApi,
                restClient.UnifiedApi.SharedApi,
                socketClient.UnifiedApi.SharedApi
                )
        {
            SpotRest = restClient.SpotApiV2.SharedApi;
            FuturesRest = restClient.FuturesApiV2.SharedApi;
            SpotSocket = socketClient.SpotApiV2.SharedApi;
            FuturesSocket = socketClient.FuturesApiV2.SharedApi;
            UnifiedRest = restClient.UnifiedApi.SharedApi;
            UnifiedSocket = socketClient.UnifiedApi.SharedApi;
        }
    }
}
