using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using TradingBot.Common;

namespace TradingBot.Exchange
{
    /// <summary>
    /// Read-only market data from an exchange's public WebSocket.
    /// Holds no credentials and cannot place orders. Reconnects automatically.
    /// Subclasses supply the URL, subscription messages and message parsing.
    /// </summary>
    public abstract class C_MARKET_FEED
    {
        private class C_QUOTE
        {
            public double bid;
            public double ask;
            public DateTime time;
        }

        private const int RECONNECT_DELAY_MS = 2000;
        private const int STALE_QUOTE_MS = 5000;           // older quotes are treated as "no price"
        private const int MAX_MESSAGE_BYTES = 8 * 1024 * 1024;

        private readonly object m_lock = new object();
        private readonly Dictionary<string, C_QUOTE> m_dic_quotes = new Dictionary<string, C_QUOTE>();
        private readonly SemaphoreSlim m_send_lock = new SemaphoreSlim(1, 1);

        private CancellationTokenSource m_cts;
        private Task m_task;
        private volatile ClientWebSocket m_ws;
        private DateTime m_dt_updated = DateTime.MinValue;
        private CancellationToken m_token;

        protected List<string> m_lst_symbols = new List<string>();

        public abstract string Name { get; }
        protected abstract Uri get_url();
        protected abstract IEnumerable<string> get_subscribe_messages();
        protected abstract void on_message(string s_msg);

        /// <summary>Application-level ping text, or null if the exchange needs none.</summary>
        protected virtual string get_ping_message() { return null; }
        protected virtual int get_ping_interval_sec() { return 30; }

        /// <summary>Runs before each connect (e.g. resolve market ids over REST).</summary>
        protected virtual Task prepare_async(CancellationToken token) { return Task.FromResult(0); }

        /// <summary>Runs after each (re)connect, before subscribing. Reset any local book state here.</summary>
        protected virtual void on_connected() { }

        public void start(IEnumerable<string> symbols)
        {
            stop();
            m_lst_symbols = new List<string>(symbols);
            m_cts = new CancellationTokenSource();
            m_token = m_cts.Token;
            CancellationToken token = m_token;
            m_task = Task.Run(() => run_loop(token));
        }

        public void stop()
        {
            if (m_cts == null)
                return;
            m_cts.Cancel();
            try { if (m_task != null) m_task.Wait(3000); } catch { }
            m_cts.Dispose();
            m_cts = null;
            m_task = null;
            clear_quotes();
        }

        /// <summary>Latest best bid/ask. Returns false (and zeros) if there is no fresh price.</summary>
        public bool get_quote(string s_symbol, ref double d_ask, ref double d_bid)
        {
            lock (m_lock)
            {
                C_QUOTE q;
                if (!m_dic_quotes.TryGetValue(s_symbol, out q) ||
                    (DateTime.Now - q.time).TotalMilliseconds > STALE_QUOTE_MS)
                {
                    d_ask = 0;
                    d_bid = 0;
                    return false;
                }
                d_ask = q.ask;
                d_bid = q.bid;
                return true;
            }
        }

        public DateTime get_updated_time()
        {
            lock (m_lock)
                return m_dt_updated;
        }

        protected void set_quote(string s_symbol, double d_bid, double d_ask)
        {
            // Ignore empty or crossed books rather than feed a bad price to the strategy.
            if (d_bid <= 0 || d_ask <= 0 || d_bid >= d_ask)
                return;

            DateTime now = DateTime.Now;
            lock (m_lock)
            {
                m_dic_quotes[s_symbol] = new C_QUOTE { bid = d_bid, ask = d_ask, time = now };
                m_dt_updated = now;
            }
        }

        protected void clear_quotes()
        {
            lock (m_lock)
                m_dic_quotes.Clear();
        }

