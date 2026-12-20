using Bitget.Net.Enums.V2;
using Bitget.Net.Objects.Models;
using Bitget.Net.Objects.Models.V2;
using CryptoExchange.Net.Objects;

namespace Bitget.Net.Interfaces.Clients.SpotApiV2
{
    /// <summary>
    /// Bitget margin endpoints
    /// </summary>
    public interface IBitgetRestClientSpotApiMargin
    {
        /// <summary>
        /// Get margin symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-common/classic-margin-common#get-support-currencies" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/currencies
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMarginSymbol[]>> GetMarginSymbolsAsync(CancellationToken ct = default);

        /// <summary>
        /// Get interest rate
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-common/classic-margin-common#get-the-leverage-interest-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/interest-rate-record
        /// </para>
        /// </summary>
        /// <param name="asset">Asset name</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetInterestRate>> GetInterestRatesAsync(string asset, CancellationToken ct = default);

        /// <summary>
        /// Get cross margin borrow history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-record/classic-margin-cross-record#get-cross-borrow-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/borrow-history
        /// </para>
        /// </summary>
        /// <param name="loanId">Filter by loanId</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossBorrowHistory>>> GetCrossBorrowHistoryAsync(string? loanId = null,
            string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null, 
            CancellationToken ct = default);

