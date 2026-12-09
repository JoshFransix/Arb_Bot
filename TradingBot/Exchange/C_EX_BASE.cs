using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TradingBot.Common;
using System.Windows.Forms;

namespace TradingBot.Exchange
{
    public class C_EX_BASE
    {
        public string s_name = "";
        public string s_auth;
        public string s_user_id;
        public string s_password;
        public string s_params;
        public DateTime _dt_updated_rates = DateTime.Now;

        public Dictionary<string, C_PRICE_TICK> dic_price_tick = new Dictionary<string, C_PRICE_TICK>();
        public Dictionary<string, C_CACHE_PRICE> dic_price_cache = new Dictionary<string, C_CACHE_PRICE>();

        public Dictionary<string, C_PRODUCT> dic_product = new Dictionary<string, C_PRODUCT>();

        public List<C_POS_ITEM> lst_position_vt = new List<C_POS_ITEM>();
        public List<C_POS_ITEM> lst_history_vt = new List<C_POS_ITEM>();

        public List<C_POS_ITEM> lst_position_real = new List<C_POS_ITEM>();
        public List<C_ORDER_ITEM> lst_order_real = new List<C_ORDER_ITEM>();

        public List<C_ORDER_ITEM> lst_order_vt = new List<C_ORDER_ITEM>();


        public C_ACCOUNT_INFO account_info = new C_ACCOUNT_INFO();
        public C_TRADE_REPORT trade_report = new C_TRADE_REPORT();

        private List<T_WORKTIME_ITEM> lst_market_time = new List<T_WORKTIME_ITEM>();

        public virtual bool init()
        {
            C_LOGER.output_proc(string.Format("Exchange Init : {0} ------>", s_name));
            account_info.init();
            trade_report.init();
            lst_position_vt.Clear();
            lst_position_real.Clear();
            lst_order_real.Clear();
            lst_history_vt.Clear();
            lst_order_vt.Clear();

            foreach (KeyValuePair<string, C_CACHE_PRICE> kvp in dic_price_cache)
                kvp.Value.init();

            
            if (CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME)
            {
                load_virtual_position();
                load_virtual_order();
            }

            return update_real_position();
        }

        public virtual void deinit()
        {
            C_LOGER.output_proc(string.Format("Exchange DeInit : {0} <------", s_name));
            foreach (KeyValuePair<string, C_CACHE_PRICE> kvp in dic_price_cache)
                kvp.Value.deinit();

            if (CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME)
            {
                save_virtual_pos();
                save_virtual_order();
            }


        }


        public void clear_positions_vt()
        {
            lst_position_vt.Clear();
        }

        public virtual DateTime get_updated_rates()
        {
            return _dt_updated_rates;
        }
        public virtual bool cancel_all()
        {
            return true;
        }
        public C_PRODUCT get_product(string s_product_name)
        {
            if ( dic_product.ContainsKey(s_product_name) )
                return dic_product[s_product_name];
            return null;
        }
        public virtual void update_nonce()
        {

        }

        public virtual int get_order_status()
        {
            return 0;
        }
        public virtual void set_order_status(int n_status)
        {
            
        }
        public virtual double get_equity()
        { 
            return 0;
        }
        public virtual double get_funding_rates(string s_product_name)
        {
            return 0;
        }

        public virtual bool get_pos_info(string s_product_name, ref double d_size, ref double d_entry_price, ref bool is_buy)
        {
            return true;
        }

        public virtual void set_tp_sl(string s_product_name, E_TRADE_OP op, double d_tp, double d_sl, double d_size)
        {

        }

        public virtual bool get_pos_order_cnt(string s_product_name, ref int n_pos_cnt, ref int n_order_cnt)
        {
            return true;
        }

        public virtual E_ERROR update_tick()
        {
            foreach (KeyValuePair<string, C_PRODUCT> kvp in dic_product)
                kvp.Value.update_price();

            foreach (KeyValuePair<string, C_CACHE_PRICE> kvp in dic_price_cache)
            {
                C_PRICE_TICK c_PRICE_TICK = dic_price_tick[kvp.Key];
                kvp.Value.push_tick(c_PRICE_TICK.ask, c_PRICE_TICK.bid, c_PRICE_TICK.time);
            }

            return E_ERROR.NONE;
        }

