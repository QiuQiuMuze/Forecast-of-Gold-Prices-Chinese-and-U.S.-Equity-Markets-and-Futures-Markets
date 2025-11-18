using System;
using System.Collections.Generic;
using System.Linq;

namespace FinanceChatAssistant
{
    /// <summary>
    /// Simple keyword-based domain restriction.
    /// </summary>
    public class DomainFilter
    {
        private readonly HashSet<string> _keywords = new(StringComparer.OrdinalIgnoreCase)
        {
            "gold",
            "黄金",
            "stock",
            "股市",
            "futures",
            "期货",
            "S&P",
            "上证",
            "上證",
            "恒生",
            "纳斯达克",
            "NASDAQ",
            "Dow",
            "道琼斯",
            "沪深",
            "外汇",
            "equity",
            "market",
            "指数",
            "index",
            "volatility",
            "price",
            "trend"
        };

        /// <summary>
        /// Returns true when the user text contains at least one allowed keyword.
        /// </summary>
        public bool IsAllowed(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            return _keywords.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase));
        }
    }
}
