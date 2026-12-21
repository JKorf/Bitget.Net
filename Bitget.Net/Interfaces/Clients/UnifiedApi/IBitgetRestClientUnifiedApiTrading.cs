using Bitget.Net.Objects.Models.V2;
using Bitget.Net.Enums.Uta;
using CryptoExchange.Net.Objects;
using Bitget.Net.Objects.Models;
using Bitget.Net.Enums.V2;

namespace Bitget.Net.Interfaces.Clients.UnifiedApi
{
    /// <summary>
    /// Bitget trading endpoints, placing and managing orders.
    /// </summary>
    public interface IBitgetRestClientUnifiedApiTrading
    {
        /// <summary>
        /// Place a new order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#place-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/place-order<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="orderType">["<c>orderType</c>"] Order type</param>
        /// <param name="quantity">["<c>qty</c>"] Quantity. In quote asset for market buy orders</param>
        /// <param name="price">["<c>price</c>"] Order limit price</param>
        /// <param name="timeInForce">["<c>timeInForce</c>"] Time in force</param>
        /// <param name="positionSide">["<c>posSide</c>"] Position side</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id</param>
        /// <param name="reduceOnly">["<c>reduceOnly</c>"] Reduce only</param>
        /// <param name="stpMode">["<c>stpMode</c>"] Stp mode</param>
        /// <param name="tpTriggerBy">["<c>tpTriggerBy</c>"] Take profit trigger type</param>
        /// <param name="slTriggerBy">["<c>slTriggerBy</c>"] Stop loss trigger type</param>
        /// <param name="tpTriggerPrice">["<c>takeProfit</c>"] Take profit trigger price</param>
        /// <param name="slTriggerPrice">["<c>stopLoss</c>"] Stop loss trigger price</param>
        /// <param name="tpOrderType">["<c>tpOrderType</c>"] Take profit order type</param>
        /// <param name="slOrderType">["<c>slOrderType</c>"] Stop loss order type</param>
        /// <param name="tpLimitPrice">["<c>tpLimitPrice</c>"] Take profit limit price</param>
        /// <param name="slLimitPrice">["<c>slLimitPrice</c>"] Stop loss limit price</param>
        /// <param name="marginMode">["<c>marginMode</c>"] Margin mode</param>
        /// <param name="autoBorrow">["<c>autoBorrow</c>"] Whether to automatically borrow funds for Spot orders</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrderResult>> PlaceOrderAsync(
            ProductCategory category,
            string symbol,
            OrderSide side,
            OrderType orderType,
            decimal quantity,
            decimal? price = null,
            TimeInForce? timeInForce = null,
            PositionSide? positionSide = null,
            string? clientOrderId = null,
            bool? reduceOnly = null,
            StpMode? stpMode = null,
            PriceTriggerType? tpTriggerBy = null,
            PriceTriggerType? slTriggerBy = null,
            decimal? tpTriggerPrice = null,
            decimal? slTriggerPrice = null,
            OrderType? tpOrderType = null,
            OrderType? slOrderType = null,
            decimal? tpLimitPrice = null,
            decimal? slLimitPrice = null,
            MarginMode? marginMode = null,
            bool? autoBorrow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Edit an open order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#modify-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/modify-order<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol </param>
        /// <param name="orderId">["<c>orderId</c>"] Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id, either this or orderId should be provided</param>
        /// <param name="quantity">["<c>qty</c>"] New quantity</param>
        /// <param name="price">["<c>price</c>"] New price</param>
        /// <param name="autoCancel">["<c>autoCancel</c>"] Will the original order be canceled if the order modification fails</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrderResult>> EditOrderAsync(
            ProductCategory category,
            string symbol,
            string? orderId = null,
            string? clientOrderId = null,
            decimal? quantity = null,
            decimal? price = null,
            bool? autoCancel = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel an open order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#cancel-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/cancel-order<br />
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderId</c>"] Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id, either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrderResult>> CancelOrderAsync(
            string? orderId = null,
            string? clientOrderId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel all orders matching the parameters
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#cancel-all-orders" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/cancel-symbol-order<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaBatchResult[]>> CancelAllOrdersAsync(
            ProductCategory category,
            string? symbol = null,
            CancellationToken ct = default);