        private void load_virtual_order()
        {
            string sFile = "";
            sFile = Path.Combine(Application.StartupPath,
                    C_LOGER.PATH_VIRTUAL_ORDER + s_name + ".csv");

            if (!File.Exists(sFile))
                return;

            var xs = new XmlSerializer(typeof(List<C_ORDER_ITEM>));
            using (var sr = new StreamReader(sFile))
            {
                lst_order_vt = (List<C_ORDER_ITEM>)xs.Deserialize(sr);
            }

            return;
        }

        private void save_virtual_order()
        {
            string sFile = "";
            sFile = Path.Combine(Application.StartupPath,
                    C_LOGER.PATH_VIRTUAL_ORDER + s_name + ".csv");

            if (File.Exists(sFile))
                File.Delete(sFile);
            try
            {
                var xs = new XmlSerializer(typeof(List<C_ORDER_ITEM>));
                using (TextWriter sw = new StreamWriter(sFile))
                {
                    xs.Serialize(sw, lst_order_vt);
                }
            }
            catch
            {

            }
        }

        private void load_virtual_position()
        {
            return;
            string sFile = "";
            sFile = Path.Combine(Application.StartupPath,
                    C_LOGER.PATH_VIRTUAL_POSITION + s_name + ".csv");

            if (!File.Exists(sFile))
                return;

            var xs = new XmlSerializer(typeof(List<C_POS_ITEM>));
            using (var sr = new StreamReader(sFile))
            {
                lst_position_vt = (List<C_POS_ITEM>)xs.Deserialize(sr);
            }

            return;
        }

        private void save_virtual_pos()
        {
            return;
            string sFile = "";
            sFile = Path.Combine(Application.StartupPath,
                    C_LOGER.PATH_VIRTUAL_POSITION + s_name + ".csv");

            if (File.Exists(sFile))
                File.Delete(sFile);
            try
            {
                var xs = new XmlSerializer(typeof(List<C_POS_ITEM>));
                using (TextWriter sw = new StreamWriter(sFile))
                {
                    xs.Serialize(sw, lst_position_vt);
                }
            }
            catch
            {

            }
        }

        public void add_market_time(T_WORKTIME_ITEM t_WORKTIME_ITEM)
        {
            lst_market_time.Add(t_WORKTIME_ITEM);
        }

        public bool is_market_time()
        {
            if (lst_market_time.Count == 0)
                return true;
            
            DateTime dtNow = DateTime.Now;
            int n_cur_mins = dtNow.Hour * 60 + dtNow.Minute;

            foreach (T_WORKTIME_ITEM t_WORKTIME in lst_market_time)
            {
                if (n_cur_mins >= t_WORKTIME.start_mins && n_cur_mins <= t_WORKTIME.end_mins)
                    return true;
            }

            return false;
        }

        public void set_id_pwd(string sID, string sPwd)
        {
            s_user_id = sID;
            s_password = sPwd;
        }

        public void reg_product(string s_name, double d_contract_size, 
            double d_commission_percent, int n_digits, double d_price_min, double d_price_max)
        {
            dic_price_tick.Add(s_name, new C_PRICE_TICK());
            dic_price_cache.Add(s_name, new C_CACHE_PRICE(s_name));
            C_PRODUCT c_PRODUCT = new C_PRODUCT();
            c_PRODUCT.s_name = s_name;
            c_PRODUCT.d_contract_size = d_contract_size;
            c_PRODUCT.d_commission_percent = d_commission_percent;
            c_PRODUCT.n_digits = n_digits;
            c_PRODUCT.d_price_min = d_price_min;
            c_PRODUCT.d_price_max = d_price_max;

            c_PRODUCT.exchange = this;
            dic_product.Add(s_name, c_PRODUCT);

        }

        public double get_commission_percent(string s_name)
        {
            if (!dic_product.ContainsKey(s_name))
                return 0;
            return dic_product[s_name].d_commission_percent;
        }

