using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TradingBot.Exchange.BTC
{
    /// <summary>
    /// Aster perpetual futures best bid/ask from the official public market stream (bookTicker).
    /// Docs: https://github.com/asterdex/api-docs (aster-finance-futures-api.md, "Websocket Market Streams")
    /// Product names are Aster symbols, e.g. "btcusdt" (case-insensitive).
    /// </summary>
    public class C_FEED_ASTER : C_MARKET_FEED
    {
        public const string WS_URL = "wss://fstream.asterdex.com/ws";

        // exchange symbol (upper case) -> product name as written in exchanges.json
        private readonly Dictionary<string, string> m_dic_symbol_to_product = new Dictionary<string, string>();

        public override string Name { get { return "Aster"; } }

        protected override Uri get_url() { return new Uri(WS_URL); }

        protected override IEnumerable<string> get_subscribe_messages()
        {
            m_dic_symbol_to_product.Clear();
            JArray streams = new JArray();
            foreach (string s_product in m_lst_symbols)
            {
                m_dic_symbol_to_product[s_product.ToUpperInvariant()] = s_product;
                streams.Add(s_product.ToLowerInvariant() + "@bookTicker");
            }
            JObject j = new JObject { ["method"] = "SUBSCRIBE", ["params"] = streams, ["id"] = 1 };
            yield return j.ToString(Formatting.None);
        }

        protected override void on_message(string s_msg)
        {
            JObject j = JObject.Parse(s_msg);
            if ((string)j["e"] != "bookTicker")
                return;   // e.g. the {"result":null,"id":1} subscribe acknowledgement

            string s_symbol = (string)j["s"];
            string s_product;
            if (s_symbol == null || !m_dic_symbol_to_product.TryGetValue(s_symbol.ToUpperInvariant(), out s_product))
                return;

            set_quote(s_product, to_double(j["b"]), to_double(j["a"]));
        }
    }

    public class C_EX_Asterdex : C_EX_PAPER
    {
        private readonly C_FEED_ASTER m_feed = new C_FEED_ASTER();
        protected override C_MARKET_FEED feed { get { return m_feed; } }
    }
}
