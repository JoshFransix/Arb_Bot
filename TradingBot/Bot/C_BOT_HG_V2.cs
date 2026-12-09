using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TradingBot.Common;

namespace TradingBot.Bot
{
    public class C_BOT_HG_V2 : C_BOT_BASE
    {
        double ex_d_open_buy;
        double ex_d_close_buy;

        double ex_d_open_sell;
        double ex_d_close_sell;

        double ex_d_ma_diff;
        double ex_d_pos_step;

        double ex_d_slippage;
        
        double ex_d_hedge_size_01;
        double ex_d_hedge_size_02;
        double ex_d_equity_risk;

        int ex_n_ema_period;
        int ex_n_new_orders_for_check;
        int ex_n_update_rates_time_ms;
        int ex_n_force_close_cnt;

        private double _d_size_01 = 0;
        private double _d_size_02 = 0;

        private double _d_equity_01 = 0;
        private double _d_equity_02 = 0;

        private double _d_size_estimate = 0;

        private double _d_entry_price_01;
        private double _d_entry_price_02;

        private string _s_op_01 = "";
        private string _s_op_02 = "";

        private bool _b_is_waiting_for_filled = false;
        private bool _b_is_pos_match = false;

        private int _n_req_pos_check_cnt = 0;

        private DateTime _last_publish_vars = DateTime.Now;
        private DateTime _dt_check_pos = DateTime.Now;
        private DateTime _last_update_pos_info = DateTime.Now;

        private DateTime _dt_req_pos_check = DateTime.Now;

        private const double ZERO = 1e-6;

        C_CACHE_PRICE m_cache_diff_buy = new C_CACHE_PRICE(CONST.NO_SAVE);
        C_CACHE_PRICE m_cache_diff_sell = new C_CACHE_PRICE(CONST.NO_SAVE);

        public C_BOT_HG_V2(string s_name)
        {
            s_bot_name = s_name;
        }

        public override void onInit()
        {
            load_params();
            C_LOGER.set_bot_params(get_bot_params());
            
            m_cache_diff_buy.set_ema(ex_n_ema_period);
            m_cache_diff_sell.set_ema(ex_n_ema_period);

            base.onInit();
        }
        public override string load_params()
        {
            if (!m_params.get_val_double("d_open_buy", ref ex_d_open_buy))
                return "Error : d_open_buy";
            if (!m_params.get_val_double("d_close_buy", ref ex_d_close_buy))
                return "Error : d_close_buy";


            if (!m_params.get_val_double("d_open_sell", ref ex_d_open_sell))
                return "Error : d_open_sell";
            if (!m_params.get_val_double("d_close_sell", ref ex_d_close_sell))
                return "Error : d_close_sell";

            if (!m_params.get_val_double("d_ma_diff", ref ex_d_ma_diff))
                return "Error : d_ma_diff";

            if (!m_params.get_val_double("d_pos_step", ref ex_d_pos_step))
                return "Error : d_pos_step";


            if (!m_params.get_val_int("n_ema_period", ref ex_n_ema_period))
                return "Error : n_ema_period";
            
            if (!m_params.get_val_int("n_new_orders_for_check", ref ex_n_new_orders_for_check))
                return "Error : n_new_orders_for_check";

            if (!m_params.get_val_int("n_update_rates_time_ms", ref ex_n_update_rates_time_ms))
                return "Error : n_update_rates_time_ms";
            
            if (!m_params.get_val_int("n_force_close_cnt", ref ex_n_force_close_cnt))
                return "Error : n_force_close_cnt";

            if (!m_params.get_val_double("d_slippage", ref ex_d_slippage))
                return "Error : d_slippage";
            
            if (!m_params.get_val_double("d_hedge_size_01", ref ex_d_hedge_size_01))
                return "Error : d_hedge_size_01";
            
            if (!m_params.get_val_double("d_hedge_size_02", ref ex_d_hedge_size_02))
                return "Error : d_hedge_size_01";
            
            if (!m_params.get_val_double("d_equity_risk", ref ex_d_equity_risk))
                return "Error : d_equity_risk";

            return base.load_params();
        }