        public double get_contract_size(string s_name)
        {
            if (!dic_product.ContainsKey(s_name))
                return 1.0;
            return dic_product[s_name].d_contract_size;
        }

        public void close_all_position_vt(string s_product_name)
        {

        }

        public double get_total_lots_real(string s_product_name, string s_bot_id)
        {
            double dRet = 0;
            foreach (C_POS_ITEM c_POS_ITEM in lst_position_real)
            {
                if (c_POS_ITEM.product_name == s_product_name && c_POS_ITEM.bot_id == s_bot_id)
                {
                    if (c_POS_ITEM.op == E_TRADE_OP.BUY)
                        dRet += c_POS_ITEM.lots_exc;
                    else if (c_POS_ITEM.op == E_TRADE_OP.SELL)
                        dRet -= c_POS_ITEM.lots_exc;
                }
            }
            return dRet;
        }

        public double get_total_lots_vt(string s_product_name, string s_bot_id)
        {
            double dRet = 0;
            foreach (C_POS_ITEM c_POS_ITEM in lst_position_vt)
            {
                if (c_POS_ITEM.product_name == s_product_name && c_POS_ITEM.bot_id == s_bot_id)
                {
                    if (c_POS_ITEM.op== E_TRADE_OP.BUY)
                        dRet += c_POS_ITEM.lots_exc;
                    else if (c_POS_ITEM.op == E_TRADE_OP.SELL)
                        dRet -= c_POS_ITEM.lots_exc;
                }
            }
            return dRet;
        }

        public void set_ema(string s_product_name, int n_period)
        {
            dic_price_cache[s_product_name].set_ema(n_period);
        }
        public double get_ema(string s_product_name, int n_period)
        {
            return dic_price_cache[s_product_name].get_ema(n_period);
        }
        public double get_std(string s_product_name, int n_period)
        {
            return dic_price_cache[s_product_name].get_std(n_period);
        }
        public double get_bid(string s_product_name)
        {
            return dic_price_tick[s_product_name].bid;
        }

        public double get_ask(string s_product_name)
        {
            return dic_price_tick[s_product_name].ask;
        }

        public double get_mid(string s_product_name)
        {
            return dic_price_tick[s_product_name].get_mid();
        }

        public DateTime get_time(string s_product_name)
        {
            return dic_price_tick[s_product_name].time;
        }

        public C_CACHE_PRICE get_cache(string s_product_name)
        {
            return dic_price_cache[s_product_name];
        }

        public C_PRICE_TICK get_tick_price(string s_product_name, int nPos)
        {
            return dic_price_cache[s_product_name].get_tick_price(nPos);
        }

        public C_PRICE_MIN get_min_price(string s_product_name, int nPos)
        {
            return dic_price_cache[s_product_name].get_min_price(nPos);
        }

        public int get_tick_count(string s_product_name)
        {
            return dic_price_cache[s_product_name].get_count_ticks();
        }

        public List<C_POS_ITEM> get_position_all_vt(string s_product_name, string s_bot_id)
        {
            List<C_POS_ITEM> lst_pos_ret = new List<C_POS_ITEM>();
            foreach (C_POS_ITEM c_POS_ITEM in lst_position_vt)
            {
                if (c_POS_ITEM.product_name == s_product_name)
                    lst_pos_ret.Add(c_POS_ITEM);
            }

            return lst_pos_ret;
        }

        public List<C_ORDER_ITEM> get_order_all_vt(string s_product_name, string s_bot_id)
        {
            List<C_ORDER_ITEM> lst_order_ret = new List<C_ORDER_ITEM>();
            foreach (C_ORDER_ITEM c_ORDER_ITEM in lst_order_vt)
            {
                if (c_ORDER_ITEM.product_name == s_product_name)
                    lst_order_ret.Add(c_ORDER_ITEM);
            }

            return lst_order_ret;
        }
        public List<C_ORDER_ITEM> get_order_all_real(string s_product_name, string s_bot_id)
        {
            List<C_ORDER_ITEM> lst_pos_ret = new List<C_ORDER_ITEM>();
            foreach (C_ORDER_ITEM c_ORDER_ITEM in lst_order_real)
            {
                if (c_ORDER_ITEM.product_name == s_product_name && c_ORDER_ITEM.bot_id == s_bot_id)
                    lst_pos_ret.Add(c_ORDER_ITEM);
            }
            return lst_pos_ret;
        }

