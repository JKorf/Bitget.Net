using Bitget.Net.Enums;
using Bitget.Net.Enums.V2;
using Bitget.Net.Objects.Models.V2;
using CryptoExchange.Net.Objects;

namespace Bitget.Net.Interfaces.Clients.SpotApiV2
{
    /// <summary>
    /// Bitget exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface IBitgetRestClientSpotApiExchangeData
    {
        /// <summary>
        /// Get the server time
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/market/market-data#get-server-time" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/market/time
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

        /// <summary>
        /// Get announcements
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/market/market-data#get-announcements" /><br />
        /// Endpoint:<br />
        /// GET api/v3/public/annoucements
        /// </para>
        /// </summary>
        /// <param name="type">["<c>annType</c>"] Filter by type</param>
        /// <param name="language">["<c>language</c>"] Language</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="cursor">["<c>cursor</c>"] Page cursor</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetAnnouncementPage>> GetAnnouncementsAsync(
            AnnouncementType? type = null,
            string? language = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            string? cursor = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get list of supported assets and their networks
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/market/market-data#get-coins" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/market/coins
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetAsset[]>> GetAssetsAsync(string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Get list of supported symbols and their trading rules
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-symbol-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/public/symbols
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetSymbol[]>> GetSymbolsAsync(string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get list of VIP levels and fee rates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-vip-fee-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/market/vip-fee-rate
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetVipFeeRate[]>> GetVipFeeRatesAsync(CancellationToken ct = default);

        /// <summary>
        /// Get tickers
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-ticker-information" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/market/tickers
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTicker[]>> GetTickersAsync(string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get order book
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-orderbook-depth" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/market/orderbook
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="mergeStep">["<c>step</c>"] Merge step</param>
        /// <param name="limit">["<c>limit</c>"] Max number of rows</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderBook>> GetOrderBookAsync(string symbol, int? mergeStep = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/market/candles
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>granularity</c>"] Kline interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetKline[]>> GetKlinesAsync(string symbol, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get historical kline data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-history-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/market/history-candles
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>granularity</c>"] Kline interval</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetKline[]>> GetHistoricalKlinesAsync(string symbol, KlineInterval interval, DateTime endTime, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get the most recent trades on the symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-recent-trades" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/market/fills
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTrade[]>> GetRecentTradesAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-market/classic-spot-market#get-market-trades" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/market/fills-history
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTrade[]>> GetTradesAsync(string symbol, DateTime? startTime = null, DateTime? endTime = null, string? idLessThan = null, int? limit = null, CancellationToken ct = default);
    }
}
