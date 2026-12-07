using Bitget.Net.Enums;
using Bitget.Net.Objects.Models.V2;
using CryptoExchange.Net.Objects;

namespace Bitget.Net.Interfaces.Clients.SpotApiV2
{
    /// <summary>
    /// Bitget account endpoints. Account endpoints include balance info, withdraw/deposit info and requesting and account settings
    /// </summary>
    public interface IBitgetRestClientSpotApiAccount
    {
        /// <summary>
        /// Get funding balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-common-account/classic-common-account#funding-assets" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/account/funding-assets
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetBalance[]>> GetFundingBalancesAsync(CancellationToken ct = default);
        /// <summary>
        /// Get trading fee for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-common-public/classic-common#get-trade-rate" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/common/trade-rate
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="businessType">["<c>businessType</c>"] Business type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetUserFee>> GetTradeFeeAsync(string symbol, BitgetBusinessType businessType, CancellationToken ct = default);

        /// <summary>
        /// Get asset valuation per account type
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-common-account/classic-common-account#assets-overview" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/account/all-account-balance
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetAssetValue[]>> GetAssetsValuationAsync(CancellationToken ct = default);

        /// <summary>
        /// Get account info
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-account-information" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/info
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetAccountInfo>> GetAccountInfoAsync(CancellationToken ct = default);

        /// <summary>
        /// Get spot account balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-account-assets" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/assets
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetSpotBalance[]>> GetSpotBalancesAsync(CancellationToken ct = default);

        /// <summary>
        /// Set the account to receive deposits in for an asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#modify-deposit-account" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/wallet/modify-deposit-account
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `ETH`</param>
        /// <param name="accountType">["<c>accountType</c>"] The account type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> SetDepositAccountAsync(string asset, Enums.V2.AccountType accountType, CancellationToken ct = default);

        /// <summary>
        /// Get account ledger
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-account-bills" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/bills
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="groupType">["<c>groupType</c>"] Filter by group type</param>
        /// <param name="businessType">["<c>businessType</c>"] Filter by business type</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetSpotLedgerEntry[]>> GetLedgerAsync(string? asset = null, Enums.V2.GroupType? groupType = null, Enums.V2.BusinessType? businessType = null, DateTime? startTime = null, DateTime? endTime = null, string? idLessThan = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Transfer funds between accounts
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#transfer" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/wallet/transfer
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `ETH`</param>
        /// <param name="fromAccount">["<c>fromType</c>"] From account</param>
        /// <param name="toAccount">["<c>toType</c>"] To account</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity to transfer</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, required when transferring to or from an account type that is a leveraged position-by-position account.</param>
        /// <param name="clientId">["<c>clientOid</c>"] Client order id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTransferResult>> TransferAsync(string asset, Enums.V2.TransferAccountType fromAccount, Enums.V2.TransferAccountType toAccount, decimal quantity, string? symbol = null, string? clientId = null, CancellationToken ct = default);

        /// <summary>
        /// Get list of assets that can be transfered between accounts
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-transferable-coin-list" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/wallet/transfer-coin-info
        /// </para>
        /// </summary>
        /// <param name="fromAccount">["<c>fromType</c>"] From account</param>
        /// <param name="toAccount">["<c>toType</c>"] To account</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<string[]>> GetTransferableAssetsAsync(Enums.V2.TransferAccountType fromAccount, Enums.V2.TransferAccountType toAccount, CancellationToken ct = default);

        /// <summary>
        /// Withdraw asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#withdraw" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/wallet/withdrawal
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `ETH`</param>
        /// <param name="transferType">["<c>transferType</c>"] Transfer type</param>
        /// <param name="address">["<c>address</c>"] Target address</param>
        /// <param name="quantity">["<c>size</c>"] Quantity</param>
        /// <param name="network">["<c>chain</c>"] Network to use</param>
        /// <param name="innerTargetType">["<c>innerToType</c>"] Inner transfer target type</param>
        /// <param name="areaCode">["<c>areaCode</c>"] Area code for inner transfer</param>
        /// <param name="tag">["<c>tag</c>"] Tag</param>
        /// <param name="remark">["<c>remark</c>"] Remark</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Client order id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetWithdrawResult>> WithdrawAsync(string asset, Enums.V2.TransferType transferType, string address, decimal quantity, string? network = null, string? innerTargetType = null, string? areaCode = null, string? tag = null, string? remark = null, string? clientOrderId = null, CancellationToken ct = default);

        /// <summary>
        /// Get transfer history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-transfer-record" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/transferRecords
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `ETH`</param>
        /// <param name="fromAccount">["<c>fromType</c>"] From account</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Filter by client order id</param>
        /// <param name="page">["<c>pageNum</c>"] Page number</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] [Deprecated] Use page instead</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTransferRecord[]>> GetTransferHistoryAsync(string asset, Enums.V2.TransferAccountType? fromAccount = null, DateTime? startTime = null, DateTime? endTime = null, string? clientOrderId = null, int? page = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Set BGB fee deduction enabled status
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#switch-bgb-deduct" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/account/switch-deduct
        /// </para>
        /// </summary>
        /// <param name="enable">["<c>deduct</c>"] Enabled</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> SetBgbDeductEnabledAsync(bool enable, CancellationToken ct = default);