        public List<C_POS_ITEM> get_position_all_real(string s_product_name, string s_bot_id)
        {
            List<C_POS_ITEM> lst_pos_ret = new List<C_POS_ITEM>();
            foreach (C_POS_ITEM c_POS_ITEM in lst_position_real)
            {
                if (c_POS_ITEM.product_name == s_product_name && c_POS_ITEM.bot_id == s_bot_id)
                    lst_pos_ret.Add(c_POS_ITEM);
            }

            return lst_pos_ret;
        }

        public C_POS_ITEM get_position_vt(string s_product_name, string s_bot_id, int nID)
        {
            int nCnt = 0;
            foreach (C_POS_ITEM c_POS_ITEM in lst_position_vt)
            {
                if (c_POS_ITEM.product_name == s_product_name && c_POS_ITEM.bot_id == s_bot_id)
                {
                    if ( nCnt == nID)
                        return c_POS_ITEM;
                    nCnt++;
                }
            }
            return null;
        }
        public C_ORDER_ITEM get_order_vt(string s_product_name, string s_bot_id, int nID)
        {
            int nCnt = 0;
            foreach (C_ORDER_ITEM c_ORDER_ITEM in lst_order_vt)
            {
                if (c_ORDER_ITEM.product_name == s_product_name && c_ORDER_ITEM.bot_id == s_bot_id)
                {
                    if (nCnt == nID)
                        return c_ORDER_ITEM;
                    nCnt++;
                }
            }
            return null;
        }
        public int get_order_count_vt(string s_product_name, string s_bot_id, string s_comment_not = "")
        {
            int nCnt = 0;
            foreach (C_ORDER_ITEM c_ORDER_ITEM in lst_order_vt)
            {
                if (c_ORDER_ITEM.product_name == s_product_name && c_ORDER_ITEM.bot_id == s_bot_id && c_ORDER_ITEM.comment != s_comment_not)
                    nCnt++;
            }
            return nCnt;
        }
        public int get_position_count_vt(string s_product_name, string s_bot_id, string s_comment_not = "")
        {
            int nCnt = 0;
            foreach (C_POS_ITEM c_POS_ITEM in lst_position_vt)
            {
                if (c_POS_ITEM.product_name == s_product_name && c_POS_ITEM.bot_id == s_bot_id && c_POS_ITEM.comment != s_comment_not)
                    nCnt++;
            }
            return nCnt;
        }

        public int get_position_count_real(string s_product_name, string s_bot_id)
        {
            int nCnt = 0;
            foreach (C_POS_ITEM c_POS_ITEM in lst_position_real)
            {
                if (c_POS_ITEM.product_name == s_product_name && c_POS_ITEM.bot_id == s_bot_id)
                    nCnt++;
            }
            return nCnt;
        }

        public int get_history_count_vt(string s_product_name, string s_bot_id)
        {
            if (lst_history_vt.Count == 0)
                return 0;
            int nRet = 0;
            try
            {
                foreach (C_POS_ITEM c_POS_ITEM in lst_history_vt)
                {
                    if (c_POS_ITEM.product_name == s_product_name && c_POS_ITEM.bot_id== s_bot_id)
                        nRet++;
                }
            }
            catch
            {
                //
            }

            return nRet;
        }

        public virtual E_ORDER_RET req_order_tp_sl(string s_product_name, E_TRADE_OP op, ref double dLots, ref double dPrice,
                                        E_ORDER_TYPE order_type, string s_bot_id, string sComment = "", double dSlippage = 0, double dTP = 0, double dSL = 0)
        {
            if (order_type == E_ORDER_TYPE.MARKET)
            {
                return reg_virtual_pos(s_product_name, op, ref dLots, ref dPrice, order_type, s_bot_id, sComment, dLots, dPrice, CTradingCore.time_cur);
            }

            return E_ORDER_RET.FULL_FILLED;
        }

