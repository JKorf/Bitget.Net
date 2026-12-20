# Working on Bitget.Net

For library development, use this file. For code that consumes the library, read the [Bitget.Net skill](.claude/skills/bitget-net/SKILL.md). [llms.txt](llms.txt) indexes the remaining documentation.

## Repository layout

- [Client interfaces](Bitget.Net/Interfaces/Clients/): public endpoint signatures and XML documentation.
- [Clients](Bitget.Net/Clients/): REST, WebSocket, and Shared API implementations, grouped by API and transport.
- [Models](Bitget.Net/Objects/Models/), [options](Bitget.Net/Objects/Options/), and [enums](Bitget.Net/Enums/): wire models and configuration.
- [Unit tests](Bitget.Net.UnitTests/): request/response fixtures, subscription validation, and example compilation.
- [AI-friendly examples](Examples/ai-friendly/): complete consumer programs.

## Build and validation

Run commands from the repository root. Use the SDK configured in the [build workflow](.github/workflows/dotnet.yml); targets and dependencies are defined in the [library project](Bitget.Net/Bitget.Net.csproj).

```sh
dotnet restore Bitget.Net.sln
dotnet build Bitget.Net.sln --no-restore
dotnet test Bitget.Net.UnitTests/Bitget.Net.UnitTests.csproj --no-build
```

Debug builds select a subset of frameworks. To check every supported target:

```sh
dotnet build Bitget.Net/Bitget.Net.csproj -p:BuildAllFrameworks=true
```

Run focused tests for the change. For edits to consumer examples:

```sh
dotnet test Bitget.Net.UnitTests/Bitget.Net.UnitTests.csproj --filter FullyQualifiedName~AiExampleCompileTests
```

That test compiles the examples; it does not execute their exchange operations or validate Markdown snippets. Integration tests are disabled by default; do not enable authenticated exchange calls as part of routine validation.

## Implementation conventions

The REST client exposes `SpotApiV2`, `FuturesApiV2`, `CopyTradingFuturesV2`, `UnifiedApi`. The WebSocket client exposes `SpotApiV2`, `FuturesApiV2`, `UnifiedApi`. Route REST methods to the matching topic (`Account`, `CopyFutures`, `ExchangeData`, `Follower`, `Margin`, `Trader`, `Trading`) where available.

- Use CRLF line endings.
- Use `IEnumerable<T>` for collection inputs and arrays (`T[]`) for collection outputs and model properties. Preserve existing public signatures.
- Use the matching client interface and a neighboring endpoint implementation as the starting point. Preserve endpoint metadata, serialization, signing, rate limits, and cancellation behavior.
- Update public interfaces and XML documentation together with implementations. Add meaningful request/response or subscription coverage when behavior changes.
- Preserve serialization compatibility and source-generated JSON metadata when changing models.
- Keep changes compatible with every target in the library project. Gate framework-specific APIs where required.
- Use `SharedApi` for new shared capabilities. Preserve `SharedClient` compatibility. Verify capability support, trading modes and parameter rules against each native implementation.
- Register new wire types in [BitgetSourceGenerationContext](Bitget.Net/Converters/BitgetSourceGenerationContext.cs).
- Extend [RestRequestTests](Bitget.Net.UnitTests/RestRequestTests.cs) and the matching [endpoint fixtures](Bitget.Net.UnitTests/Endpoints/) when REST behavior changes.
- Extend [SocketSubscriptionTests](Bitget.Net.UnitTests/SocketSubscriptionTests.cs) and the matching [subscription fixtures](Bitget.Net.UnitTests/Subscriptions/) for stream changes.

## Naming

Use these terms for new public C# names when they describe the same concept. Preserve Bitget's exact field names and values in JSON mappings, requests, and XML documentation.

| Bitget term | Library term |
| --- | --- |
| Market or Instrument | Symbol |
| Currency | Asset |
| Amount or Size (when Size denotes a quantity) | Quantity |
| Chain | Network |
| Execution or Fill | Trade |
| Commission | Fee |

## Enums

- Use an enum for a bounded set of strings or integers that represent categories or states.
- Use `string` for open-ended network names in parameters and models. Preserve the exact spelling and casing because supported networks change frequently.
- Annotate the enum with `[JsonConverter(typeof(EnumConverter<ENUMTYPE>))]`, replacing `ENUMTYPE` with the enum's name.
- Map each member with `[Map("STRINGORINTVALUE")]`. Quote integer codes too, for example `[Map("1")]`.
- Write each member's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`. Use the exact mapped value, including casing.

## Models

- Use `int` or `long` for whole numbers. Choose the type that covers the field's maximum range.
- Use `DateTime` for timestamps, including those encoded as integers.
- Use `decimal` for any numeric field that can have a fractional part, even when the API sends it as a JSON string.
- Use nullable annotations (`?`) for response properties that may be null, omitted, or empty. A count can usually be non-nullable because zero is a valid count. Use `decimal?` for `LastTradePrice` when no trade price is available, since zero would represent an actual price.
- Use `ArrayConverter<T>` when a JSON array represents a single C# object. Map each position with `[ArrayProperty(index)]`, as in [BitgetKline.cs](Bitget.Net/Objects/Models/V2/BitgetKline.cs).
- Write each property's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`, using the JSON field name for `JSONVALUE`.

## Endpoints

Keep API-wide serialization defaults in [BitgetExchange](Bitget.Net/BitgetExchange.cs). Build parameters with `new Parameters(BitgetExchange._parameterSerializationSettings)`. The defaults use decimals encoded as strings and numeric Unix milliseconds.

Pass typed values directly to `parameters.Add`. Override serialization when adding a field only if its wire format differs from the applicable defaults.

Make optional API parameters nullable and default them to `null`. End every endpoint signature with `CancellationToken ct = default` and forward `ct` to the underlying call.

Keep parameters in this order, skipping groups that do not apply.

1. Symbol type or product category
2. Symbol
3. ID filters
4. Other value filters
5. Timestamp filters
6. Limit, offset, and other pagination filters
7. Cancellation token

Use `/// <inheritdoc />` on the concrete method. Document the REST interface method with the following template. Include one `<param>` per parameter in signature order, using the C# parameter name in `name` and the exact API field name in `<c>`.

```csharp
/// <summary>
/// ENDPOINT DESCRIPTION
/// <para>
/// Docs:<br />
/// <a href="ENDPOINTDOCUMENTATIONURL" /><br />
/// Endpoint:<br />
/// ENDPOINTMETHOD ENDPOINTPATH<br />
/// </para>
/// </summary>
/// <param name="type">["<c>JSONFIELDNAME</c>"] PARAMETERDESCRIPTION</param>
/// <param name="ct">Cancellation token</param>
```

For WebSocket subscriptions, document the native stream pattern in the endpoint block. Document callback parameters, cancellation and the returned subscription for streams.

## AI documentation ownership

- [SKILL.md](.claude/skills/bitget-net/SKILL.md) owns consumer conventions and routes to detailed skill references.
- [API surfaces](.claude/skills/bitget-net/references/api-surfaces.md) owns endpoint routing; [usage](.claude/skills/bitget-net/references/usage.md) owns snippets.
- Link to those files instead of repeating API guides here or in tool-specific instructions.
- Keep skill links relative. References outside the skill are checkout-only; packaged guidance must remain usable without repository sources.
- The project packs [.claude/skills](.claude/skills/) into `skills/` in NuGet. After changing its layout, inspect package entries and verify referenced resources are included.