        /// <summary>Queue a text frame on the current connection (used for replies such as pong).</summary>
        protected void send_text(string s_text)
        {
            ClientWebSocket ws = m_ws;
            if (ws == null)
                return;
            Task t = send_async(ws, s_text, m_token);
        }

        protected static double to_double(JToken t)
        {
            if (t == null || t.Type == JTokenType.Null)
                return 0;
            double d;
            return double.TryParse((string)t, NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? d : 0;
        }

        private async Task send_async(ClientWebSocket ws, string s_text, CancellationToken token)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(s_text);
            await m_send_lock.WaitAsync(token).ConfigureAwait(false);
            try
            {
                if (ws.State == WebSocketState.Open)
                    await ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                    C_LOGER.output_proc($"{Name} send error: {ex.Message}");
            }
            finally
            {
                m_send_lock.Release();
            }
        }

        private async Task run_loop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await prepare_async(token).ConfigureAwait(false);

                    using (ClientWebSocket ws = new ClientWebSocket())
                    {
                        ws.Options.KeepAliveInterval = TimeSpan.FromSeconds(20);
                        await ws.ConnectAsync(get_url(), token).ConfigureAwait(false);
                        m_ws = ws;
                        on_connected();
                        C_LOGER.output_proc($"{Name} market data connected.");

                        foreach (string s_sub in get_subscribe_messages())
                            await send_async(ws, s_sub, token).ConfigureAwait(false);

                        using (CancellationTokenSource cts_conn = CancellationTokenSource.CreateLinkedTokenSource(token))
                        {
                            Task ping = ping_loop(ws, cts_conn.Token);
                            try
                            {
                                await receive_loop(ws, token).ConfigureAwait(false);
                            }
                            finally
                            {
                                cts_conn.Cancel();
                                try { await ping.ConfigureAwait(false); } catch { }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (token.IsCancellationRequested)
                        break;
                    C_LOGER.output_proc($"{Name} market data error: {ex.Message}");
                }
                finally
                {
                    m_ws = null;
                    clear_quotes();
                }

                if (token.IsCancellationRequested)
                    break;

                C_LOGER.output_proc($"{Name} WS closed, reconnecting...");
                try { await Task.Delay(RECONNECT_DELAY_MS, token).ConfigureAwait(false); }
                catch (OperationCanceledException) { break; }
            }

            C_LOGER.output_proc($"{Name} market data stopped.");
        }

        private async Task ping_loop(ClientWebSocket ws, CancellationToken token)
        {
            string s_ping = get_ping_message();
            if (s_ping == null)
                return;
            while (!token.IsCancellationRequested && ws.State == WebSocketState.Open)
            {
                await Task.Delay(TimeSpan.FromSeconds(get_ping_interval_sec()), token).ConfigureAwait(false);
                await send_async(ws, s_ping, token).ConfigureAwait(false);
            }
        }

        private async Task receive_loop(ClientWebSocket ws, CancellationToken token)
        {
            byte[] buffer = new byte[16 * 1024];
            using (MemoryStream ms = new MemoryStream())
            {
                while (ws.State == WebSocketState.Open && !token.IsCancellationRequested)
                {
                    ms.SetLength(0);
                    WebSocketReceiveResult r;
                    do
                    {
                        r = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), token).ConfigureAwait(false);
                        if (r.MessageType == WebSocketMessageType.Close)
                        {
                            try { await ws.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).ConfigureAwait(false); } catch { }
                            return;
                        }
                        ms.Write(buffer, 0, r.Count);
                        if (ms.Length > MAX_MESSAGE_BYTES)
                            throw new InvalidDataException("message too large");
                    } while (!r.EndOfMessage);

                    if (r.MessageType != WebSocketMessageType.Text)
                        continue;

                    string s_msg = Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
                    try
                    {
                        on_message(s_msg);
                    }
                    catch (Exception ex)
                    {
                        C_LOGER.output_proc($"{Name} message parse error: {ex.Message}");
                    }
                }
            }
        }
    }
}