        public virtual E_ORDER_RET req_order(string s_product_name, E_TRADE_OP op, ref double dLots, ref double dPrice, 
           E_ORDER_TYPE order_type, string s_bot_id, string sComment, double dSlippage,
           double dLots_exc = 0, double dPrice_exc = 0, DateTime dtTime_exc = default(DateTime), string s_order_id = "", bool b_reduce_only = true, bool b_reg_vt_pos = true)
        {
            if (order_type == E_ORDER_TYPE.MARKET)
            {
                if (op == E_TRADE_OP.BUY_CLOSE || op == E_TRADE_OP.SELL_CLOSE)
                {//For close order
                    return close_order(s_product_name, op, dLots, dPrice, order_type, s_bot_id, sComment, dLots_exc, dPrice_exc, dtTime_exc);
                }
                if ( b_reg_vt_pos)
                    return reg_virtual_pos(s_product_name, op, ref dLots, ref dPrice, order_type, s_bot_id, sComment, dLots_exc, dPrice_exc, dtTime_exc);
                return E_ORDER_RET.FULL_FILLED;
            }

            if ( order_type == E_ORDER_TYPE.PENDING_LIMIT || order_type == E_ORDER_TYPE.PENDING_STOP)
            {
                //if ( op == E_TRADE_OP.BUY_CLOSE || op == E_TRADE_OP.SELL_CLOSE )
                //{
                //    return remove_virtual_order(s_order_id);
                //}
                return reg_virtual_order(s_product_name, op, dLots, dPrice, s_bot_id, sComment, s_order_id);
            }

            return E_ORDER_RET.FULL_FILLED;
        }

        public virtual bool cancel_order(string s_product_name, string s_order_id, E_TRADE_OP op)
        {
            remove_virtual_order(s_order_id, op);
            return true;
        }
        public E_ORDER_RET remove_virtual_order(string s_order_id, E_TRADE_OP op)
        {
            foreach(C_ORDER_ITEM order_item in lst_order_vt)
            {
                if ( order_item.order_id == s_order_id && order_item.op == op)
                {
                    lst_order_vt.Remove(order_item);
                    return E_ORDER_RET.FULL_FILLED;
                }
            }

            return E_ORDER_RET.FAIL;
        }

        private E_ORDER_RET reg_virtual_order(string s_product_name, E_TRADE_OP op, double dLots, double dPrice, string s_bot_id, string sComment, string s_orderid)
        {
            C_ORDER_ITEM order_item = new C_ORDER_ITEM();

            order_item.product_name = s_product_name;
            order_item.op = op;
            order_item.lots = dLots;
            order_item.open_price = dPrice;
            order_item.bot_id = s_bot_id;
            order_item.comment = sComment;
            order_item.order_id = s_orderid;
            order_item.open_time = CTradingCore.time_cur;

            lst_order_vt.Add(order_item);
            return E_ORDER_RET.FULL_FILLED;
        }

