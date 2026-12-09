using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using TradingBot.Common;

namespace TradingBot.Exchange
{
    public class C_PRODUCT
    {
        public string s_name;
        public C_EX_BASE exchange;
        public double d_contract_size = 1;
        public double d_commission_percent = 0;
        public int n_digits = 0;
        public double d_price_min = 0;
        public double d_price_max = 0;

        public double bid;
        public double ask;
        public double mid;

        public virtual void update_price()
        {
            bid = get_bid();
            ask = get_ask();
            mid = (bid + ask) / 2;
        }

        public bool is_valid_price()
        {
            if ( get_mid() > d_price_min && get_mid() < d_price_max ) 
                return true;
            return false;
        }
        public DateTime get_updated_rates()
        {
            return exchange.get_updated_rates();
        }
        public void clear_positions_vt()
        {
            exchange.clear_positions_vt();
        }

        public bool cancel_all()
        {
            return exchange.cancel_all();
        }
        public void close_all_position(string s_bot_id)
        {
            //Clear Virtual positions
            exchange.close_all_position_vt(s_name);

            //Clear Real positions
            double dLots = exchange.get_total_lots_real(s_name, s_bot_id);
            if (Math.Abs(dLots) < CONST.ESP)
                return;

            E_TRADE_OP op = E_TRADE_OP.NONE;

            if (dLots > 0) // Buy 
                op = E_TRADE_OP.BUY_CLOSE;
            else // Sell
                op = E_TRADE_OP.SELL_CLOSE;

            double d_req_lots = Math.Abs(dLots);
            double d_req_price = 0;

            if (op == E_TRADE_OP.BUY_CLOSE) //Sell
                d_req_price = get_tick_price(0).bid;

            if (op == E_TRADE_OP.SELL_CLOSE) //Buy
                d_req_price = get_tick_price(0).ask;

            req_order(op, ref d_req_lots, ref d_req_price, E_ORDER_TYPE.MARKET, s_bot_id);
        }

        public bool get_pos_order_cnt(ref int n_pos_cnt, ref int n_order_cnt)
        {
            return exchange.get_pos_order_cnt(s_name, ref n_pos_cnt, ref n_order_cnt);
        }

        public void update_real_position()
        {
            exchange.update_real_position();
        }
        public bool update_real_order()
        {
            return exchange.update_real_order(s_name);
        }


        public bool is_position_match(string s_bot_id)
        {
            if (CTradingCore.m_eWork_mode != E_WORK_MODE.REALTIME)
                return true;

            exchange.update_real_position();

            if (Math.Abs(exchange.get_total_lots_vt(s_name, s_bot_id) - exchange.get_total_lots_real(s_name, s_bot_id)) < CONST.ESP)
                return true;
            return false;
        }

        public void do_match_virtual_to_real(string s_bot_id)
        {
            double dLots_real = exchange.get_total_lots_real(s_name, s_bot_id);
            double dLots_vt = exchange.get_total_lots_vt(s_name, s_bot_id);

            double dLots_diff = dLots_vt - dLots_real;

            double dAsk = get_tick_price(0).ask;
            double dBid = get_tick_price(0).bid;
            if (Math.Abs(dLots_diff) < CONST.ESP)
                return;

            if (dLots_diff > 0)
            {// new buy or close sell
                if (dLots_vt > 0)
                {// new buy
                    req_order(E_TRADE_OP.BUY, ref dLots_diff, ref dAsk, E_ORDER_TYPE.MARKET, s_bot_id);
                }
                else
                {// close sell
                    req_order(E_TRADE_OP.SELL_CLOSE, ref dLots_diff, ref dAsk, E_ORDER_TYPE.MARKET, s_bot_id);
                }
            }

            if (dLots_diff < 0)
            {// new sell or close buy
                if (dLots_vt < 0)
                {// new sell
                    req_order(E_TRADE_OP.SELL, ref dLots_diff, ref dBid, E_ORDER_TYPE.MARKET, s_bot_id);
                }
                else
                {// close buy
                    req_order(E_TRADE_OP.BUY_CLOSE, ref dLots_diff, ref dBid, E_ORDER_TYPE.MARKET, s_bot_id);
                }
            }
        }

        public void set_ema(int n_period)
        {
            exchange.set_ema(s_name, n_period);
        }

        public double get_ema(int n_period)
        {
            return exchange.get_ema(s_name,n_period);
        }

        public double get_std(int n_period)
        {
            return exchange.get_std(s_name, n_period);
        }

        public string get_exchange_name()
        {
            return exchange.s_name;
        }

        public double get_bid()
        {
            return exchange.get_bid(s_name);
        }
        public double get_ask()
        {
            return exchange.get_ask(s_name);
        }
        public double get_mid()
        {
            return exchange.get_mid(s_name);
        }

        public DateTime get_time()
        {
            return exchange.get_time(s_name);
        }

