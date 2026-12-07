using Bitget.Net.Objects.Models.V2;
using Bitget.Net.Enums.V2;
using CryptoExchange.Net.Objects;

namespace Bitget.Net.Interfaces.Clients.SpotApiV2
{
    /// <summary>
    /// Bitget trading endpoints, placing and mananging orders.
    /// </summary>
    public interface IBitgetRestClientSpotApiTrading
    {
        /// <summary>
        /// Place a new order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#place-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/place-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="type">["<c>orderType</c>"] Order type</param>
        /// <param name="quantity">["<c>size</c>"] Quantity. For limit and market-sell orders this is in base asset, for market-buy orders it is in quote asset.</param>
        /// <param name="timeInForce">["<c>force</c>"] Time in force</param>
        /// <param name="price">["<c>price</c>"] Limit price</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id</param>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Trigger price</param>
        /// <param name="tpslType">["<c>tpslType</c>"] Tpsl type</param>
        /// <param name="stpMode">["<c>stpMode</c>"] Self trade prevention mode</param>
        /// <param name="presetTakeProfitPrice">["<c>presetTakeProfitPrice</c>"] Take profit price</param>
        /// <param name="executeTakeProfitPrice">["<c>executeTakeProfitPrice</c>"] Take profit execute price</param>
        /// <param name="presetStopLossPrice">["<c>presetStopLossPrice</c>"] Stop loss price</param>
        /// <param name="executeStopLossPrice">["<c>executeStopLossPrice</c>"] Stop loss execute price</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderId>> PlaceOrderAsync(
            string symbol,
            OrderSide side,
            OrderType type,
            decimal quantity,
            TimeInForce timeInForce,
            decimal? price = null,
            string? clientOrderId = null,
            decimal? triggerPrice = null,
            TakeProfitStopLossType? tpslType = null,
            SelfTradePreventionMode? stpMode = null,
            decimal? presetTakeProfitPrice = null,
            decimal? executeTakeProfitPrice = null,
            decimal? presetStopLossPrice = null,
            decimal? executeStopLossPrice = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place multiple orders in a single call
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#batch-place-orders" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/batch-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="orders">["<c>orderList</c>"] Orders to place</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<CallResult<BitgetOrderId>[]>> PlaceMultipleOrdersAsync(
            string symbol,
            IEnumerable<BitgetPlaceOrderRequest> orders,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel an existing order and replace it with a new order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#cancel-an-existing-order-and-send-a-new-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/cancel-replace-order
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderId</c>"] Order id of order to cancel. Either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id of order to cancel. Either this or orderId should be provided</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="quantity">["<c>size</c>"] Quantity</param>
        /// <param name="price">["<c>price</c>"] Limit price</param>
        /// <param name="newClientOrderId">["<c>newClientOid</c>"] New client order id</param>
        /// <param name="presetTakeProfitPrice">["<c>presetTakeProfitPrice</c>"] Take profit price</param>
        /// <param name="executeTakeProfitPrice">["<c>executeTakeProfitPrice</c>"] Take profit execute price</param>
        /// <param name="presetStopLossPrice">["<c>presetStopLossPrice</c>"] Stop loss price</param>
        /// <param name="executeStopLossPrice">["<c>executeStopLossPrice</c>"] Stop loss execute price</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderId>> CancelReplaceOrderAsync(
            string? orderId,
            string? clientOrderId,
            string symbol,
            decimal quantity,
            decimal price,
            string? newClientOrderId = null,
            decimal? presetTakeProfitPrice = null,
            decimal? executeTakeProfitPrice = null,
            decimal? presetStopLossPrice = null,
            decimal? executeStopLossPrice = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel and replace multiple orders. Make sure to check the response model to see if each order was successfully replaced
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#batch-cancel-existing-order-and-send-new-orders" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/batch-cancel-replace-order
        /// </para>
        /// </summary>
        /// <param name="orders">["<c>orderList</c>"] Orders to cancel and replace</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderIdResult[]>> CancelReplaceMultipleOrdersAsync(
            IEnumerable<BitgetReplaceOrderRequest> orders,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel an order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#cancel-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/cancel-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">["<c>orderId</c>"] Order id. Either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id. Either this or orderId should be provided</param>
        /// <param name="tpslType">["<c>tpslType</c>"] Tpsl type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderId>> CancelOrderAsync(
            string symbol,
            string? orderId = null,
            string? clientOrderId = null,
            TakeProfitStopLossType? tpslType = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel multiple orders in a single call
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#batch-cancel-orders" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/batch-cancel-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="orders">["<c>orderList</c>"] Orders to cancel</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderMultipleResult>> CancelMultipleOrdersAsync(
            string symbol,
            IEnumerable<BitgetCancelOrderRequest> orders,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel all orders on a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#cancel-order-by-symbol" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/cancel-symbol-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> CancelOrdersBySymbolAsync(
            string symbol,
            CancellationToken ct = default);

