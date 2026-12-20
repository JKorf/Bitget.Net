using Bitget.Net.Objects.Models;
using CryptoExchange.Net.Objects;

namespace Bitget.Net.Interfaces.Clients.UnifiedApi
{
    /// <summary>
    /// Bitget Elite Trading endpoints.
    /// </summary>
    public interface IBitgetRestClientUnifiedApiCopyFutures
    {
        /// <summary>
        /// Get Trading Pairs
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/copy-trading/public-private#get-trading-pairs" /><br />
        /// <a href="https://www.bitget.com/zh-CN/docs/catalog/copy-trading/public-private#get-trading-pairs" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/copy/futures/trading-pairs<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCopyTradingSymbol[]>> GetTradingPairsAsync(CancellationToken ct = default);
    }
}