        /// <summary>
        /// Get BGB deduct status
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-bgb-deduct-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/deduct-info
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetBgbDeduct>> GetBgbDeductEnabledAsync(CancellationToken ct = default);

        /// <summary>
        /// Get deposit address
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-deposit-address" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/wallet/deposit-address
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `ETH`</param>
        /// <param name="network">["<c>chain</c>"] Network</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetDepositAddress>> GetDepositAddressAsync(string asset, string? network = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel a withdrawal
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#cancel-withdrawal" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/wallet/cancel-withdrawal
        /// </para>
        /// </summary>
        /// <param name="withdrawalOrderId">["<c>orderId</c>"] Withdrawal order id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> CancelWithdrawalAsync(string withdrawalOrderId, CancellationToken ct = default);

        /// <summary>
        /// Get withdrawal history 
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-withdrawal-records" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/wallet/withdrawal-records
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="clientOrderId">["<c>clientOid</c>"] Filter by client order id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetWithdrawalRecord[]>> GetWithdrawalHistoryAsync(DateTime startTime, DateTime endTime, string? asset = null, string? orderId = null, string? clientOrderId = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get deposit history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-deposit-records" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/wallet/deposit-records
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results before this id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetDepositRecord[]>> GetDepositHistoryAsync(DateTime startTime, DateTime endTime, string? asset = null, string? orderId = null, int? limit = null, string? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Transfer assets between subaccounts or parent and subaccount
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#sub-transfer" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/wallet/subaccount-transfer
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `ETH`</param>
        /// <param name="fromAccount">["<c>fromType</c>"] From account</param>
        /// <param name="toAccount">["<c>toType</c>"] To account</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity to transfer</param>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, required when transferring to or from an account type that is a leveraged position-by-position account.</param>
        /// <param name="clientId">["<c>clientOid</c>"] Client order id</param>
        /// <param name="fromUserId">["<c>fromUserId</c>"] From user id</param>
        /// <param name="toUserId">["<c>toUserId</c>"] To user id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BitgetTransferResult>> TransferSubAccountAsync(string asset, Enums.V2.TransferAccountType fromAccount, Enums.V2.TransferAccountType toAccount, decimal quantity, long fromUserId, long toUserId, string? symbol = null, string? clientId = null, CancellationToken ct = default);

        /// <summary>
        /// Get subaccount balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-sub-accounts-assets" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/subaccount-assets
        /// </para>
        /// </summary>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return results with id less than this</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 50</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetSubAccountBalances[]>> GetSubAccountBalancesAsync(
            string? idLessThan = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get transfer history between master and sub account
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-mainsub-transfer-record" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/sub-main-trans-record
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="role">["<c>role</c>"] Filter by role</param>
        /// <param name="subAccountId">["<c>subUid</c>"] Filter by sub account id</param>
        /// <param name="clientOrderID">["<c>clientOid</c>"] Filter by client id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Id less than this</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetSubAccountTransfer[]>> GetSubAccountTransferHistoryAsync(string? asset = null, string? role = null, long? subAccountId = null, string? clientOrderID = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? idLessThan = null, CancellationToken ct = default);

        /// <summary>
        /// Get sub account deposit address
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-subaccount-deposit-address" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/wallet/subaccount-deposit-address
        /// </para>
        /// </summary>
        /// <param name="subAccountId">["<c>subUid</c>"] Sub account id</param>
        /// <param name="asset">["<c>coin</c>"] The asset, for example `ETH`</param>
        /// <param name="network">["<c>chain</c>"] Filter by network</param>
        /// <param name="lightningNetworkQuantity">["<c>size</c>"] Bitcoin Lightning Network withdrawal amount</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetDepositAddress>> GetSubAccountDepositAddressAsync(long subAccountId, string asset, string? network = null, decimal? lightningNetworkQuantity = null, CancellationToken ct = default);

        /// <summary>
        /// Get deposit records for a sub account
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-subaccount-deposit-records" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/wallet/subaccount-deposit-records
        /// </para>
        /// </summary>
        /// <param name="subAccountId">["<c>subUid</c>"] Sub account id</param>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="idLessThan">["<c>idLessThan</c>"] Return ids less than this</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetDepositRecord[]>> GetSubAccountDepositHistoryAsync(long subAccountId, string? asset = null, DateTime? startTime = null, DateTime? endTime = null, long? idLessThan = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Upgrade account to aa unified account
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#upgrade-account" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/spot/account/upgrade
        /// </para>
        /// </summary>
        /// <param name="subUserId">["<c>subUid</c>"] Sub account id. Leave null for master account</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> UpgradeAccountAsync(string? subUserId = null, CancellationToken ct = default);

        /// <summary>
        /// Get the update to unified account status
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.bitget.com/docs/catalog/classic-spot-account/classic-spot-account#get-upgrade-status" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/spot/account/upgrade-status
        /// </para>
        /// </summary>
        /// <param name="subUserId">["<c>subUid</c>"] Sub account id. Leave null for master account</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BitgetUpgradeStatus>> GetUpgradeStatusAsync(string? subUserId = null, CancellationToken ct = default);
    }
}