        public C_CACHE_PRICE get_catche()
        {
            return exchange.get_cache(s_name);
        }
        public C_PRICE_TICK get_tick_price(int nPos)
        {
            return exchange.get_tick_price(s_name, nPos);
        }

        public C_PRICE_MIN get_min_price(int nPos)
        {
            return exchange.get_min_price(s_name, nPos);
        }

        public int get_tick_count()
        {
            return exchange.get_tick_count(s_name);
        }

        public List<C_POS_ITEM> get_position_all_real(string s_bot_id)
        {
            return exchange.get_position_all_real(s_name, s_bot_id);
        }

        public List<C_POS_ITEM> get_position_all_vt(string s_bot_id)
        {
            return exchange.get_position_all_vt(s_name, s_bot_id);
        }
        public List<C_ORDER_ITEM> get_order_all_vt(string s_bot_id)
        {
            return exchange.get_order_all_vt(s_name, s_bot_id);
        }
        public C_ORDER_ITEM get_order_vt(string s_bot_id, int nID)
        {
            return exchange.get_order_vt(s_name, s_bot_id, nID);
        }

        public C_POS_ITEM get_position_vt(string s_bot_id, int nID)
        {
            return exchange.get_position_vt(s_name, s_bot_id, nID);
        }

        public double get_total_lots_real(string s_bot_id)
        {
            if ( CTradingCore.m_eWork_mode != E_WORK_MODE.REALTIME )
                return exchange.get_total_lots_vt(s_name, s_bot_id);
            return exchange.get_total_lots_real(s_name, s_bot_id);
        }
        
        public double get_total_lots_vt(string s_bot_id)
        {
            return exchange.get_total_lots_vt(s_name, s_bot_id);
        }
        public int get_order_count_vt(string s_bot_id, string s_comment_not = "")
        {
            return exchange.get_order_count_vt(s_name, s_bot_id, s_comment_not);
        }

        public int get_position_count_vt(string s_bot_id, string s_comment_not = "")
        {
            return exchange.get_position_count_vt(s_name, s_bot_id, s_comment_not);
        }
        public int get_position_count_real(string s_bot_id)
        {
            if (CTradingCore.m_eWork_mode != E_WORK_MODE.REALTIME)
                return exchange.get_position_count_vt(s_name, s_bot_id);
            return exchange.get_position_count_real(s_name, s_bot_id);
        }

        public int get_history_count_vt(string s_bot_id)
        {
            return exchange.get_history_count_vt(s_name, s_bot_id);
        }
        
        public void update_tp_sl(string s_product_name, double d_price, double dLots, E_TRADE_OP op, double d_tp, double d_sl)
        {
            exchange.update_tp_sl(s_product_name, d_price, dLots, op, d_tp, d_sl);
        }

        public bool cancel_order(string s_product_name, string s_order_id, E_TRADE_OP op)
        {
            return exchange.cancel_order(s_product_name, s_order_id, op);
        }
        public E_ORDER_RET req_order(E_TRADE_OP op, ref double dLots, ref double dPrice, E_ORDER_TYPE nOrderType, 
            string s_bot_id, string sComment = "", double dSlippage = 0, string s_order_id = "", bool b_reduce_only = true, bool b_reg_vt_pos = true)
        {
            return exchange.req_order(s_name, op, ref dLots, ref dPrice, nOrderType, s_bot_id, sComment, dSlippage, dLots, dPrice, default, s_order_id, b_reduce_only, b_reg_vt_pos);
        }
        public E_ORDER_RET req_order_tp_sl(E_TRADE_OP op, ref double dLots, ref double dPrice, E_ORDER_TYPE nOrderType,
            string s_bot_id, string sComment = "", double dSlippage = 0, double dTP = 0, double dSL = 0)
        {
            return exchange.req_order_tp_sl(s_name, op, ref dLots, ref dPrice, nOrderType, s_bot_id, sComment, dSlippage, dTP, dSL);
        }
        public void remove_virtual_order(string s_order_id, E_TRADE_OP op)
        {
            exchange.remove_virtual_order(s_order_id, op);
        }
        public double get_equity()
        {
            return exchange.get_equity();
        }

        public int get_order_status()
        {
            return exchange.get_order_status();
        }
        public void set_order_status(int n_status)
        {
            exchange.set_order_status(n_status);
        }
        public double get_funding_rates()
        {
            return exchange.get_funding_rates(s_name);
        }
        public bool get_pos_info(ref double d_size, ref double d_entry_price, ref bool b_is_buy)
        {
            return exchange.get_pos_info(s_name, ref d_size, ref d_entry_price, ref b_is_buy);
        }

        public void update_nonce()
        {
            exchange.update_nonce();
        }

        public void set_tp_sl(E_TRADE_OP op, double d_tp, double d_sl, double d_size)
        {
            exchange.set_tp_sl(s_name, op, d_tp, d_sl, d_size);
        }

        public bool is_market_time()
        {
            return exchange.is_market_time();
        }
    }
}
