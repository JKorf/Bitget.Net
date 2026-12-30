using Bitget.Net.Enums;
using Bitget.Net.Enums.V2;
using CryptoExchange.Net.SharedApis;

namespace Bitget.Net
{
    internal static class BitgetUtils
    {
        /// <summary>
        /// Get the spot interval for a shared interval, in UTC where Bitget would otherwise use UTC+8
        /// </summary>
        public static KlineInterval GetSpotKlineInterval(SharedKlineInterval interval) => interval switch
        {
            SharedKlineInterval.SixHours => KlineInterval.SixHourUtc,
            SharedKlineInterval.TwelveHours => KlineInterval.TwelfHourUtc,
            SharedKlineInterval.OneDay => KlineInterval.OneDayUtc,
            SharedKlineInterval.OneWeek => KlineInterval.OneWeekUtc,
            SharedKlineInterval.OneMonth => KlineInterval.OneMonthUtc,
            _ => (KlineInterval)interval
        };

        /// <summary>
        /// Get the futures interval for a shared interval, in UTC where Bitget would otherwise use UTC+8
        /// </summary>
        public static BitgetFuturesKlineInterval GetFuturesKlineInterval(SharedKlineInterval interval) => interval switch
        {
            SharedKlineInterval.SixHours => BitgetFuturesKlineInterval.SixHourUtc,
            SharedKlineInterval.TwelveHours => BitgetFuturesKlineInterval.TwelfHourUtc,
            SharedKlineInterval.OneDay => BitgetFuturesKlineInterval.OneDayUtc,
            SharedKlineInterval.OneWeek => BitgetFuturesKlineInterval.OneWeekUtc,
            SharedKlineInterval.OneMonth => BitgetFuturesKlineInterval.OneMonthUtc,
            _ => (BitgetFuturesKlineInterval)interval
        };

        /// <summary>
        /// Get the stream interval for a shared interval, in UTC where Bitget would otherwise use UTC+8
        /// </summary>
        public static BitgetStreamKlineIntervalV2 GetStreamKlineInterval(SharedKlineInterval interval) => interval switch
        {
            SharedKlineInterval.SixHours => BitgetStreamKlineIntervalV2.SixHoursUtc,
            SharedKlineInterval.TwelveHours => BitgetStreamKlineIntervalV2.TwelveHoursUtc,
            SharedKlineInterval.OneDay => BitgetStreamKlineIntervalV2.OneDayUtc,
            SharedKlineInterval.OneWeek => BitgetStreamKlineIntervalV2.OneWeekUtc,
            SharedKlineInterval.OneMonth => BitgetStreamKlineIntervalV2.OneMonthUtc,
            _ => (BitgetStreamKlineIntervalV2)interval
        };

        /// <summary>
        /// Get the end time to request klines with. Bitget leaves out the kline at the start time when the range is a whole number of klines
        /// </summary>
        public static DateTime? GetKlinesEndTime(DateTime? startTime, DateTime? endTime, SharedKlineInterval interval)
        {
            if (endTime == null || endTime == DateTime.MinValue || endTime.Value.Ticks % TimeSpan.TicksPerMinute != 0)
                return endTime;

            if (startTime != null)
            {
                if (startTime >= endTime || startTime.Value.Ticks % TimeSpan.TicksPerMinute != 0)
                    return endTime;

                // From 1 hour up Bitget returns nothing for an end time 1 ms earlier if the start time is 1439 or more klines ago
                if (interval >= SharedKlineInterval.OneHour && DateTime.UtcNow - startTime.Value >= TimeSpan.FromSeconds(1439d * (int)interval))
                    return endTime;
            }

            // The kline at the end time is filtered out anyway
            return endTime.Value.AddMilliseconds(-1);
        }
    }
}