        /// <summary>
        /// Get order info
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#get-order-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/trade/orderInfo
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderId</c>"] Order id. Either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id. Either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrder[]>> GetOrderAsync(
            string? orderId = null,
            string? clientOrderId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get current open orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#get-current-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/trade/unfilled-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="tpslType">["<c>tpslType</c>"] Tpsl type</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrder[]>> GetOpenOrdersAsync(
            string? symbol = null,
            string? orderId = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            string? idLessThan = null,
            TakeProfitStopLossType? tpslType = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get closed orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#get-history-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/trade/history-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="tpslType">["<c>tpslType</c>"] Tpsl type</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrder[]>> GetClosedOrdersAsync(
            string? symbol = null,
            string? orderId = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            string? idLessThan = null,
            TakeProfitStopLossType? tpslType = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get user trade history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-trade/classic-spot-trade#get-fills" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/trade/fills
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetUserTrade[]>> GetUserTradesAsync(
            string? symbol = null,
            string? orderId = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            string? idLessThan = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place a trigger order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-plan/classic-spot-plan#place-plan-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/place-plan-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="type">["<c>orderType</c>"] Order type</param>
        /// <param name="quantity">["<c>size</c>"] Quantity</param>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Trigger price</param>
        /// <param name="quantityType">["<c>planType</c>"] Asset the quantity is in</param>
        /// <param name="triggerPriceType">["<c>triggerType</c>"] Trigger price type</param>
        /// <param name="orderPrice">["<c>executePrice</c>"] Order price (when orderType is limit)</param>
        /// <param name="timeInForce">["<c>force</c>"] Time in force</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderId>> PlaceTriggerOrderAsync(
            string symbol,
            OrderSide side,
            OrderType type,
            decimal quantity,
            decimal triggerPrice,
            QuantityType? quantityType = null,
            TriggerPriceType? triggerPriceType = null,
            decimal? orderPrice = null,
            TimeInForce? timeInForce = null,
            string? clientOrderId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Edit a trigger order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-plan/classic-spot-plan#modify-plan-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/modify-plan-order
        /// </para>
        /// </summary>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Trigger price</param>
        /// <param name="orderType">["<c>orderType</c>"] Order type</param>
        /// <param name="quantity">["<c>size</c>"] Quantity</param>
        /// <param name="orderPrice">["<c>executePrice</c>"] Order price for limit orders</param>
        /// <param name="orderId">["<c>orderId</c>"] Order id. Either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client Order id. Either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderId>> EditTriggerOrderAsync(
            decimal triggerPrice,
            OrderType orderType,
            decimal quantity,
            decimal? orderPrice = null,
            string? orderId = null,
            string? clientOrderId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel a trigger order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-plan/classic-spot-plan#cancel-plan-order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/cancel-plan-order
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderId</c>"] Order id. Either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client Order id. Either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> CancelTriggerOrderAsync(
            string? orderId = null,
            string? clientOrderId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel all trigger orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-plan/classic-spot-plan#cancel-plan-orders-in-batch" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/trade/batch-cancel-plan-order
        /// </para>
        /// </summary>
        /// <param name="symbols">["<c>symbols</c>"] Only cancel trigger orders on these symbols, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderMultipleResult>> CancelAllTriggerOrdersAsync(
            IEnumerable<string>? symbols = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get list of currently open trigger orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-plan/classic-spot-plan#get-current-plan-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/trade/current-plan-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderList>> GetOpenTriggerOrdersAsync(
            string symbol,
            DateTime? startTime = null,
            DateTime? endTime = null,
            string? idLessThan = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get trigger order sub orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-plan/classic-spot-plan#get-plan-sub-order" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/trade/plan-sub-order
        /// </para>
        /// </summary>
        /// <param name="triggerOrderId">["<c>planOrderId</c>"] Trigger order id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTriggerSubOrder[]>> GetTriggerSubOrdersAsync(
            string triggerOrderId,
            CancellationToken ct = default);

        /// <summary>
        /// Get closed trigger orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-plan/classic-spot-plan#get-history-plan-orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/trade/history-plan-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetOrderList>> GetClosedTriggerOrdersAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            int? limit = null,
            CancellationToken ct = default);
    }
}
