using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using TradingBot.Common;

namespace TradingBot.Exchange
{
    /// <summary>
    /// Paper-trading exchange: live public prices from a C_MARKET_FEED, simulated fills.
    /// Nothing in this build can send an order to a real exchange, and no API keys are read.
    ///
    /// Fill model: market orders fill in full at the current best price (buy at ask, sell at bid),
    /// netted against opposite open positions first (one-way position mode, like the real venues).
    /// No queue position, partial fills, latency or funding are modeled.
    /// </summary>
    public abstract class C_EX_PAPER : C_EX_BASE
    {
        public const bool LIVE_TRADING_AVAILABLE = false;
        public const double DEFAULT_PAPER_BALANCE = 10000;

        private double m_d_paper_balance = DEFAULT_PAPER_BALANCE;

        protected abstract C_MARKET_FEED feed { get; }

        public override bool init()
        {
            m_d_paper_balance = read_paper_balance();
            feed.start(dic_product.Keys);
            C_LOGER.output_proc($"{s_name} : PAPER mode, starting balance = {m_d_paper_balance}. No orders are sent to the exchange.");
            return base.init();
        }

        public override void deinit()
        {
            feed.stop();
            base.deinit();
        }

        public override E_ERROR update_tick()
        {
            double d_ask = 0;
            double d_bid = 0;

            foreach (KeyValuePair<string, C_PRODUCT> kvp in dic_product)
            {
                if (!feed.get_quote(kvp.Key, ref d_ask, ref d_bid))
                {
                    C_LOGER.output_proc($"{s_name} getRates : no fresh price for {kvp.Key} (connecting or stale)");
                    return E_ERROR.INVALID_PRICE;
                }
                dic_price_tick[kvp.Key].ask = d_ask;
                dic_price_tick[kvp.Key].bid = d_bid;
                dic_price_tick[kvp.Key].time = CTradingCore.time_cur;
            }
            return base.update_tick();
        }

        public override DateTime get_updated_rates()
        {
            return feed.get_updated_time();
        }

        public override E_ORDER_RET req_order(string s_product_name, E_TRADE_OP op, ref double dLots, ref double dPrice,
                                        E_ORDER_TYPE order_type, string s_bot_id, string sComment = "", double dSlippage = 0,
                                        double dLots_exc = 0, double dPrice_exc = 0, DateTime dtTime_exc = default(DateTime), string s_order_id = "",
                                        bool b_reduce_only = true, bool b_reg_vt_pos = true)
        {
            if (order_type != E_ORDER_TYPE.MARKET)
            {
                // Pending orders are only recorded (as before); they are never sent anywhere.
                return base.req_order(s_product_name, op, ref dLots, ref dPrice, order_type, s_bot_id, sComment, dSlippage,
                    dLots_exc, dPrice_exc, dtTime_exc, s_order_id, b_reduce_only, b_reg_vt_pos);
            }

            if (!dic_price_tick.ContainsKey(s_product_name) || dLots <= CONST.ESP)
                return E_ORDER_RET.FAIL;

            switch (op)
            {
                case E_TRADE_OP.BUY:
                    return paper_fill(s_product_name, true, dLots, s_bot_id, sComment, false);
                case E_TRADE_OP.SELL:
                    return paper_fill(s_product_name, false, dLots, s_bot_id, sComment, false);
                case E_TRADE_OP.BUY_CLOSE:   // close a long = sell
                    return paper_fill(s_product_name, false, dLots, s_bot_id, sComment, true);
                case E_TRADE_OP.SELL_CLOSE:  // close a short = buy
                    return paper_fill(s_product_name, true, dLots, s_bot_id, sComment, true);
                default:
                    return E_ORDER_RET.FAIL;
            }
        }

        public override E_ORDER_RET req_order_tp_sl(string s_product_name, E_TRADE_OP op, ref double dLots, ref double dPrice,
                                        E_ORDER_TYPE order_type, string s_bot_id, string sComment = "", double dSlippage = 0, double dTP = 0, double dSL = 0)
        {
            // TP/SL legs are not simulated; the entry is filled like a normal order.
            return req_order(s_product_name, op, ref dLots, ref dPrice, order_type, s_bot_id, sComment, dSlippage);
        }