        private string get_bot_vars()
        {
            if (!(CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME || CTradingCore.is_simulate))
                return "";
            if ((DateTime.Now - _last_publish_vars).TotalMilliseconds < 1000)
                return "";

            _last_publish_vars = DateTime.Now;

            string sRet = "";

            JObject jVars = new JObject();

            jVars.Add("diff_buy", Math.Round(m_lst_product[_SECOND].bid - m_lst_product[_FIRST].ask,3));
            jVars.Add("diff_sell", Math.Round(m_lst_product[_FIRST].bid - m_lst_product[_SECOND].ask,3));

            jVars.Add("diff_buy_ma", Math.Round(m_cache_diff_buy.get_ema(ex_n_ema_period), 3));
            jVars.Add("diff_sell_ma", Math.Round(m_cache_diff_sell.get_ema(ex_n_ema_period),3));

            jVars.Add("ask_1", m_lst_product[_FIRST].ask);
            jVars.Add("bid_1", m_lst_product[_FIRST].bid);

            jVars.Add("ask_2", m_lst_product[_SECOND].ask);
            jVars.Add("bid_2", m_lst_product[_SECOND].bid);

            jVars.Add("op_01", _s_op_01);
            

            jVars.Add("pos_size_01", Math.Round(_d_size_01,4));
            jVars.Add("pos_size_02", Math.Round(_d_size_02,4));

            jVars.Add("entry_price_01", Math.Round(_d_entry_price_01,4));
            jVars.Add("entry_price_02", Math.Round(_d_entry_price_02,4));


            jVars.Add("equity_01", Math.Round(_d_equity_01,2));
            jVars.Add("equity_02", Math.Round(_d_equity_02,2));
            jVars.Add("equity", Math.Round(_d_equity_01 + _d_equity_02,2));

            jVars.Add("waiting_pos_match", _b_is_waiting_for_filled);
            jVars.Add("is_pos_match", _b_is_pos_match);
            jVars.Add("force_close_cnt", _n_force_close_cnt);

            foreach (KeyValuePair<string, string> kvp in jVars.ToObject<Dictionary<string, string>>())
            {
               sRet += string.Format("{0}={1}\r\n", kvp.Key, kvp.Value);
            }

            return sRet;
        }