        protected E_ORDER_RET close_order_mm(string s_product_name, E_TRADE_OP op, double dLots, double dPrice,
    E_ORDER_TYPE order_type, string s_bot_id, string sComment = "", double dLots_exc = 0,
    double dPrice_exc = 0, DateTime dtTime_exc = default(DateTime))
        {
            double dRemainLots = dLots_exc;
            C_POS_ITEM c_POS_ITEM;

            for (int i = lst_position_vt.Count - 1; i >= 0; i--)
            {
                c_POS_ITEM = lst_position_vt[i];

                if (c_POS_ITEM.product_name != s_product_name) continue;
                if (c_POS_ITEM.bot_id != s_bot_id) continue;
                if (c_POS_ITEM.comment != sComment) continue;

                if (!is_close_able_op(c_POS_ITEM.op, op)) continue;

                if (dRemainLots >= c_POS_ITEM.lots_exc - CONST.ESP)
                {
                    lst_position_vt.Remove(c_POS_ITEM);
                    c_POS_ITEM.comment += "@";
                    c_POS_ITEM.comment += sComment;
                    c_POS_ITEM.close_price_req = dPrice;
                    c_POS_ITEM.close_price_exc = dPrice_exc;
                    c_POS_ITEM.close_time_req = dic_price_tick[s_product_name].time;
                    c_POS_ITEM.close_time_exc = dtTime_exc;
                    c_POS_ITEM.settle_profit_vt();
                    add_history(c_POS_ITEM);
                    dRemainLots -= c_POS_ITEM.lots_exc;
                }
                else
                {
                    c_POS_ITEM.lots_exc -= dRemainLots;
                    c_POS_ITEM.settle_profit_vt();

                    c_POS_ITEM = new C_POS_ITEM(c_POS_ITEM);

                    c_POS_ITEM.lots_exc = dRemainLots;
                    c_POS_ITEM.comment += "@";
                    c_POS_ITEM.comment += sComment;
                    c_POS_ITEM.close_price_req = dPrice;
                    c_POS_ITEM.close_price_exc = dPrice_exc;
                    c_POS_ITEM.close_time_req = dic_price_tick[s_product_name].time;
                    c_POS_ITEM.close_time_exc = dtTime_exc;
                    c_POS_ITEM.settle_profit_vt();
                    add_history(c_POS_ITEM);
                    dRemainLots = 0;
                }

                if (Math.Abs(dRemainLots) < CONST.ESP)
                    break;
            }
            E_ORDER_RET eRet = E_ORDER_RET.PARTIAL_FILLED;
            if (Math.Abs(dLots - dLots_exc) < CONST.ESP)
                eRet = E_ORDER_RET.FULL_FILLED;
            if (Math.Abs(dLots_exc) < CONST.ESP)
                eRet = E_ORDER_RET.FAIL;
            return eRet;
        }

        protected E_ORDER_RET close_order(string s_product_name, E_TRADE_OP op, double dLots, double dPrice, 
            E_ORDER_TYPE order_type, string s_bot_id, string sComment = "", double dLots_exc = 0, 
            double dPrice_exc = 0, DateTime dtTime_exc = default(DateTime))
        {
            double dRemainLots = dLots_exc;
            C_POS_ITEM c_POS_ITEM;
      
            for (int i = lst_position_vt.Count - 1; i >= 0; i--)
            {
                c_POS_ITEM = lst_position_vt[i];

                if (c_POS_ITEM.product_name != s_product_name) continue;
                if (c_POS_ITEM.bot_id != s_bot_id) continue;
                if ( sComment != "" && c_POS_ITEM.comment != sComment  ) continue;

                if (!is_close_able_op(c_POS_ITEM.op, op)) continue;

                if (dRemainLots >= c_POS_ITEM.lots_exc - CONST.ESP)
                {
                    lst_position_vt.Remove(c_POS_ITEM);
                    c_POS_ITEM.comment += "@";
                    c_POS_ITEM.comment += sComment;
                    c_POS_ITEM.close_price_req = dPrice;
                    c_POS_ITEM.close_price_exc = dPrice_exc;
                    c_POS_ITEM.close_time_req = dic_price_tick[s_product_name].time;
                    c_POS_ITEM.close_time_exc = dtTime_exc;
                    c_POS_ITEM.settle_profit_vt();
                    add_history(c_POS_ITEM);
                    dRemainLots -= c_POS_ITEM.lots_exc;
                }
                else
                {
                    c_POS_ITEM.lots_exc -= dRemainLots;
                    c_POS_ITEM.settle_profit_vt();

                    c_POS_ITEM = new C_POS_ITEM(c_POS_ITEM);

                    c_POS_ITEM.lots_exc = dRemainLots;
                    c_POS_ITEM.comment += "@";
                    c_POS_ITEM.comment += sComment;
                    c_POS_ITEM.close_price_req = dPrice;
                    c_POS_ITEM.close_price_exc = dPrice_exc;
                    c_POS_ITEM.close_time_req = dic_price_tick[s_product_name].time;
                    c_POS_ITEM.close_time_exc = dtTime_exc;
                    c_POS_ITEM.settle_profit_vt();
                    add_history(c_POS_ITEM);
                    dRemainLots = 0;
                }

                if (Math.Abs(dRemainLots) < CONST.ESP)
                    break;
            }
            E_ORDER_RET eRet = E_ORDER_RET.PARTIAL_FILLED;
            if (Math.Abs(dLots - dLots_exc) < CONST.ESP)
                eRet = E_ORDER_RET.FULL_FILLED;
            if (Math.Abs(dLots_exc) < CONST.ESP)
                eRet = E_ORDER_RET.FAIL;
            return eRet;
        }
        private bool is_close_able_op(E_TRADE_OP pos_op, E_TRADE_OP req_op)
        {
            if (req_op == E_TRADE_OP.BUY_CLOSE && pos_op == E_TRADE_OP.BUY)
                return true;

            if (req_op == E_TRADE_OP.SELL_CLOSE && pos_op == E_TRADE_OP.SELL)
                return true;
            return false;
        }
        private void add_history(C_POS_ITEM c_POS_ITEM)
        {
            c_POS_ITEM.close_time_exc = dic_price_tick[c_POS_ITEM.product_name].time;

            lst_history_vt.Add(c_POS_ITEM);
            trade_report.profit += c_POS_ITEM.profit_real; // Update Profit
        }

