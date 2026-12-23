# ![.Bitget.Net](https://github.com/JKorf/Bitget.Net/blob/main/Bitget.Net/Icon/icon.png?raw=true) Bitget.Net

[![.NET](https://img.shields.io/github/actions/workflow/status/JKorf/Bitget.Net/dotnet.yml?style=for-the-badge)](https://github.com/JKorf/Bitget.Net/actions/workflows/dotnet.yml) ![License](https://img.shields.io/github/license/JKorf/Bitget.Net?style=for-the-badge) ![Since](https://img.shields.io/badge/since-2023-brightgreen?style=for-the-badge)

[![Docs](https://img.shields.io/badge/Docs-Bitget.Net-1b7f50?style=for-the-badge)](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Bitget.Net)

Bitget.Net is a strongly typed client library for accessing the [Bitget REST and Websocket API](https://bitgetlimited.github.io/apidoc/en/spot).
## Features
* Response data is mapped to descriptive models
* Input parameters and response values are mapped to discriptive enum values where possible
* High performance
* Automatic websocket (re)connection management 
* Client side rate limiting 
* Client side order book implementation
* Support for managing different accounts
* Extensive logging
* Support for different environments
* Easy integration with other exchange client based on the CryptoExchange.Net base library
* Native AOT support

## Documentation

The [Bitget.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Bitget.Net) is the main resource for installing, configuring, and using the library.

| Resource | Description |
|--|--|
| [Client guide](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Bitget.Net) | Installation, REST and WebSocket clients, authentication, dependency injection, error handling, and advanced features |
| [Examples](https://cryptoexchange.jkorf.dev/docs/exchange-clients/examples?library=Bitget.Net) | Common REST and WebSocket operations |
| [API reference](https://cryptoexchange.jkorf.dev/docs/exchange-clients/reference?library=Bitget.Net) | Client interfaces, methods, and properties |
| [Shared API guide](https://cryptoexchange.jkorf.dev/docs/shared-api) | Common interfaces and models for working with multiple exchanges |

## Supported Frameworks
The library is targeting both `.NET Standard 2.0` and `.NET Standard 2.1` for optimal compatibility, as well as the latest dotnet versions to use the latest framework features.

|.NET implementation|Version Support|
|--|--|
|.NET Core|`2.0` and higher|
|.NET Framework|`4.6.1` and higher|
|Mono|`5.4` and higher|
|Xamarin.iOS|`10.14` and higher|
|Xamarin.Android|`8.0` and higher|
|UWP|`10.0.16299` and higher|
|Unity|`2018.1` and higher|

## Install the library

### NuGet 
[![NuGet version](https://img.shields.io/nuget/v/JK.Bitget.net.svg?style=for-the-badge)](https://www.nuget.org/packages/JK.Bitget.Net)  [![Nuget downloads](https://img.shields.io/nuget/dt/JK.Bitget.Net.svg?style=for-the-badge)](https://www.nuget.org/packages/JK.Bitget.Net)

	dotnet add package JK.Bitget.Net
	
### GitHub packages
Bitget.Net is available on [GitHub packages](https://github.com/JKorf/Bitget.Net/pkgs/nuget/JK.Bitget.Net). You'll need to add `https://nuget.pkg.github.com/JKorf/index.json` as a NuGet package source.

### Download release
[![GitHub Release](https://img.shields.io/github/v/release/JKorf/Bitget.Net?style=for-the-badge&label=GitHub)](https://github.com/JKorf/Bitget.Net/releases)

The NuGet package files are added along side the source with the latest GitHub release which can found [here](https://github.com/JKorf/Bitget.Net/releases).

## How to use
*Basic request:*
```csharp
// Get the ETH/USDT ticker via rest request
var restClient = new BitgetRestClient();
var tickerResult = await restClient.SpotApi.ExchangeData.GetTickerAsync("ETHUSDT_SPBL");
var lastPrice = tickerResult.Data.ClosePrice;
```

*Place order:*
```csharp
var restClient = new BitgetRestClient(opts => {
	opts.ApiCredentials = new BitgetCredentials("APIKEY", "APISECRET", "PASS");
});

// Place Limit order to go long for 0.1 ETH at 2000
var orderResult = await restClient.FuturesApiV2.Trading.PlaceOrderAsync(
    BitgetProductTypeV2.UsdtFutures,
    "ETHUSDT",
    "USDT",
    OrderSide.Buy,
    OrderType.Limit,
    MarginMode.CrossMargin,
    0.1m,
    2000,
    timeInForce: TimeInForce.GoodTillCanceled);
```

*WebSocket subscription:*
```csharp
// Subscribe to ETH/USDT ticker updates via the websocket API
var socketClient = new BitgetSocketClient();
var tickerSubscriptionResult = socketClient.SpotApi.SubscribeToTickerUpdatesAsync("ETHUSDT", (update) => 
{
  var lastPrice = update.Data.LastPrice;
});
```

For more examples and explanations, continue with the [Bitget.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Bitget.Net) or browse the [compilable repository examples](https://github.com/JKorf/Bitget.Net/tree/main/Examples).

## Shared / unified API

The CryptoExchange.Net [Shared API V2](https://cryptoexchange.jkorf.dev/docs/shared-api) provides exchange-agnostic interfaces and models for common operations such as retrieving tickers, order books and balances, placing orders, and subscribing to market updates.

V2 uses a strict interface per capability. The `SharedApi` property on each API surface therefore exposes only the operations or subscriptions that surface actually supports. `IBitgetSharedApiClient` groups the exchange's Shared API surfaces for dependency injection and runtime capability lookup.

### Access a strict capability

```csharp
using Bitget.Net.Clients;
using CryptoExchange.Net.SharedApis;

using var restClient = new BitgetRestClient();
IGetTickerRest tickerClient = restClient.SpotApiV2.SharedApi;

var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDT");
var result = await tickerClient.GetTickerAsync(
    new GetTickerRequest(symbol));

if (!result.Success)
{
    Console.WriteLine(result.Error);
    return;
}

Console.WriteLine(result.Data.LastPrice);
```

The request and response models belong to `CryptoExchange.Net.SharedApis`, so the same operation can accept another exchange's `IGetTickerRest` implementation. When using dependency injection, inject `IBitgetSharedApiClient` to access all of the exchange's Shared API surfaces or inject a capability such as `IGetTickerRest` directly. Use `GetCapability` on the aggregate when the operation, transport, or trading mode is selected at runtime.

## AI documentation

- [Bitget.Net skill](.claude/skills/bitget-net/SKILL.md) contains consumer guidance and links to API routing and usage references. It is also included in the NuGet package.
- [AGENTS.md](AGENTS.md) covers development of this repository.
- [llms.txt](llms.txt) indexes the AI documentation and source references.
- [Examples/ai-friendly](Examples/ai-friendly) contains complete programs compiled by the test suite.

## CryptoExchange.Net
Biget.Net is based on the [CryptoExchange.Net](https://github.com/JKorf/CryptoExchange.Net) base library. Other exchange API implementations based on the CryptoExchange.Net base library are available and follow the same logic.

CryptoExchange.Net also provides [shared access to different exchange APIs](https://cryptoexchange.jkorf.dev/docs/shared-api).

|Exchange|Repository|Nuget|
|--|--|--|
|Aster|[JKorf/Aster.Net](https://github.com/JKorf/Aster.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Aster.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Aster.Net)|
|Binance|[JKorf/Binance.Net](https://github.com/JKorf/Binance.Net)|[![Nuget version](https://img.shields.io/nuget/v/Binance.net.svg?style=flat-square)](https://www.nuget.org/packages/Binance.Net)|
|BingX|[JKorf/BingX.Net](https://github.com/JKorf/BingX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.BingX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.BingX.Net)|
|Bitfinex|[JKorf/Bitfinex.Net](https://github.com/JKorf/Bitfinex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitfinex.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitfinex.Net)|
|Bitstamp|[JKorf/Bitstamp.Net](https://github.com/JKorf/Bitstamp.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitstamp.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitstamp.Net)|
|Bitunix|[JKorf/Bitunix.Net](https://github.com/JKorf/Bitunix.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitunix.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitunix.Net)|
|Bitvavo|[JKorf/Bitvavo.Net](https://github.com/JKorf/Bitvavo.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Bitvavo.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Bitvavo.Net)|
|BloFin|[JKorf/BloFin.Net](https://github.com/JKorf/BloFin.Net)|[![Nuget version](https://img.shields.io/nuget/v/BloFin.net.svg?style=flat-square)](https://www.nuget.org/packages/BloFin.Net)|
|Bybit|[JKorf/Bybit.Net](https://github.com/JKorf/Bybit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bybit.net.svg?style=flat-square)](https://www.nuget.org/packages/Bybit.Net)|
|Coinbase|[JKorf/Coinbase.Net](https://github.com/JKorf/Coinbase.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Coinbase.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Coinbase.Net)|
|CoinGecko|[JKorf/CoinGecko.Net](https://github.com/JKorf/CoinGecko.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinGecko.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinGecko.Net)|
|CoinW|[JKorf/CoinW.Net](https://github.com/JKorf/CoinW.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinW.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinW.Net)|
|Crypto.com|[JKorf/CryptoCom.Net](https://github.com/JKorf/CryptoCom.Net)|[![Nuget version](https://img.shields.io/nuget/v/CryptoCom.net.svg?style=flat-square)](https://www.nuget.org/packages/CryptoCom.Net)|
|DeepCoin|[JKorf/DeepCoin.Net](https://github.com/JKorf/DeepCoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/DeepCoin.net.svg?style=flat-square)](https://www.nuget.org/packages/DeepCoin.Net)|
|Gate.io|[JKorf/GateIo.Net](https://github.com/JKorf/GateIo.Net)|[![Nuget version](https://img.shields.io/nuget/v/GateIo.net.svg?style=flat-square)](https://www.nuget.org/packages/GateIo.Net)|
|HTX|[JKorf/HTX.Net](https://github.com/JKorf/HTX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.HTX.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.HTX.Net)|
|HyperLiquid|[JKorf/HyperLiquid.Net](https://github.com/JKorf/HyperLiquid.Net)|[![Nuget version](https://img.shields.io/nuget/v/HyperLiquid.Net.svg?style=flat-square)](https://www.nuget.org/packages/HyperLiquid.Net)|
|Kraken|[JKorf/Kraken.Net](https://github.com/JKorf/Kraken.Net)|[![Nuget version](https://img.shields.io/nuget/v/KrakenExchange.net.svg?style=flat-square)](https://www.nuget.org/packages/KrakenExchange.Net)|
|Kucoin|[JKorf/Kucoin.Net](https://github.com/JKorf/Kucoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/Kucoin.net.svg?style=flat-square)](https://www.nuget.org/packages/Kucoin.Net)|
|LBank|[JKorf/LBank.Net](https://github.com/JKorf/LBank.Net)|[![Nuget version](https://img.shields.io/nuget/v/LBank.net.svg?style=flat-square)](https://www.nuget.org/packages/LBank.Net)|
|Lighter|[JKorf/Lighter.Net](https://github.com/JKorf/Lighter.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Lighter.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Lighter.Net)|
|Mexc|[JKorf/Mexc.Net](https://github.com/JKorf/Mexc.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Mexc.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Mexc.Net)|
|OKX|[JKorf/OKX.Net](https://github.com/JKorf/OKX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.OKX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.OKX.Net)|
|Pionex|[JKorf/Pionex.Net](https://github.com/JKorf/Pionex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Pionex.net.svg?style=flat-square)](https://www.nuget.org/packages/Pionex.Net)|
|Polymarket|[JKorf/Polymarket.Net](https://github.com/JKorf/Polymarket.Net)|[![Nuget version](https://img.shields.io/nuget/v/Polymarket.net.svg?style=flat-square)](https://www.nuget.org/packages/Polymarket.Net)|
|Tapbit|[JKorf/Tapbit.Net](https://github.com/JKorf/Tapbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Tapbit.net.svg?style=flat-square)](https://www.nuget.org/packages/Tapbit.Net)|
|Toobit|[JKorf/Toobit.Net](https://github.com/JKorf/Toobit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Toobit.net.svg?style=flat-square)](https://www.nuget.org/packages/Toobit.Net)|
|Upbit|[JKorf/Upbit.Net](https://github.com/JKorf/Upbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Upbit.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Upbit.Net)|
|Weex|[JKorf/Weex.Net](https://github.com/JKorf/Weex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Weex.net.svg?style=flat-square)](https://www.nuget.org/packages/Weex.Net)|
|WhiteBit|[JKorf/WhiteBit.Net](https://github.com/JKorf/WhiteBit.Net)|[![Nuget version](https://img.shields.io/nuget/v/WhiteBit.net.svg?style=flat-square)](https://www.nuget.org/packages/WhiteBit.Net)|
|XT|[JKorf/XT.Net](https://github.com/JKorf/XT.Net)|[![Nuget version](https://img.shields.io/nuget/v/XT.net.svg?style=flat-square)](https://www.nuget.org/packages/XT.Net)|

## Discord
[![Nuget version](https://img.shields.io/discord/847020490588422145?style=for-the-badge)](https://discord.gg/MSpeEtSY8t)  
A Discord server is available [here](https://discord.gg/MSpeEtSY8t). Feel free to join for discussion and/or questions around the CryptoExchange.Net and implementation libraries.

## Supported functionality

*Both V2 API and V3/UTA are currently supported*

### V2  
#### Spot
|API|Supported|Location|
|--|--:|--|
|Rest Market|✓|`restClient.SpotApiV2.ExchangeData`|
|Rest Trade|✓|`restClient.SpotApiV2.Trading`|
|Rest Trigger|✓|`restClient.SpotApi.Account`|
|Rest Account|✓|`restClient.SpotApi.Account`|
|Websocket Public|✓|`socketClient.SpotApiV2`|
|Websocket Private|✓|`socketClient.SpotApiV2`|

#### Future (usdt/usdc/coin)
|API|Supported|Location|
|--|--:|--|
|Rest Market|✓|`restClient.FuturesApiV2.ExchangeData`|
|Rest Account|✓|`restClient.FuturesApiV2.Account`|
|Rest Position|✓|`restClient.FuturesApiV2.Trading`|
|Rest Trade|✓|`restClient.FuturesApiV2.Trading`|
|Rest Trigger Order|✓|`restClient.FuturesApiV2.Trading`|
|Websocket Public|✓|`socketClient.FuturesApiV2`|
|Websocket Private|✓|`socketClient.FuturesApiV2`|

#### Margin
|API|Supported|Location|
|--|--:|--|
|Common|✓|`restClient.SpotApiV2.Margin`|
|Rest Cross|✓|`restClient.SpotApiV2.Margin`|
|Rest Isolated|✓|`restClient.SpotApiV2.Margin`|
|Websocket|✓|`socketClient.SpotApiV2`|

### UTA  
#### Spot
|API|Supported|Location|
|--|--:|--|
|Rest Market|✓|`restClient.UnifiedApi.ExchangeData`|
|Rest Account|✓|`restClient.UnifiedApi.Account`|
|Rest Trade|✓|`restClient.UnifiedApi.Trading`|
|Rest Strategy|✓|`restClient.UnifiedApi.Trading`|
|Rest Copy Trading|X||
|Rest Earn|X||
|Rest Tax|X||
|Rest Crypto Loans|X||
|Rest Inst Loan|X||
|Rest P2P|X||
|Websocket Public|✓|`socketClient.UnifiedApi`|
|Websocket Private|✓|`socketClient.UnifiedApi`|

## Support the project
Any support is greatly appreciated.

### Donate
Make a one time donation in a crypto currency of your choice. If you prefer to donate in a different currency or network send me a message.
   
**USDT (TRX)**  TKigKeJPXZYyMVDgMyXxMf17MWYia92Rjd

### Sponsor
Alternatively, sponsor me on Github using [Github Sponsors](https://github.com/sponsors/JKorf).

## Disclaimer

Bitget.Net is developed with care, and efforts are made to address issues as they’re discovered. Bugs can still occur. To the extent permitted by applicable law, no responsibility is accepted for any loss of funds arising from use of the library.

Bitget.Net may include a default client reference on supported order requests. Bitget may use this reference to provide compensation that supports ongoing development and maintenance. The reference serves as attribution at no additional cost to you.

## Release notes
* Version 4.15.0 - 23 Dec 2026
    * Added UnifiedApi.Trading.CountdownCancelAllAsync for account-wide order cancellation
    * Fixed GetAnnouncementsAsync response parsing

* Version 4.14.0 - 17 Dec 2026
    * Updated CryptoExchange.Net to v13.9.0
    * Updated Shared API implementations to Lazy to reduce overhead when not used
    * Added AdlPositionRank to BitgetUaAdlRank model
    * Added TradingCompetitionsPromotions, InstitutionalServices and Fiat values to AnnouncementType enum
    * Added Borrowed to BitgetUaBalancesAsset model

* Version 4.13.0 - 08 Dec 2026
    * Updated CryptoExchange.Net to v13.6.0
    * Added Bonus, InterestBase and CollateralLimitStatus to BitgetUaBalance model
    * Added UnrealizedProfitLimit to BitgetUaFuturesSymbol model
    * Added TpSlMode to BitgetUaStrategyOrder model
    * Added UnifiedApi to BitgetSharedApiClient API registrations
    * Added BitgetClientOrderBookFactory and IClientOrderBookFactory DI service
    * Added additional mapping for typo'd BitgetUaFundingRate.BaselnterestRate response
    * Added Isin, Fullname, MarketRegion and InstrumentType to BitgetUaMarginSymbol model
    * Added SinglePositionRatio, TotalPositionRatio to BitgetUaOpenInterestLimit model
    * Updated default Shared API order book limits to the max available limit
    * Updated BitgetUaSpotTicker Volume, Turnover properties to nullable decimal to fix deserialization issue
    * Updated xml documentation references
    * Removed deprecated properties from BitgetUaMarginSymbol model

* Version 4.12.0 - 27 Nov 2026
    * Updated CryptoExchange.Net to v13.4.0
    * Added MarginMode to BitgetUaStrategyOrder model
    * Changed BitgetUaFundingRate.CashDividendNextUpdate type to string to fix deserialization issue
    * Fixed some websocket message routing issues

* Version 4.11.1 - 17 Nov 2026
    * Fix CryptoExchange.Net reference version

* Version 4.11.0 - 17 Nov 2026
    * Updated CryptoExchange.Net to v13.3.0
    * Added Index, Forex enum values to InstrumentType
    * Added marginMode parameter to PlaceStrategyOrderAsync endpoint
    * Added UTA SubscribeToSymbolUpdatesAsync, SubscribeToOpenInterestLimitUpdatesAsync, SubscribeToPositionTierUpdatesAsync and SubscribeToFundingRateUpdatesAsync subscriptions

* Version 4.10.0 - 23 Oct 2026
    * Updated CryptoExchange.Net to v13.2.2
    * Fixed Unified API PlaceOrder marginMode parameter handling
    * Added FinancialEntryType enum values
    * Added GetAnnouncementsAsync and GetAssetsAsync to restClient.UnifiedApi.ExchangeData
    * Added Unified GetAllAssetsAsync shared implementation
    * Added Fullname, InstrumentType, MarketRegion and Isin to BitgetUaSpotSymbol, BitgetUaFuturesSymbol
    * Added restClient.UnifiedApi.ExchangeData.GetOpenInterestHistoryAsync endpoint
    * Updated V2 Spot GetAssetsAsync endpoint to V3
    * Updated V2 Spot GetServerTimeAsync endpoint to V3, using the microseconds response
    * Updated V2 Spot GetAnnouncementsAsync endpoint to V3

* Version 4.9.0 - 14 Oct 2026
    * Updated CryptoExchange.Net to v13.2.0
    * Added Shared API implementation for the Unified API
    * Added UnifiedRest and UnifiedSocket to (I)BitgetSharedApiClient
    * Added ApiVersion selector to SharedApi client options, defaults to Classic
    * Added BalanceOriginal to BitgetUaAccountUpdateAsset model
    * Updated Destination and Status to Enum type in BitgetUaDeposit model 
    * Updated Destination to Enum type in BitgetUaWithdrawalRecord model 
    * Updated Type to Enum type in BitgetUaFinancialRecord model

* Version 4.8.0 - 12 Oct 2026
    * Added restClient.UnifiedApi.Account.SetMarginAsync endpoint
    * Added restClient.SpotApiV2.Account.GetUpgradeStatusAsync and UpgradeAccountAsync endpoints
    * Added restClient.UnifiedApi.Trading.GetStrategySubOrdersAsync endpoint
    * Added LongLeverage and ShortLeverage to BitgetUaAccountInfoSymbol model
    * Fixed restClient.UnifiedApi.Trading.GetClosedOrdersAsync symbol parameter serialization
    * Updated Unified API Cursor response properties to allow parsing from both string and numbers
    * Updated Unified API strategy order endpoint parameter TriggerPriceType to PriceTriggerType, fixing parameters 

* Version 4.7.0 - 30 Sep 2026
    * Updated CryptoExchange.Net to V13.1.0
    * Added missing symbol parameter to IsolatedBorrowAsync endpoint
    * Added deltaSwitch parameter to UTA SetAccountModeAsync endpoint
    * Added autoBorrow parameter to UTA PlaceOrderAsync endpoints
    * Added category, symbol parameters to UTA EditOrderAsync endpoints
    * Added MaxMarketOrderQuantity to BitgetUaSpotSymbol model
    * Added DeltaSwitch to BitgetUaAccountConfig model
    * Added MaxMarketOrderQuantity to BitgetUaMarginSymbol model
    * Added additional error response handling Unified API websocket
    * Split UnifiedApi socket SubscribeToTickerUpdatesAsync into SubscribeToSpotTickerUpdatesAsync and SubscribeToFuturesTickerUpdatesAsync
    * Updated Unified API Socket order operations response model to BitgetUaSocketOrderResult model

* Version 4.6.0 - 24 Sep 2026
    * Updated CryptoExchange.Net to v13.0.0
    * Shared APIs
      * Added SharedApi V2 support
      * Added `.SharedApi` property to clients
      * Added `(I)BitgetSharedApiClient` containing all V2 SharedApi references
      * Added `SharedApi` to `BitgetOptions` to provide SharedApi related options
      * See https://cryptoexchange.jkorf.dev/docs/shared-api?sharedApiVersion=v2 for more info about the V2 update and https://github.com/JKorf/CryptoExchange.Net/blob/master/docs/SHARED_API_V2_MIGRATION.md for migrating from V1
      * SharedApi V1 will still be supported 
    * Rate limiting
      * Added rate limit admission callback to client options to allow rate limit admission ruling on request definition
      * Added `WithRateLimitAdmissionAsync` to client to allow rate limit admission ruling on a specific request
      * Update rate limit safety margin logic
      * Fixed some rate limit calculation issues
    * Request coalescing
      * Sending identical public GET requests on the same client at the same time will only send a single request to the server and use the same response
      * Coalescing is enabled by default and can be disabled with the `RequestCoalescingEnabled` client option
    * Added UnifiedApi.Account.GetFundingFinancialRecordsAsync endpoint
    * Added UnifiedApi.Account.GetSubTransferRecordsAsync endpoint
    * Added marginMode, longLeverage and shortLeverage to UnifiedApi.Acount.SetLeverage endpoint
    * Added Other value to ProductCategory enum
    * Updated leverage parameter to nullable in UnifiedApi.Account.SetLeverage endpoint
    * Updated InviterId and ParentId to nullable in BitgetUaAccountInfo model
    * Updated TotalFundingFee to nullable in BitgetUaPositionUpdate model
    * Updated fromAsset and toAsset parameters to nullable in UnifiedApi.Account.GetConvertRecordsAsync
    * Updated MaxOrderQuantity, FundInterval, MaintainTime and MaxMarketOrderQuantity to nullable in BitgetUaFuturesSymbol model
    * Fixed UnifiedApi.Trading.GetPositionsAsync returning null instead of empty list

* Version 4.5.0 - 21 Aug 2026
    * Updated to CryptoExchange.Net v12.5.0
    * Added UTA copy futures endpoints
    * Added MakerFeePercentage, TakerFeePercentage, LowerPriceLimitPercentage, UpperPriceLimitPercentage to SharedFuturesSymbol
    * Added LowerPriceLimitPercentage, UpperPriceLimitPercentage to SharedSpotSymbol
    * Added ClientOrderId property to BitgetFuturesUserTradeUpdate model
    * Added ClientOrderId to Shared SubscribeToUserTradeUpdatesAsync mapping
    * Fixed classic account get account list deserialization

* Version 4.4.0 - 14 Aug 2026
    * Added UTA copy trading futures endpoints under UnifiedApi.CopyFutures
    * Fixed Shared GetOpenInterestAsync being marked as Authenticated
    * Fixed AssetListMultiMargin deserialization in BitgetFuturesBalance model

* Version 4.3.2 - 06 Aug 2026
    * Added restClient.UnifiedApi.Trading.GetClosedOrdersAsync endpoint

* Version 4.3.1 - 30 Jul 2026
    * Fixed socket client UnifiedApi order requests

* Version 4.3.0 - 29 Jul 2026
    * Updated CryptoExchange.Net to version 12.4.0
    * Added calculation of AveragePrice on Shared order models if data is available and AveragePrice is not set
    * Added DebuggerDisplay attributes to Result models
    * Added AveragePrice property to SharedQuantity model
    * Added MasterSubLimit, PlatformRemainingQuota to BitgetUaLoanInterestRate model
    * Added PlatformTurnover to BitgetUaSpotTicker model
    * Updated SharedFuturesTicker, SharedSpotTicker, SharedTrade and SharedKline to use SharedOrderQuantity for volumes/quantities

* Version 4.2.0 - 21 Jul 2026
    * Updated CryptoExchange.Net to v12.2.0 
    * Added SpotSymbolCatalog to Shared ISpotSymbolRestClient interface
    * Added FuturesSymbolCatalog to Shared IFuturesSymbolRestClient interface
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to GetSymbolsRequest model
    * Added DisplayName to SharedSpotSymbol and SharedFuturesSymbol models
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to SharedSpotSymbol and SharedFuturesSymbol models
    * Added DebuggerDisplay attributes to Shared models
    * Fixed incorrect type for Cursor property in BitgetUaFinancialRecordPage and BitgetUaUserTrades models

* Version 4.1.0 - 09 Jul 2026
    * Updated CryptoExchange.Net to v12.1.0
    * Added IsRealty to BitgetUaSpotSymbol model
    * Added marginAsset parameter to UserDataTracker factory methods
    * Added productType, marginAsset parameters to BitgetTrackerFactory methods
    * Fixed duplicate message handling registration for websocket subscriptions specifying multiple symbols

* Version 4.0.0 - 29 Jun 2026
    * Result types:
      * (Web)CallResult types are replaced by HttpResult, WebSocketResult and QueryResult with the same logic
      * WebSocketResult and QueryResult now return additional info for websocket operations
      * Updated result types to record type
      * Removed implicit result type conversion to bool, `if (result)` no longer works, instead use `if (result.Success)`
      * Fixed result object nullability hinting, for example Data might be null if Success isn't checked for true
    * Clients:
      * Added ToString overrides on base API types
      * Added Exchange property on BaseApiClient
      * Added ApiCredentials property on Api clients
      * Updated ILogger source from client name to topic specific client name
      * Removed logging from client creation
      * Fixed issue in SocketApiClient.GetSocketConnection causing requests to always wait the full max 10 seconds when there was a reconnecting socket
    * Shared APIs:
      * Added missing dedicated option types
      * Added Discover method on ISharedClient interface, returning info on supported capabilities and operations
      * Added ResetStaticExchangeParameters method on ExchangeParameters
      * Added Status property to SharedWithdrawal model
      * Added TradingModes property to SharedBalance model
      * Updated Shared ExchangeParameters parameter names to be case insensitive
      * Updated code comments
      * Replaced ExchangeResult with ExchangeCallResult type
      * Removed TradingMode from the response model, only maintained on models where it makes sense
      * Fixed Shared APIs returning rebates as fees
    * Added async streaming on UserDataTracker items with StreamUpdatesAsync
    * Added cancellation token support to UserDataTracker starting
    * Added SupportedEnvironments property to PlatformInfo
    * Added Clear() method on UserClientProvider to clear all cached clients
    * Added setter to BitgetExchange.RateLimiter to allow custom rate limit settings
    * Various small performance improvements
    * Fixed websocket connection attempts counting towards rate limit even when server could not be reached
