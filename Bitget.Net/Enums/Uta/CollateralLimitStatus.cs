using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Bitget.Net.Enums.Uta
{
    /// <summary>
    /// Collateral status
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CollateralLimitStatus>))]
    public enum CollateralLimitStatus
    {
        /// <summary>
        /// ["<c>normal</c>"] Normal
        /// </summary>
        [Map("normal")]
        Normal,
        /// <summary>
        /// ["<c>user_warning</c>"] User warning
        /// </summary>
        [Map("user_warning")]
        UserWarning,
        /// <summary>
        /// ["<c>platform_warning</c>"] Platform warning
        /// </summary>
        [Map("platform_warning")]
        PlatformWarning,
        /// <summary>
        /// ["<c>user_limited</c>"] User limited
        /// </summary>
        [Map("user_limited")]
        UserLimited,
        /// <summary>
        /// ["<c>platform_limited</c>"] Platform limited
        /// </summary>
        [Map("platform_limited")]
        PlatformLimited
    }
}