        private E_ORDER_RET paper_fill(string s_product_name, bool is_buy, double d_lots, string s_bot_id, string s_comment, bool b_reduce_only)
        {
            C_PRICE_TICK tick = dic_price_tick[s_product_name];
            double d_fill = is_buy ? tick.ask : tick.bid;
            if (d_fill <= CONST.ESP)
            {
                C_LOGER.output_proc($"[PAPER] {s_name} {s_product_name} : no price, order rejected.");
                return E_ORDER_RET.FAIL;
            }

            // Buying reduces shorts first, selling reduces longs first.
            E_TRADE_OP op_opposite = is_buy ? E_TRADE_OP.SELL : E_TRADE_OP.BUY;
            E_TRADE_OP op_close = is_buy ? E_TRADE_OP.SELL_CLOSE : E_TRADE_OP.BUY_CLOSE;
            E_TRADE_OP op_open = is_buy ? E_TRADE_OP.BUY : E_TRADE_OP.SELL;

            double d_opposite = 0;
            foreach (C_POS_ITEM p in lst_position_vt)
            {
                if (p.product_name == s_product_name && p.bot_id == s_bot_id && p.op == op_opposite)
                    d_opposite += p.lots_exc;
            }

            double d_close = Math.Min(d_lots, d_opposite);
            double d_open = b_reduce_only ? 0 : d_lots - d_close;

            if (d_close > CONST.ESP)
                close_order(s_product_name, op_close, d_close, d_fill, E_ORDER_TYPE.MARKET, s_bot_id, "", d_close, d_fill, CTradingCore.time_cur);

            if (d_open > CONST.ESP)
            {
                double d_l = d_open;
                double d_p = d_fill;
                reg_virtual_pos(s_product_name, op_open, ref d_l, ref d_p, E_ORDER_TYPE.MARKET, s_bot_id, s_comment, d_open, d_fill, CTradingCore.time_cur);
            }

            C_LOGER.output_proc($"[PAPER] {s_name} {(is_buy ? "BUY" : "SELL")} {s_product_name} {d_lots} @ {d_fill} (closed {d_close}, opened {d_open})");

            if (d_close + d_open < CONST.ESP)
                return E_ORDER_RET.FAIL;
            return (Math.Abs(d_close + d_open - d_lots) < CONST.ESP) ? E_ORDER_RET.FULL_FILLED : E_ORDER_RET.PARTIAL_FILLED;
        }

        /// <summary>Net simulated position for a product (all bots). Size is unsigned; is_buy gives the side.</summary>
        public override bool get_pos_info(string s_product_name, ref double d_size, ref double d_entry_price, ref bool is_buy)
        {
            double d_net = 0;
            foreach (C_POS_ITEM p in lst_position_vt)
            {
                if (p.product_name != s_product_name)
                    continue;
                d_net += (p.op == E_TRADE_OP.BUY) ? p.lots_exc : -p.lots_exc;
            }
            d_net = Math.Round(d_net, 8);

            is_buy = d_net > 0;
            d_size = Math.Abs(d_net);
            d_entry_price = 0;

            if (d_size > CONST.ESP)
            {
                E_TRADE_OP op_side = is_buy ? E_TRADE_OP.BUY : E_TRADE_OP.SELL;
                double d_lots = 0;
                double d_cost = 0;
                foreach (C_POS_ITEM p in lst_position_vt)
                {
                    if (p.product_name != s_product_name || p.op != op_side)
                        continue;
                    d_lots += p.lots_exc;
                    d_cost += p.lots_exc * p.open_price_exc;
                }
                if (d_lots > CONST.ESP)
                    d_entry_price = d_cost / d_lots;
            }
            return true;
        }

        public override bool get_pos_order_cnt(string s_product_name, ref int n_pos_cnt, ref int n_order_cnt)
        {
            double d_size = 0, d_entry = 0;
            bool is_buy = false;
            get_pos_info(s_product_name, ref d_size, ref d_entry, ref is_buy);
            n_pos_cnt = d_size > CONST.ESP ? 1 : 0;

            n_order_cnt = 0;
            foreach (C_ORDER_ITEM o in lst_order_vt)
            {
                if (o.product_name == s_product_name)
                    n_order_cnt++;
            }
            return true;
        }

        /// <summary>Paper equity = starting balance + realized P&L (after commission) + unrealized P&L at current prices.</summary>
        public override double get_equity()
        {
            double d_realized = 0;
            foreach (C_POS_ITEM p in lst_history_vt)
                d_realized += p.profit_vt;

            double d_unrealized = 0;
            foreach (C_POS_ITEM p in lst_position_vt)
            {
                C_PRICE_TICK tick;
                if (!dic_price_tick.TryGetValue(p.product_name, out tick))
                    continue;
                if (p.op == E_TRADE_OP.BUY && tick.bid > CONST.ESP)
                    d_unrealized += (tick.bid - p.open_price_exc) * p.lots_exc * p.config_contract_size;
                if (p.op == E_TRADE_OP.SELL && tick.ask > CONST.ESP)
                    d_unrealized += (p.open_price_exc - tick.ask) * p.lots_exc * p.config_contract_size;
            }

            return m_d_paper_balance + d_realized + d_unrealized;
        }

        public override bool cancel_all()
        {
            lst_order_vt.Clear();
            return true;
        }

        public override void set_tp_sl(string s_product_name, E_TRADE_OP op, double d_tp, double d_sl, double d_size)
        {
            C_LOGER.output_proc($"[PAPER] {s_name} set_tp_sl ignored (TP/SL is not simulated).");
        }

        public override double get_funding_rates(string s_product_name)
        {
            return 0;
        }

        private double read_paper_balance()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(s_params))
                {
                    JToken t = JObject.Parse(s_params)["paper_balance"];
                    if (t != null)
                    {
                        double d = Convert.ToDouble((string)t, System.Globalization.CultureInfo.InvariantCulture);
                        if (d > 0)
                            return d;
                    }
                }
            }
            catch
            {
                C_LOGER.output_proc($"{s_name} : invalid paper_balance in exchanges.json, using {DEFAULT_PAPER_BALANCE}.");
            }
            return DEFAULT_PAPER_BALANCE;
        }
    }
}
