using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TradingBot.Common;

namespace TradingBot.Exchange.BTC
{
    /// <summary>
    /// Lighter order book from the official public stream (read-only connection).
    /// Docs: https://apidocs.lighter.xyz
    /// Product names are Lighter symbols, e.g. "BTC", "ETH". Market ids are looked up via the public REST API.
    /// </summary>
    public class C_FEED_LIGHTER : C_MARKET_FEED
    {
        public const string WS_URL = "wss://mainnet.zklighter.elliot.ai/stream?readonly=true";
        public const string ORDER_BOOKS_URL = "https://mainnet.zklighter.elliot.ai/api/v1/orderBooks";

        // Used only if the REST lookup fails.
        private static readonly Dictionary<string, int> FALLBACK_MARKET_IDS = new Dictionary<string, int>
        {
            { "ETH", 0 },
            { "BTC", 1 },
        };

        private class C_BOOK
        {
            public SortedDictionary<double, double> bids = new SortedDictionary<double, double>(Comparer<double>.Create((a, b) => b.CompareTo(a)));
            public SortedDictionary<double, double> asks = new SortedDictionary<double, double>();
        }

        private readonly Dictionary<int, string> m_dic_id_to_symbol = new Dictionary<int, string>();
        private readonly Dictionary<int, C_BOOK> m_dic_books = new Dictionary<int, C_BOOK>();

        public override string Name { get { return "Lighter"; } }

        protected override Uri get_url() { return new Uri(WS_URL); }

        protected override async Task prepare_async(CancellationToken token)
        {
            if (m_dic_id_to_symbol.Count == m_lst_symbols.Count)
                return;

            Dictionary<string, int> dic_remote = new Dictionary<string, int>();
            try
            {
                using (HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) })
                {
                    HttpResponseMessage rsp = await http.GetAsync(ORDER_BOOKS_URL, token).ConfigureAwait(false);
                    rsp.EnsureSuccessStatusCode();
                    JObject j = JObject.Parse(await rsp.Content.ReadAsStringAsync().ConfigureAwait(false));
                    JArray books = j["order_books"] as JArray;
                    if (books != null)
                    {
                        foreach (JToken ob in books)
                        {
                            string s_sym = (string)ob["symbol"];
                            JToken t_id = ob["market_id"];
                            if (s_sym != null && t_id != null && t_id.Type == JTokenType.Integer)
                                dic_remote[s_sym.ToUpperInvariant()] = (int)t_id;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (token.IsCancellationRequested)
                    throw;
                C_LOGER.output_proc($"Lighter market list lookup failed ({ex.Message}); using built-in ids.");
            }

            m_dic_id_to_symbol.Clear();
            foreach (string s_symbol in m_lst_symbols)
            {
                string s_key = s_symbol.ToUpperInvariant();
                int n_id;
                if (dic_remote.TryGetValue(s_key, out n_id) || FALLBACK_MARKET_IDS.TryGetValue(s_key, out n_id))
                {
                    m_dic_id_to_symbol[n_id] = s_symbol;
                    C_LOGER.output_proc($"Lighter : {s_symbol} = market {n_id}");
                }
                else
                {
                    C_LOGER.output_proc($"Lighter : unknown symbol {s_symbol}, it will have no price.");
                }
            }
        }

        protected override void on_connected()
        {
            m_dic_books.Clear();
        }

        protected override IEnumerable<string> get_subscribe_messages()
        {
            foreach (int n_id in m_dic_id_to_symbol.Keys)
            {
                JObject j = new JObject { ["type"] = "subscribe", ["channel"] = "order_book/" + n_id };
                yield return j.ToString(Formatting.None);
            }
        }

        protected override void on_message(string s_msg)
        {
            JObject j = JObject.Parse(s_msg);
            string s_type = (string)j["type"];

            if (s_type == "ping")
            {
                send_text("{\"type\":\"pong\"}");
                return;
            }

            bool is_snapshot = s_type == "subscribed/order_book";
            if (!is_snapshot && s_type != "update/order_book")
                return;

            // channel looks like "order_book:1"
            string s_channel = (string)j["channel"] ?? "";
            int n_pos = s_channel.LastIndexOfAny(new[] { ':', '/' });
            int n_id;
            if (n_pos < 0 || !int.TryParse(s_channel.Substring(n_pos + 1), out n_id))
                return;

            string s_symbol;
            if (!m_dic_id_to_symbol.TryGetValue(n_id, out s_symbol))
                return;

            JToken ob = j["order_book"];
            if (ob == null)
                return;

            C_BOOK book;
            if (!m_dic_books.TryGetValue(n_id, out book) || is_snapshot)
            {
                book = new C_BOOK();
                m_dic_books[n_id] = book;
            }

            apply_levels(book.bids, ob["bids"] as JArray);
            apply_levels(book.asks, ob["asks"] as JArray);

            if (book.bids.Count > 0 && book.asks.Count > 0)
                set_quote(s_symbol, book.bids.First().Key, book.asks.First().Key);
        }

        private static void apply_levels(SortedDictionary<double, double> side, JArray levels)
        {
            if (levels == null)
                return;
            foreach (JToken lvl in levels)
            {
                double d_price = to_double(lvl["price"]);
                double d_size = to_double(lvl["size"]);
                if (d_price <= 0)
                    continue;
                if (d_size <= 0)
                    side.Remove(d_price);   // size 0 = level removed
                else
                    side[d_price] = d_size;
            }
        }
    }

    public class C_EX_Lighter : C_EX_PAPER
    {
        private readonly C_FEED_LIGHTER m_feed = new C_FEED_LIGHTER();
        protected override C_MARKET_FEED feed { get { return m_feed; } }
    }
}