        /// <summary>
        /// Get cross margin repay history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-record/classic-margin-cross-record#get-cross-repay-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/repay-history
        /// </para>
        /// </summary>
        /// <param name="repayId">Filter by repayId</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossRepayHistory>>> GetCrossRepayHistoryAsync(string? repayId = null,
            string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get cross margin interest history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-record/classic-margin-cross-record#get-cross-interest-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/interest-history
        /// </para>
        /// </summary>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossInterest>>> GetCrossInterestHistoryAsync(string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get cross margin liquidation history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-record/classic-margin-cross-record#get-cross-liquidation-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/liquidation-history
        /// </para>
        /// </summary>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossLiquidation>>> GetCrossLiquidationHistoryAsync(
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null, 
            CancellationToken ct = default);

        /// <summary>
        /// Get cross margin financial history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-record/classic-margin-cross-record#get-cross-financial-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/financial-records
        /// </para>
        /// </summary>
        /// <param name="marginType">Filter by margin type</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossFinancial>>> GetCrossFinancialHistoryAsync(
            MarginType? marginType = null,
            string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get cross margin balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#get-cross-account-assets" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/account/assets
        /// </para>
        /// </summary>
        /// <param name="asset">Filter by asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossBalance[]>> GetCrossBalancesAsync(string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Cross margin borrow
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#cross-borrow" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/crossed/account/borrow
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="quantity">Quantity to borrow</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossBorrowResult>> CrossBorrowAsync(string asset, decimal quantity, string clientOrderId, CancellationToken ct = default);

        /// <summary>
        /// Cross margin repay
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#cross-repay" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/crossed/account/repay
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="quantity">Quantity to repay</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossRepayResult>> CrossRepayAsync(string asset, decimal quantity, CancellationToken ct = default);

        /// <summary>
        /// Get cross margin risk rate
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#get-cross-risk-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/account/risk-rate
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossRiskRate>> GetCrossRiskRateAsync(CancellationToken ct = default);

        /// <summary>
        /// Get cross margin max borrowable amount
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#get-cross-max-borrowable" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/account/max-borrowable-amount
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossMaxBorrowable>> GetCrossMaxBorrowableAsync(string asset, CancellationToken ct = default);

        /// <summary>
        /// Get cross margin max transferable amount
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#get-cross-max-transferable" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/account/max-transfer-out-amount
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossMaxTransferable>> GetCrossMaxTransferableAsync(string asset, CancellationToken ct = default);

        /// <summary>
        /// Get cross margin interest rates and borrow limits
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#get-cross-interest-rate-and-max-borrowable" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/interest-rate-and-limit
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossInterestLimit[]>> GetCrossInterestAndLimitAsync(string asset, CancellationToken ct = default);

        /// <summary>
        /// Get cross margin tier configuration
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#get-cross-tier-configuration" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/tier-data
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossTierConfig[]>> GetCrossTierConfigAsync(string asset, CancellationToken ct = default);

        /// <summary>
        /// Cross margin flash repay
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#cross-flash-repay" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/crossed/account/flash-repay
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`. If not provided cross margin account will be fully repaid.</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossFlashRepayResult>> CrossFlashRepayAsync(string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Get flash repayment statuses
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-account/classic-margin-cross-account#get-cross-flash-repay-result" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/crossed/account/query-flash-repay-status
        /// </para>
        /// </summary>
        /// <param name="ids">Ids to retrieve</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossFlashRepayStatus[]>> GetCrossFlashRepayStatusAsync(string ids, CancellationToken ct = default);

        /// <summary>
        /// Place a new cross margin order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-trade/classic-margin-cross-trade#cross-place-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/crossed/place-order
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="loanType">Loan type</param>
        /// <param name="orderSide">Order side</param>
        /// <param name="orderType">Order type</param>
        /// <param name="timeInForce">Time in force</param>
        /// <param name="price">Limit price</param>
        /// <param name="quantity">Quantity, not valid for market buy orders (use quoteQuantity)</param>
        /// <param name="quoteQuantity">Quantity in quote asset, for market buy orders</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="selfTradePreventionMode">Self trade prevention mode</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderId>> PlaceCrossOrderAsync(
            string symbol,
            LoanType loanType,
            OrderSide orderSide,
            OrderType orderType,
            TimeInForce timeInForce,
            decimal? price = null,
            decimal? quantity = null,
            string? quoteQuantity = null,
            string? clientOrderId = null,
            SelfTradePreventionMode? selfTradePreventionMode = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place multiple new orders in a single call
        /// </summary>
        /// <param name="symbol">Symbol name</param>
        /// <param name="requests">Order requests</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderResult[]>> PlaceMultipleCrossOrdersAsync(
            string symbol,
            IEnumerable<BitgetCrossOrderRequest> requests,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel cross margin order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-trade/classic-margin-cross-trade#cross-cancel-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/crossed/cancel-order
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">Client order id, either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderId>> CancelCrossOrderAsync(string symbol, string? orderId = null, string? clientOrderId = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel multiple orders in a single call
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-trade/classic-margin-cross-trade#cross-batch-cancel-orders" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/crossed/batch-cancel-order
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orders">Orders to cancel</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderMultipleResult>> CancelMultipleCrossOrdersAsync(
            string symbol,
            IEnumerable<BitgetCancelOrderRequest> orders,
            CancellationToken ct = default);

        /// <summary>
        /// Get cross margin open orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-trade/classic-margin-cross-trade#get-cross-current-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/open-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Filter by order id</param>
        /// <param name="clientOrderId">Filter by client order id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossOrder>>> GetCrossOpenOrdersAsync(string symbol, string? orderId = null, string? clientOrderId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get closed cross margin orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-trade/classic-margin-cross-trade#get-cross-history-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/history-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Filter by order id</param>
        /// <param name="enterPointSource">Filter by entry point</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossOrder>>> GetCrossClosedOrdersAsync(string symbol, string? orderId = null, string? enterPointSource = null, string? clientOrderId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get cross margin user trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-trade/classic-margin-cross-trade#get-cross-order-fills" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/fills
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Filter by order id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossUserTrade>>> GetCrossUserTradesAsync(string symbol, string? orderId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get cross margin liquidation history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-cross-trade/classic-margin-cross-trade#get-cross-liquidation-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/crossed/liquidation-order
        /// </para>
        /// </summary>
        /// <param name="symbol">Filter by symbol</param>
        /// <param name="type">Filter by type</param>
        /// <param name="fromAsset">From asset (only for Swap type)</param>
        /// <param name="toAsset">To asset (only for Swap type)</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossLiquidationOrder>>> GetCrossLiquidationOrdersAsync(string? symbol = null, LiquidationType? type = null, string? fromAsset = null, string? toAsset = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);


        /// <summary>
        /// Get Isolated margin borrow history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-record/classic-margin-isolated-record#get-isolated-borrow-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/borrow-history
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="loanId">Filter by loanId</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetIsolatedBorrowHistory>>> GetIsolatedBorrowHistoryAsync(
            string symbol,
            string? loanId = null,
            string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Isolated margin repay history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-record/classic-margin-isolated-record#get-isolated-repayment-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/repay-history
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="repayId">Filter by repayId</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetIsolatedRepayHistory>>> GetIsolatedRepayHistoryAsync(
            string symbol,
            string? repayId = null,
            string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Isolated margin interest history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-record/classic-margin-isolated-record#get-isolated-interest-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/interest-history
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetIsolatedInterest>>> GetIsolatedInterestHistoryAsync(
            string symbol,
            string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Isolated margin liquidation history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-record/classic-margin-isolated-record#get-isolated-liquidation-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/liquidation-history
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetIsolatedLiquidation>>> GetIsolatedLiquidationHistoryAsync(
            string symbol,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Isolated margin financial history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-record/classic-margin-isolated-record#get-isolated-financial-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/financial-records
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="marginType">Filter by margin type</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">return results less than this id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetIsolatedFinancial>>> GetIsolatedFinancialHistoryAsync(
            string symbol,
            MarginType? marginType = null,
            string? asset = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? idLessThan = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Isolated margin balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#get-isolated-account-asset" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/account/assets
        /// </para>
        /// </summary>
        /// <param name="asset">Filter by asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedBalance[]>> GetIsolatedBalancesAsync(string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Isolated margin borrow
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#isolated-borrow" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/isolated/account/borrow
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="quantity">Quantity to borrow</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedBorrowResult>> IsolatedBorrowAsync(string symbol, string asset, decimal quantity, string clientOrderId, CancellationToken ct = default);

        /// <summary>
        /// Isolated margin repay
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#isolated-repay" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/isolated/account/repay
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="quantity">Quantity to repay</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedRepayResult>> IsolatedRepayAsync(string asset, decimal quantity, CancellationToken ct = default);

        /// <summary>
        /// Get Isolated margin risk rate
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#get-isolated-risk-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/account/risk-rate
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedRiskRate[]>> GetIsolatedRiskRateAsync(CancellationToken ct = default);

        /// <summary>
        /// Get isolated margin interest rates and limits
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#get-isolated-interest-rate-and-max-borrowable" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/interest-rate-and-limit
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedInterestLimit[]>> GetIsolatedInterestAndLimitAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get isolated margin tier configuration
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#get-isolated-tier-configuration" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/tier-data
        /// </para>
        /// </summary>
        /// <param name="symbol">The asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedTierConfig[]>> GetIsolatedTierConfigAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get isolated margin max borrowable
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#get-isolated-max-borrowable" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/account/max-borrowable-amount
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedMaxBorrowable>> GetIsolatedMaxBorrowableAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get isolated margin max transferable
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#get-isolated-max-transferable" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/account/max-transfer-out-amount
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedMaxTransferable>> GetIsolatedMaxTransferableAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Isolated margin flash repay
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#isolated-flash-repay" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/isolated/account/flash-repay
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols to repay. If not provided all isolated symbols will be repayed.</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetIsolatedFlashRepayResult[]>> IsolatedFlashRepayAsync(IEnumerable<string>? symbols = null, CancellationToken ct = default);

        /// <summary>
        /// Get flash repayment statuses
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-account/classic-margin-isolated-account#query-isolated-flash-repayment-result" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/isolated/account/query-flash-repay-status
        /// </para>
        /// </summary>
        /// <param name="ids">Ids to retrieve</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetCrossFlashRepayStatus[]>> GetIsolatedFlashRepayStatusAsync(string ids, CancellationToken ct = default);

        /// <summary>
        /// Place a new isolated margin order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-trade/classic-margin-isolated-trade#isolated-place-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/isolated/place-order
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="loanType">Loan type</param>
        /// <param name="orderSide">Order side</param>
        /// <param name="orderType">Order type</param>
        /// <param name="timeInForce">Time in force</param>
        /// <param name="price">Limit price</param>
        /// <param name="quantity">Quantity, not valid for market buy orders (use quoteQuantity)</param>
        /// <param name="quoteQuantity">Quantity in quote asset, for market buy orders</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="selfTradePreventionMode">Self trade prevention mode</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderId>> PlaceIsolatedOrderAsync(
            string symbol,
            LoanType loanType,
            OrderSide orderSide,
            OrderType orderType,
            TimeInForce timeInForce,
            decimal? price = null,
            decimal? quantity = null,
            string? quoteQuantity = null,
            string? clientOrderId = null,
            SelfTradePreventionMode? selfTradePreventionMode = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place multiple new isolated margin orders in a single call
        /// </summary>
        /// <param name="symbol">Symbol name</param>
        /// <param name="requests">Order requests</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderResult[]>> PlaceMultipleIsolatedOrdersAsync(
            string symbol,
            IEnumerable<BitgetCrossOrderRequest> requests,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel isolated margin order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-trade/classic-margin-isolated-trade#isolated-cancel-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/isolated/cancel-order
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">Client order id, either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderId>> CancelIsolatedOrderAsync(string symbol, string? orderId = null, string? clientOrderId = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel multiple isolated orders in a single call
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-trade/classic-margin-isolated-trade#cancel-isolated-orders-in-batch" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/margin/isolated/batch-cancel-order
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orders">Orders to cancel</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetOrderMultipleResult>> CancelMultipleIsolatedOrdersAsync(
            string symbol,
            IEnumerable<BitgetCancelOrderRequest> orders,
            CancellationToken ct = default);

        /// <summary>
        /// Get isolated margin open orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-trade/classic-margin-isolated-trade#get-isolated-current-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/open-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Filter by order id</param>
        /// <param name="clientOrderId">Filter by client order id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossOrder>>> GetIsolatedOpenOrdersAsync(string symbol, string? orderId = null, string? clientOrderId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get closed isolated margin orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-trade/classic-margin-isolated-trade#get-isolated-orders-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/history-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Filter by order id</param>
        /// <param name="enterPointSource">Filter by entry point</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossOrder>>> GetIsolatedClosedOrdersAsync(string symbol, string? orderId = null, string? enterPointSource = null, string? clientOrderId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get isolated margin user trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-trade/classic-margin-isolated-trade#get-isolated-order-fills" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/fills
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">Filter by order id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossUserTrade>>> GetIsolatedUserTradesAsync(string symbol, string? orderId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get isolated margin liquidation history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-margin-isolated-trade/classic-margin-isolated-trade#get-isolated-liquidation-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/margin/isolated/liquidation-order
        /// </para>
        /// </summary>
        /// <param name="symbol">Filter by symbol</param>
        /// <param name="type">Filter by type</param>
        /// <param name="fromAsset">From asset (only for Swap type)</param>
        /// <param name="toAsset">To asset (only for Swap type)</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="limit">Max number of results</param>
        /// <param name="idLessThan">Return results with id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetMinMaxResult<BitgetCrossLiquidationOrder>>> GetIsolatedLiquidationOrdersAsync(string? symbol = null, LiquidationType? type = null, string? fromAsset = null, string? toAsset = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

    }
}
