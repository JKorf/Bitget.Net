using Bitget.Net.Enums;
using Bitget.Net.Enums.V2;
using Bitget.Net.Objects.Models.V2;
using CryptoExchange.Net.Objects;

namespace Bitget.Net.Interfaces.Clients.FuturesApiV2
{
    /// <summary>
    /// Bitget exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface IBitgetRestClientFuturesApiExchangeData
    {
        /// <summary>
        /// Get the server time
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-common-public/classic-common#get-server-time" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/public/time
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

        /// <summary>
        /// Get list of contracts
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-contract-config" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/contracts
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetContract[]>> GetContractsAsync(BitgetProductTypeV2 productType, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get list of VIP levels and fee rates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#vip-fee-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/vip-fee-rate
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetVipFeeRate[]>> GetVipFeeRatesAsync(CancellationToken ct = default);

        /// <summary>
        /// Get futures order book
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-merge-market-depth" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/merge-depth
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="mergeStep">["<c>precision</c>"] Merge step</param>
        /// <param name="limit">["<c>limit</c>"] The book depth, 1, 5, 15, 50, 100 or -1. -1 will request the max gear of the symbol</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesOrderBook>> GetOrderBookAsync(BitgetProductTypeV2 productType, string symbol, int? mergeStep = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get futures ticker
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-ticker" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/ticker
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesTicker>> GetTickerAsync(BitgetProductTypeV2 productType, string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get all futures tickers
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-all-tickers" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/tickers
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesTicker[]>> GetTickersAsync(BitgetProductTypeV2 productType, CancellationToken ct = default);

        /// <summary>
        /// Get recent trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-recent-transactions" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/fills
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTrade[]>> GetRecentTradesAsync(BitgetProductTypeV2 productType, string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-history-transactions" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/fills-history
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTrade[]>> GetTradesAsync(BitgetProductTypeV2 productType, string symbol, DateTime? startTime = null, DateTime? endTime = null, string? idLessThan = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/candles
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>granularity</c>"] Kline interval</param>
        /// <param name="klineType">["<c>kLineType</c>"] Price type</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesKline[]>> GetKlinesAsync(BitgetProductTypeV2 productType, string symbol, BitgetFuturesKlineInterval interval, Enums.V2.KlineType? klineType = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get historical market price kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-historical-candlestick" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/history-candles
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>granularity</c>"] Kline interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesKline[]>> GetHistoricalKlinesAsync(BitgetProductTypeV2 productType, string symbol, BitgetFuturesKlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get historical index price kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-historical-index-price-candlestick" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/history-index-candles
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>granularity</c>"] Kline interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesKline[]>> GetHistoricalIndexPriceKlinesAsync(BitgetProductTypeV2 productType, string symbol, BitgetFuturesKlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get historical mark price kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-historical-mark-price-candlestick" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/history-mark-candles
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>granularity</c>"] Kline interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesKline[]>> GetHistoricalMarkPriceKlinesAsync(BitgetProductTypeV2 productType, string symbol, BitgetFuturesKlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get open interest
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-open-interest" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/open-interest
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOpenInterest>> GetOpenInterestAsync(BitgetProductTypeV2 productType, string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get next funding time
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-next-funding-time" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/funding-time
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFundingTime>> GetNextFundingTimeAsync(BitgetProductTypeV2 productType, string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get prices
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-mark-index-market-prices" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/symbol-price
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFuturesPrices>> GetPricesAsync(BitgetProductTypeV2 productType, string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get historical funding rate
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-historical-funding-rates" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/history-fund-rate
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="pageSize">["<c>pageSize</c>"] Page size</param>
        /// <param name="page">["<c>pageNo</c>"] Page number</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetFundingRate[]>> GetHistoricalFundingRateAsync(BitgetProductTypeV2 productType, string symbol, int? pageSize = null, int? page = null, CancellationToken ct = default);

        /// <summary>
        /// Get current funding rate for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-current-funding-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/current-fund-rate
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetCurrentFundingRate>> GetFundingRateAsync(BitgetProductTypeV2 productType, string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get current funding rate for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-current-funding-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/current-fund-rate
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetCurrentFundingRate[]>> GetFundingRatesAsync(BitgetProductTypeV2 productType, CancellationToken ct = default);

        /// <summary>
        /// Get position tiers
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-position/classic-contract-position#get-position-tier" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/query-position-lever
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetPositionTier[]>> GetPositionTiersAsync(BitgetProductTypeV2 productType, string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get contracts notional position value limits
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-contract-market/classic-contract-market#get-contract-oi-limit" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/mix/market/oi-limit
        /// </para>
        /// </summary>
        /// <param name="productType">["<c>productType</c>"] Product type</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOiLimit[]>> GetOiLimitsAsync(BitgetProductTypeV2 productType, string? symbol = null, CancellationToken ct = default);
    }
}