        protected E_ORDER_RET reg_virtual_pos(string s_product_name, E_TRADE_OP op, ref double dLots, ref double dPrice, 
            E_ORDER_TYPE nOrderType, string s_bot_id, string sComment = "", double dLots_exc = 0, 
            double dPrice_exc = 0, DateTime dtTime_exc = default(DateTime), string s_order_id = "")
        {

            if (dLots_exc == 0) dLots_exc = dLots;
            if (dPrice_exc == 0) dPrice_exc = dPrice;

            if (dtTime_exc == default(DateTime)) dtTime_exc = dic_price_tick[s_product_name].time;

            if (op == E_TRADE_OP.BUY || op == E_TRADE_OP.SELL)
            {//For new order
                C_POS_ITEM c_POS_ITEM = new C_POS_ITEM();
                c_POS_ITEM.open_time_req = dic_price_tick[s_product_name].time;
                c_POS_ITEM.open_time_exc = dtTime_exc;

                c_POS_ITEM.open_price_req = dPrice;
                c_POS_ITEM.open_price_exc = dPrice_exc;

                c_POS_ITEM.lots_req = dLots;
                c_POS_ITEM.lots_exc = dLots_exc;

                c_POS_ITEM.op = op;
                c_POS_ITEM.product_name = s_product_name;
                c_POS_ITEM.profit_vt = 0;
                c_POS_ITEM.bot_id = s_bot_id;
                c_POS_ITEM.comment = sComment;
                c_POS_ITEM.config_contract_size = dic_product[s_product_name].d_contract_size;
                c_POS_ITEM.config_commission = dic_product[s_product_name].d_commission_percent;
                c_POS_ITEM.order_id = s_order_id;

                lst_position_vt.Add(c_POS_ITEM);
            }


            E_ORDER_RET eRet = E_ORDER_RET.PARTIAL_FILLED;
            if (Math.Abs(dLots - dLots_exc) < CONST.ESP)
                eRet = E_ORDER_RET.FULL_FILLED;
            if (Math.Abs(dLots_exc) < CONST.ESP)
                eRet = E_ORDER_RET.FAIL;

            update_real_position();
            return eRet;
        }

        public virtual void make_report()
        {

        }
        public virtual bool update_real_position()
        {
            return true;
        }
        public virtual bool update_real_order(string s_product_name, double d_slippage_ms = 1500)
        {
            return true;
        }

        public virtual void update_account_info()
        {

        }

        public virtual void update_tp_sl(string s_product_name, double d_price, double dLots, E_TRADE_OP op, double d_tp, double d_sl)
        {
            if (lst_position_vt.Count == 0)
                return;
            lst_position_vt[0].tp = d_tp;
            lst_position_vt[0].sl = d_sl;
        }
    }
}
