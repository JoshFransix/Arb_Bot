using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TradingBot.Exchange.BTC
{
    /// <summary>
    /// Hyperliquid best bid/offer from the official public WebSocket.
    /// Docs: https://hyperliquid.gitbook.io/hyperliquid-docs/for-developers/api/websocket
    /// Product names are Hyperliquid coin names, e.g. "BTC", "ETH".
    /// </summary>
    public class C_FEED_HYPERLIQUID : C_MARKET_FEED
    {
        public const string WS_URL = "wss://api.hyperliquid.xyz/ws";

        public override string Name { get { return "Hyperliquid"; } }

        protected override Uri get_url() { return new Uri(WS_URL); }

        protected override IEnumerable<string> get_subscribe_messages()
        {
            foreach (string s_coin in m_lst_symbols)
            {
                JObject j = new JObject
                {
                    ["method"] = "subscribe",
                    ["subscription"] = new JObject { ["type"] = "bbo", ["coin"] = s_coin }
                };
                yield return j.ToString(Formatting.None);
            }
        }

        // The server closes connections idle for 60s.
        protected override string get_ping_message() { return "{\"method\":\"ping\"}"; }

        protected override void on_message(string s_msg)
        {
            JObject j = JObject.Parse(s_msg);
            if ((string)j["channel"] != "bbo")
                return;

            JToken data = j["data"];
            string s_coin = (string)data?["coin"];
            JArray bbo = data?["bbo"] as JArray;
            if (s_coin == null || bbo == null || bbo.Count < 2)
                return;
            if (bbo[0].Type == JTokenType.Null || bbo[1].Type == JTokenType.Null)
                return;

            set_quote(s_coin, to_double(bbo[0]["px"]), to_double(bbo[1]["px"]));
        }
    }

    public class C_EX_Hyperliquid : C_EX_PAPER
    {
        private readonly C_FEED_HYPERLIQUID m_feed = new C_FEED_HYPERLIQUID();
        protected override C_MARKET_FEED feed { get { return m_feed; } }
    }
}