        private void new_order(E_TRADE_OP op)
        {
            double d_bid_01 = m_lst_product[_FIRST].bid;
            double d_ask_01 = m_lst_product[_FIRST].ask;

            double d_bid_02 = m_lst_product[_SECOND].bid;
            double d_ask_02 = m_lst_product[_SECOND].ask;

            double d_price_req = 0;
            double d_lots = 0;

            if (op == E_TRADE_OP.BUY)
            {
                d_price_req = d_ask_01;
                d_lots = ex_d_lots;
                m_lst_product[_FIRST].req_order(E_TRADE_OP.BUY, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);

                d_price_req = d_bid_02;
                d_lots = ex_d_lots;
                m_lst_product[_SECOND].req_order(E_TRADE_OP.SELL, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
            }
            else
            {
                d_price_req = d_bid_01;
                d_lots = ex_d_lots;
                m_lst_product[_FIRST].req_order(E_TRADE_OP.SELL, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);

                d_price_req = d_ask_02;
                d_lots = ex_d_lots;
                m_lst_product[_SECOND].req_order(E_TRADE_OP.BUY, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
            }

            dec_allow_orders_cnt();

            _n_req_pos_check_cnt++;
            _dt_req_pos_check = DateTime.Now;
        }

        
        private void req_pos_check()
        {

            _b_is_waiting_for_filled = true;
            _dt_error_check_filled = DateTime.Now;
            _d_size_estimate = _d_size_01;
            _b_is_pos_match = false;
        }

        private bool is_insufficient_equity()
        {
            if (_d_equity_01 < ex_d_equity_risk) return true;
            if (_d_equity_02 < ex_d_equity_risk) return true;
            return false;
        }
        private void check_for_order()
        {
            if (ex_n_allow_orders_cnt == 0)
                return;

            if (_b_is_waiting_for_filled)
                return;

            if (!_b_is_pos_match)
                return;

            double d_bid_01 = m_lst_product[_FIRST].bid;
            double d_ask_01 = m_lst_product[_FIRST].ask;

            double d_bid_02 = m_lst_product[_SECOND].bid;
            double d_ask_02 = m_lst_product[_SECOND].ask;

            bool b_is_open = (_d_size_01 > 1e-8);

            double d_open_level = ex_d_open_buy;
            if (_d_size_01 >= ex_d_hedge_size_01)
                d_open_level = ex_d_open_buy + ex_d_pos_step;

            if (m_cache_diff_buy.get_ema(ex_n_ema_period) >= d_open_level - ex_d_ma_diff && d_ask_01 <= d_bid_02 - d_open_level)
            {//Check for Open Buy
                if (!ex_b_allow_new_session) return;
                if (_s_op_01 == "BUY" && _d_size_01 >= ex_d_hedge_size_01 + ex_d_hedge_size_02 - ZERO && _d_size_01 > ZERO) return;

                if (is_insufficient_equity()) return;

                new_order(E_TRADE_OP.BUY);
                _d_size_01 += ex_d_lots;
                _d_size_02 += ex_d_lots;
                return;
                //C_LOGER.output_proc($"BUY : {d_bid_02 - d_ask_01}");
            }

            double d_close_level = ex_d_close_buy;
            if (_d_size_01 > ex_d_hedge_size_01)
                d_close_level = ex_d_close_buy - ex_d_pos_step /2;

            if (b_is_open && _s_op_01 == "BUY")
            {//Check for Close Buy
                if (m_cache_diff_sell.get_ema(ex_n_ema_period) >= d_close_level - ex_d_ma_diff && d_ask_02 <= d_bid_01 - d_close_level)
                {
                    new_order(E_TRADE_OP.SELL);
                    _d_size_01 -= ex_d_lots;
                    _d_size_02 -= ex_d_lots;
                    return;
                    //C_LOGER.output_proc($"SELL : {d_bid_01 - d_ask_02}");
                }
            }

            d_open_level = ex_d_open_sell;
            if (_d_size_01 >= ex_d_hedge_size_01)
                d_open_level = ex_d_open_sell + ex_d_pos_step;

            if (m_cache_diff_sell.get_ema(ex_n_ema_period) >= d_open_level - ex_d_ma_diff && d_ask_02 <= d_bid_01 - d_open_level)
            {//Check for Open Sell
                if (!ex_b_allow_new_session) return;
                if (_s_op_01 == "SELL" && _d_size_01 >= ex_d_hedge_size_01 + ex_d_hedge_size_02 - ZERO && _d_size_01 > ZERO) return;
                if (is_insufficient_equity()) return;

                new_order(E_TRADE_OP.SELL);
                _d_size_01 += ex_d_lots;
                _d_size_02 += ex_d_lots;

                return;
                //C_LOGER.output_proc($"SELL : {d_ask_01 - d_bid_02}");
            }

            d_close_level = ex_d_close_sell;
            if (_d_size_01 > ex_d_hedge_size_01)
                d_close_level = ex_d_close_sell - ex_d_pos_step /2;

            if (b_is_open && _s_op_01 == "SELL")
            {//Check for Close Sell
                if (m_cache_diff_buy.get_ema(ex_n_ema_period) >= d_close_level - ex_d_ma_diff && d_ask_01 <= d_bid_02 - d_close_level)
                {
                    new_order(E_TRADE_OP.BUY);
                    _d_size_01 -= ex_d_lots;
                    _d_size_02 -= ex_d_lots;
                    return;
                    //C_LOGER.output_proc($"BUY : {d_bid_02 - d_ask_01}");
                }
            }
        }

        private void zero_allow_orders_cnt()
        {
            ex_n_allow_orders_cnt = 0;
            m_params.set_val("n_allow_orders_cnt", ex_n_allow_orders_cnt.ToString());
            if (CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME || CTradingCore.is_simulate)
                C_LOGER.set_bot_params(get_bot_params());
        }
        private void dec_allow_orders_cnt()
        {
            ex_n_allow_orders_cnt--;
            m_params.set_val("n_allow_orders_cnt", ex_n_allow_orders_cnt.ToString());
            if (CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME || CTradingCore.is_simulate)
                C_LOGER.set_bot_params(get_bot_params());
        }

        private void calc_data()
        {
            double d_diff = m_lst_product[_SECOND].bid - m_lst_product[_FIRST].ask;
            m_cache_diff_buy.push_tick(d_diff, d_diff, CTradingCore.time_cur);

            d_diff = m_lst_product[_FIRST].bid - m_lst_product[_SECOND].ask;
            m_cache_diff_sell.push_tick(d_diff, d_diff, CTradingCore.time_cur);
        }

        private bool is_updated_tick()
        {
            DateTime dt_updated_rates = m_lst_product[_FIRST].get_updated_rates();
            if ((DateTime.Now - dt_updated_rates).TotalMilliseconds > ex_n_update_rates_time_ms)
                return false;
            dt_updated_rates = m_lst_product[_SECOND].get_updated_rates();
            if ((DateTime.Now - dt_updated_rates).TotalMilliseconds > ex_n_update_rates_time_ms)
                return false;

            return true;
        }

        public override void onTick()
        {
            
            if (CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME || CTradingCore.is_simulate)
                C_LOGER.set_bot_vars(get_bot_vars());

            check_volatility();

            if (_n_req_pos_check_cnt == ex_n_new_orders_for_check || 
                (_n_req_pos_check_cnt > 0 && (DateTime.Now - _dt_req_pos_check).TotalSeconds > 1) )
            {
                req_pos_check();
                _n_req_pos_check_cnt = 0;
                return;
            }


            if (_b_is_waiting_for_filled)
            {
                check_filled();
                return;
            }

            if (!is_updated_tick())
                return;

            
            check_pos_match();
            calc_data();
            check_for_order();

            base.onTick();
        }

        private void check_volatility()
        {
            int n_cnt = m_lst_product[_FIRST].get_tick_count();
            double d_sum = 0;

            for (int i = 0; i < n_cnt; i++)
            {
                d_sum += m_lst_product[_FIRST].get_mid();
            }
            double d_avg = d_sum / (double) n_cnt;

            d_sum = 0;

            for ( int i = 0; i < n_cnt; i ++ )
            {
                d_sum += Math.Pow((d_avg - m_lst_product[_FIRST].get_mid()), 2);
            }

            d_sum = Math.Sqrt(d_sum);

            double d_std = d_sum / (double) n_cnt;

            double d_lots_std = ex_d_lots * d_std;

        }
        public override void onDeinit()
        {
            m_cache_diff_buy.clear_data();
            m_cache_diff_sell.clear_data();

            base.onDeinit();
        }


        private bool update_pos_info()
        {

            //if ( (DateTime.Now - _last_update_pos_info).TotalMilliseconds < 1000)
            //    return false;
            try
            {
                _d_equity_01 = m_lst_product[_FIRST].get_equity();
                _d_equity_02 = m_lst_product[_SECOND].get_equity();

                bool b_is_buy = false;
                if (m_lst_product[_FIRST].get_pos_info(ref _d_size_01, ref _d_entry_price_01, ref b_is_buy))
                {
                    if (b_is_buy)
                        _s_op_01 = "BUY";
                    else
                        _s_op_01 = "SELL";
                }
                else
                    return false;

                if (m_lst_product[_SECOND].get_pos_info(ref _d_size_02, ref _d_entry_price_02, ref b_is_buy))
                {
                    if (b_is_buy)
                        _s_op_02 = "BUY";
                    else
                        _s_op_02 = "SELL";
                }
                else
                    return false;
            }
            catch
            {
                return false;
            }

            _last_update_pos_info = DateTime.Now;

            return true;
        }

        private DateTime _dt_error_check_filled = DateTime.Now;

        private void check_filled()
        {
            if (!update_pos_info()) return;

            double d_size_remain_01 = Math.Abs(_d_size_estimate - _d_size_01);
            double d_size_remain_02 = Math.Abs(_d_size_estimate - _d_size_02);

            if (d_size_remain_01 < 1e-6 && d_size_remain_02 < 1e-6)
            {
                _b_is_waiting_for_filled = false;
                _b_is_pos_match = true;
                C_LOGER.output_proc($"{s_bot_id} : position filled! size_01 = {_d_size_01}, size_02 = {_d_size_02}, op_01 = {_s_op_01}");
                return;
            }

            if ( (DateTime.Now - _dt_error_check_filled).TotalSeconds > 10)
            {
                _b_is_waiting_for_filled = false;
                force_order_pos_for_match(_d_size_01, _d_size_02, _d_size_estimate);
            }
        }

        private void check_pos_match()
        {
            if (_n_req_pos_check_cnt > 0)
                return;

            if ((DateTime.Now - _dt_check_pos).TotalSeconds < 1)
                return;

            update_pos_info();

            _dt_check_pos = DateTime.Now;

            double d_close_size = Math.Abs(Math.Abs(_d_size_01) - Math.Abs(_d_size_02));
            if (d_close_size < 1e-8)
            {
                _b_is_pos_match = true;
                return;
            }
            _b_is_pos_match = false;
            //zero_allow_orders_cnt();
            
            C_LOGER.output_proc($"Check pos match error! bot = {s_bot_id}, size 1 = {_d_size_01}, size 2 = {_d_size_02}, op_1 = {_s_op_01}");
        }

        private int _n_force_close_cnt = 0;
        private void force_order_pos_for_match(double d_size_01, double d_size_02, double d_size_estimate)
        {
            if (_n_force_close_cnt > ex_n_force_close_cnt)
            {
                C_LOGER.output_proc($"Can't trading! bot = {s_bot_id}, force close count = {_n_force_close_cnt}");
                zero_allow_orders_cnt();
                _n_force_close_cnt = 0;
                return;
            }

            if (d_size_01 < ZERO && d_size_02 < ZERO)
            {
                C_LOGER.output_proc($"Don't need to force close. bot = {s_bot_id}, size_01 = {d_size_01}, size_02 = {d_size_02}");
                return;
            }

            if ( d_size_01 < ZERO && d_size_02 > ZERO )
            {
                if (_s_op_02 == "BUY")
                    _s_op_01 = "SELL";
                else
                    _s_op_01 = "BUY";
            }

            if (d_size_01 > ZERO && d_size_02 < ZERO)
            {
                if (_s_op_01 == "BUY")
                    _s_op_02 = "SELL";
                else
                    _s_op_02 = "BUY";
            }

            double d_bid_01 = m_lst_product[_FIRST].bid;
            double d_ask_01 = m_lst_product[_FIRST].ask;

            double d_bid_02 = m_lst_product[_SECOND].bid;
            double d_ask_02 = m_lst_product[_SECOND].ask;

            double d_price_req = 0;
            double d_lots = 0;

            if ( _s_op_01 == "BUY" )
            {
                if (d_size_estimate > d_size_01 + 1e-6)
                {//Open buy : First Buy
                    d_price_req = d_ask_01;
                    d_lots = d_size_estimate - d_size_01;
                    if ( d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6 ) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    m_lst_product[_FIRST].req_order(E_TRADE_OP.BUY, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force open first buy postion! bot = {s_bot_id}, size = {d_lots}");
                }

                if (d_size_estimate < d_size_01 - 1e-6)
                {//Close buy : First Sell
                    d_lots = d_size_01 - d_size_estimate;
                    if (d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    d_price_req = d_bid_01;
                    m_lst_product[_FIRST].req_order(E_TRADE_OP.SELL, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force close first buy postion! bot = {s_bot_id}, size = {d_lots}");
                }
            }
            
            if ( _s_op_01 == "SELL" )
            {
                if (d_size_estimate > d_size_01 + 1e-6)
                {//Open sell : First Buy
                    d_lots = d_size_estimate - d_size_01;
                    if (d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    d_price_req = d_bid_01;
                    m_lst_product[_FIRST].req_order(E_TRADE_OP.SELL, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force open first sell postion! bot = {s_bot_id}, size = {d_lots}");
                }

                if (d_size_estimate < d_size_01 - 1e-6)
                {//Close sell : First Sell
                    d_lots = d_size_01 - d_size_estimate;
                    if (d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    d_price_req = d_ask_01;
                    m_lst_product[_FIRST].req_order(E_TRADE_OP.BUY, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force close first sell postion! bot = {s_bot_id}, size = {d_lots}");
                }
            }

            if (_s_op_02 == "BUY")
            {
                if (d_size_estimate > d_size_02 + 1e-6)
                {//Open buy : Second Buy
                    d_lots = d_size_estimate - d_size_02;
                    if (d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    d_price_req = d_ask_02;
                    m_lst_product[_SECOND].req_order(E_TRADE_OP.BUY, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force open second buy postion! bot = {s_bot_id}, size = {d_lots}");
                }

                if (d_size_estimate < d_size_02 - 1e-6)
                {//Close buy : Second Sell
                    d_lots = d_size_02 - d_size_estimate;
                    if (d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    d_price_req = d_bid_02;
                    m_lst_product[_SECOND].req_order(E_TRADE_OP.SELL, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force close second buy postion! bot = {s_bot_id}, size = {d_lots}");
                }
            }

            if (_s_op_02 == "SELL")
            {
                if (d_size_estimate > d_size_02 + 1e-6)
                {//Open sell : Second Buy
                    d_lots = d_size_estimate - d_size_02;
                    if (d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    d_price_req = d_bid_02;
                    m_lst_product[_SECOND].req_order(E_TRADE_OP.SELL, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force open second sell postion! bot = {s_bot_id}, size = {d_lots}");
                }

                if (d_size_estimate < d_size_02 - 1e-6)
                {//Close sell : Second Sell
                    d_lots = d_size_02 - d_size_estimate;
                    if (d_lots > ex_d_lots * ex_n_new_orders_for_check + 1e-6) { C_LOGER.output_proc($"can't force operation error : d_size_01 = {d_size_01}, d_size_02 = {d_size_02}"); return; }
                    d_price_req = d_ask_02;
                    m_lst_product[_SECOND].req_order(E_TRADE_OP.BUY, ref d_lots, ref d_price_req, E_ORDER_TYPE.MARKET, s_bot_id, "", ex_d_slippage);
                    C_LOGER.output_proc($"Force close second sell postion! bot = {s_bot_id}, size = {d_lots}");
                }
            }

            _n_force_close_cnt++;

        }
    }
}