        /// <summary>
        /// Start, renew or disable automatic cancellation of all open orders on the unified account.
        /// Each call replaces the previous countdown. Bitget may require separate approval for this endpoint.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#countdown-cancel-all" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/countdown-cancel-all<br />
        /// </para>
        /// </summary>
        /// <param name="countdownSeconds">["<c>countdown</c>"] 5 to 60 seconds, or zero to disable without cancelling orders.</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The exchange request time in UTC.</returns>
        Task<HttpResult<DateTime>> CountdownCancelAllAsync(int countdownSeconds, CancellationToken ct = default);

        /// <summary>
        /// 
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/position-management#close-all-positions" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/close-positions<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="positionSide">["<c>posSide</c>"] Position side</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaBatchResult[]>> ClosePositionsAsync(
            ProductCategory category,
            string? symbol = null,
            PositionSide? positionSide = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get order by id
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#get-order-details" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trade/order-info<br />
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderId</c>"] Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id, either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrder>> GetOrderAsync(
            string? orderId = null,
            string? clientOrderId = null,
            CancellationToken ct = default);

        /// <summary>
        /// 
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#get-open-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trade/unfilled-orders<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 100</param>
        /// <param name="cursor">["<c>cursor</c>"] Pagination cursor</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrders>> GetOpenOrdersAsync(
            ProductCategory? category = null,
            string? symbol = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? cursor = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get order history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#get-order-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trade/history-orders<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 100</param>
        /// <param name="cursor">["<c>cursor</c>"] Pagination cursor</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrders>> GetClosedOrdersAsync(
            ProductCategory category,
            string? symbol = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? cursor = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get user trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/order-management#get-fill-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trade/fills<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="cursor">["<c>cursor</c>"] Pagination cursor</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaUserTrades>> GetUserTradesAsync(
            ProductCategory? category = null,
            string? orderId = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? cursor = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get open positions
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/position-management#get-position-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/position/current-position<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Product category</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="positionSide">["<c>posSide</c>"] Filter by position side</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaPosition[]>> GetPositionsAsync(
            ProductCategory category,
            string? symbol = null,
            PositionSide? positionSide = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get position history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/position-management#get-positions-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/position/history-position<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 100</param>
        /// <param name="cursor">["<c>cursor</c>"] Pagination cursor</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaPositionHistory>> GetPositionHistoryAsync(
            ProductCategory category,
            string? symbol = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? cursor = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get ADL ranking
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/position-management#get-position-adl-rank" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/position/adlRank<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaAdlRank[]>> GetPositionAdlRankAsync(CancellationToken ct = default);

        /// <summary>
        /// Get max open available
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/position-management#get-max-open-available" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/account/max-open-available<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="orderType">["<c>orderType</c>"] Order type</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="quantity">["<c>size</c>"] Order quantity</param>
        /// <param name="price">["<c>price</c>"] Order price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaMaxOpenAvailable>> GetMaxOpenAvailableAsync(
            ProductCategory category,
            string symbol,
            OrderType orderType,
            OrderSide side,
            decimal quantity,
            decimal? price = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place a new strategy order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/strategy-trading#place-strategy-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/place-strategy-order<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="type">["<c>type</c>"] Type of strategy order</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id</param>
        /// <param name="tpslMode">["<c>tpslMode</c>"] TP/SL mode</param>
        /// <param name="quantity">["<c>qty</c>"] Order quantity</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="positionSide">["<c>posSide</c>"] Position side</param>
        /// <param name="reduceOnly">["<c>reduceOnly</c>"] Reduce only</param>
        /// <param name="tpTriggerBy">["<c>tpTriggerBy</c>"] Take profit trigger by</param>
        /// <param name="slTriggerBy">["<c>slTriggerBy</c>"] Stop loss trigger by</param>
        /// <param name="takeProfit">["<c>takeProfit</c>"] Take profit trigger price</param>
        /// <param name="stopLoss">["<c>stopLoss</c>"] Stop loss trigger price</param>
        /// <param name="tpOrderType">["<c>tpOrderType</c>"] Take profit order type</param>
        /// <param name="slOrderType">["<c>slOrderType</c>"] Stop loss order type</param>
        /// <param name="tpLimitPrice">["<c>tpLimitPrice</c>"] Take profit limit price</param>
        /// <param name="slLimitPrice">["<c>slLimitPrice</c>"] Stop loss limit price</param>
        /// <param name="triggerBy">["<c>triggerBy</c>"] Trigger order trigger price type</param>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Trigger price</param>
        /// <param name="triggerOrderType">["<c>triggerOrderType</c>"] Trigger order type</param>
        /// <param name="triggerOrderPrice">["<c>triggerOrderPrice</c>"] Trigger order price</param>
        /// <param name="marginMode">["<c>marginMode</c>"] Margin mode</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrderResult>> PlaceStrategyOrderAsync(
            ProductCategory category,
            string symbol,
            StrategyType? type = null,
            string? clientOrderId = null,
            TpslMode? tpslMode = null,
            decimal? quantity = null,
            OrderSide? side = null,
            PositionSide? positionSide = null,
            bool? reduceOnly = null,
            PriceTriggerType? tpTriggerBy = null,
            PriceTriggerType? slTriggerBy = null,
            decimal? takeProfit = null,
            decimal? stopLoss = null,
            OrderType? tpOrderType = null,
            OrderType? slOrderType = null,
            decimal? tpLimitPrice = null,
            decimal? slLimitPrice = null,
            PriceTriggerType? triggerBy = null,
            decimal? triggerPrice = null,
            OrderType? triggerOrderType = null,
            decimal? triggerOrderPrice = null,
            MarginMode? marginMode = null,
            CancellationToken ct = default);

        /// <summary>
        /// 
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/strategy-trading#modify-strategy-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/modify-strategy-order<br />
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderId</c>"] Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id, either this or orderId should be provided</param>
        /// <param name="quantity">["<c>qty</c>"] Partial Tp/sl quantity</param>
        /// /// <param name="tpTriggerBy">["<c>tpTriggerBy</c>"] Take profit trigger by</param>
        /// <param name="slTriggerBy">["<c>slTriggerBy</c>"] Stop loss trigger by</param>
        /// <param name="takeProfit">["<c>takeProfit</c>"] Take profit trigger price</param>
        /// <param name="stopLoss">["<c>stopLoss</c>"] Stop loss trigger price</param>
        /// <param name="tpOrderType">["<c>tpOrderType</c>"] Take profit order type</param>
        /// <param name="slOrderType">["<c>slOrderType</c>"] Stop loss order type</param>
        /// <param name="tpLimitPrice">["<c>tpLimitPrice</c>"] Take profit limit price</param>
        /// <param name="slLimitPrice">["<c>slLimitPrice</c>"] Stop loss limit price</param>
        /// <param name="triggerBy">["<c>triggerBy</c>"] Trigger order trigger price type</param>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Trigger price</param>
        /// <param name="triggerOrderType">["<c>triggerOrderType</c>"] Trigger order type</param>
        /// <param name="triggerOrderPrice">["<c>triggerOrderPrice</c>"] Trigger order price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaOrderResult>> EditStrategyOrderAsync(
            string? orderId = null,
            string? clientOrderId = null,
            decimal? quantity = null,
            PriceTriggerType? tpTriggerBy = null,
            PriceTriggerType? slTriggerBy = null,
            decimal? takeProfit = null,
            decimal? stopLoss = null,
            OrderType? tpOrderType = null,
            OrderType? slOrderType = null,
            decimal? tpLimitPrice = null,
            decimal? slLimitPrice = null,
            PriceTriggerType? triggerBy = null,
            decimal? triggerPrice = null,
            OrderType? triggerOrderType = null,
            decimal? triggerOrderPrice = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel a strategy order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/strategy-trading#cancel-strategy-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/trade/cancel-strategy-order<br />
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderId</c>"] Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id, either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> CancelStrategyOrderAsync(
            string? orderId = null,
            string? clientOrderId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get open strategy orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/strategy-trading#unfilled-strategy-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trade/unfilled-strategy-orders<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="type">["<c>type</c>"] Filter by type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaStrategyOrder[]>> GetOpenStrategyOrdersAsync(
            ProductCategory category,
            StrategyType? type = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get closed strategy orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/strategy-trading#history-strategy-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trade/history-strategy-orders<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Category</param>
        /// <param name="type">["<c>type</c>"] Filter by type</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 100</param>
        /// <param name="cursor">["<c>cursor</c>"] Pagination cursor</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaStrategyOrders>> GetClosedStrategyOrdersAsync(
            ProductCategory category,
            StrategyType? type = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            string? cursor = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get sub orders of a strategy order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/trading/strategy-trading#get-strategy-sub-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trade/strategy-sub-orders<br />
        /// </para>
        /// </summary>
        /// <param name="orderId">The strategy order id</param>
        /// <param name="limit">Max number of results, max 100</param>
        /// <param name="cursor">Pagination cursor</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUaStrategySubOrders>> GetStrategySubOrdersAsync(
            string orderId,
            int? limit = null,
            string? cursor = null,
            CancellationToken ct = default);
    }
}
