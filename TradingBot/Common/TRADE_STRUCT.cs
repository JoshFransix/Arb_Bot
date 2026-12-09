using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingBot.Common
{
    public static class TRADE
    {
        public static E_TRADE_OP str_to_op(string sOP)
        {
            switch (sOP)
            {
                case "BUY":
                    return E_TRADE_OP.BUY;
                case "BUY_CLOSE":
                    return E_TRADE_OP.BUY_CLOSE;
                case "SELL":
                    return E_TRADE_OP.SELL;
                case "SELL_CLOSE":
                    return E_TRADE_OP.SELL_CLOSE;
                default:
                    return E_TRADE_OP.NONE;
            }
        }

        public static bool is_contain(int nParent, int nChild)
        {
            return ((nParent & nChild) == nChild);
        }
        public static E_TRADE_OP get_opposite_cmd(E_TRADE_OP nOp)
        {

            switch (nOp)
            {
                case E_TRADE_OP.BUY:
                    return E_TRADE_OP.SELL;
                case E_TRADE_OP.SELL:
                    return E_TRADE_OP.BUY;
                case E_TRADE_OP.BUY_CLOSE:
                    return E_TRADE_OP.SELL_CLOSE;
                case E_TRADE_OP.SELL_CLOSE:
                    return E_TRADE_OP.BUY_CLOSE;
                default:
                    return E_TRADE_OP.NONE;
            }
        }
    }

    [Serializable]
    public class C_PRICE_TICK
    {
        public C_PRICE_TICK() { }
        public DateTime time { get; set; }
        public double bid { get; set; }
        public double ask { get; set; }

        public double get_mid()
        {
            return (ask + bid) / 2;
        }
    }

    [Serializable]
    public class C_PRICE_MIN
    {
        public C_PRICE_MIN() { }

        public DateTime m_dtTime { get; set; }

        public double bid_open { get; set; }
        public double bid_high { get; set; }
        public double bid_low { get; set; }
        public double bid_close { get; set; }

        public double ask_open { get; set; }
        public double ask_high { get; set; }
        public double ask_low { get; set; }
        public double ask_close { get; set; }

        public void set_val_min(double dAskopen, double dAskhigh, double dAsklow, double dAskclose,
                    double dBidopen, double dBidhigh, double dBidlow, double dBidclose)
        {
            ask_open = dAskopen;
            ask_high = dAskhigh;
            ask_low = dAsklow;
            ask_close = dAskclose;

            bid_open = dBidopen;
            bid_high = dBidhigh;
            bid_low = dBidlow;
            bid_close = dBidclose;
        }
        public void set_val_tick(double dAsk, double dBid)
        {
            ask_close = dAsk;
            bid_close = dBid;

            if (ask_high < dAsk) ask_high = dAsk;
            if (ask_low > dAsk) ask_low = dAsk;

            if (bid_low > dBid) bid_low = dBid;
        }
    }

    public class C_ORDER_ITEM
    {
        public DateTime open_time;
        public string product_name;
        public E_TRADE_OP op;
        public double lots;
        public double open_price;
        public string bot_id;
        public string comment = "";
        public string order_id;
        public string get_string()
        {
            string sRet = "";

            sRet = string.Format("{0},{1},{2},{3},{4},{5:F3},{6:F3},{7},{8:F5},{9:F5},{10:F5},{11:F5},{12:F4},{13},{14},{15},{16}",
                open_time.ToString("yyyy-MM-dd HH:mm:ss.fff"), open_time.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                open_time.ToString("yyyy-MM-dd HH:mm:ss.fff"), open_time.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                product_name, lots , lots, op.ToString(),
                open_price, open_price, open_price, open_price,
                0, bot_id, comment, 0, 0);
            return sRet;
        }

    }

    public class C_POS_ITEM
    {
        public DateTime open_time_req;
        public DateTime open_time_exc;
        public DateTime close_time_req;
        public DateTime close_time_exc;

        public string order_id = "";
        public string product_name;
        public E_TRADE_OP op;
        public double open_price_req;
        public double open_price_exc;
        public double lots_req;
        public double lots_exc;
        public double close_price_req;
        public double close_price_exc;
        public double profit_vt;
        public double profit_real;
        public double commission;
        public string bot_id;
        public string comment = "";
        public double tp = 0.0;
        public double sl = 0.0;
        public double config_commission;
        public double config_contract_size;

        public C_POS_ITEM() { }
        public C_POS_ITEM(C_POS_ITEM c_POS_ITEM = null)
        {
            if (c_POS_ITEM == null)
                return;
            open_time_req = c_POS_ITEM.open_time_req;
            open_time_exc = c_POS_ITEM.open_time_exc;
            close_time_req = c_POS_ITEM.close_time_req;
            close_time_exc = c_POS_ITEM.close_time_exc;

            order_id = c_POS_ITEM.order_id;
            product_name = c_POS_ITEM.product_name;
            op = c_POS_ITEM.op;
            open_price_req = c_POS_ITEM.open_price_req;
            open_price_exc = c_POS_ITEM.open_price_exc;
            lots_req = c_POS_ITEM.lots_req;
            lots_exc = c_POS_ITEM.lots_exc;
            close_price_req = c_POS_ITEM.close_price_req;
            close_price_exc = c_POS_ITEM.close_price_exc;
            profit_vt = c_POS_ITEM.profit_vt;
            profit_real = c_POS_ITEM.profit_real;
            commission = c_POS_ITEM.commission;
            bot_id = c_POS_ITEM.bot_id;
            comment = c_POS_ITEM.comment;
            config_commission = c_POS_ITEM.config_commission;
            config_contract_size = c_POS_ITEM.config_contract_size;
            tp = c_POS_ITEM.tp;
            sl = c_POS_ITEM.sl;
        }
        public void settle_profit_vt()
        {
            double dCommission = 0;
            
            dCommission = open_price_exc * lots_exc * config_contract_size * config_commission * 2;

            if (close_price_req < CONST.ESP)
            {
                profit_vt = 0;
                return;
            }
            if (op == E_TRADE_OP.BUY)
                profit_vt = (close_price_req - open_price_exc) * lots_exc * config_contract_size - dCommission;

            if (op == E_TRADE_OP.SELL)
                profit_vt = (open_price_exc - close_price_req) * lots_exc * config_contract_size - dCommission;

        }

        public string get_string()
        {
            string sRet = "";

            sRet = string.Format("{0},{1},{2},{3},{4},{5:F3},{6:F3},{7},{8:F5},{9:F5},{10:F5},{11:F5},{12:F4},{13},{14},{15},{16}", 
                open_time_req.ToString("yyyy-MM-dd HH:mm:ss.fff"), open_time_exc.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                close_time_req.ToString("yyyy-MM-dd HH:mm:ss.fff"), close_time_exc.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                product_name, lots_req, lots_exc, op.ToString(),
                open_price_req, open_price_exc, close_price_req, close_price_exc,
                profit_vt, bot_id, comment, tp, sl);
            return sRet;
        }


        public void set_val(string sData)
        {
            string[] sVals = sData.Split(',');

            open_time_req = Convert.ToDateTime(sVals[0]);
            open_time_exc = Convert.ToDateTime(sVals[1]);
            close_time_req = Convert.ToDateTime(sVals[2]);
            close_time_exc = Convert.ToDateTime(sVals[3]);

            product_name = sVals[4];
            lots_req = Convert.ToDouble(sVals[5]);
            lots_exc = Convert.ToDouble(sVals[6]);

            op = TRADE.str_to_op(sVals[7]);

            open_price_req = Convert.ToDouble(sVals[8]);
            open_price_exc = Convert.ToDouble(sVals[9]);

            close_price_req = Convert.ToDouble(sVals[10]);
            close_price_exc = Convert.ToDouble(sVals[11]);

            profit_real = Convert.ToDouble(sVals[12]);
            bot_id = sVals[13];
            comment = sVals[14];
            tp = Convert.ToDouble(sVals[15]);
            sl = Convert.ToDouble(sVals[16]);
        }
    }

    public class C_BOT_PARAM_ITEM
    {
        public string val;
        public string start;
        public string step;
        public string end;
        public bool is_optimize;
        public int cur_pos;

        public void init()
        {
            cur_pos = 0;
        }

        public string get_opt_val(int nID)
        {
            if (!is_optimize)
                return val;

            double dStart = Convert.ToDouble(start);
            double dStep = Convert.ToDouble(step);
            double dEnd = Convert.ToDouble(end);

            double dRet = dStart + dStep * nID;

            return string.Format("{0:F5}", dRet);
        }

        public int get_opt_count()
        {
            if (!is_optimize)
                return 0;

            double dStart = Convert.ToDouble(start);
            double dStep = Convert.ToDouble(step);
            double dEnd = Convert.ToDouble(end);
            int nCount = (int)((dEnd - dStart) / dStep) + 1;
            return nCount;
        }
    }

    public class C_PRICE_RANE
    {
        public double max = 0;
        public double min = 0;

        public void set_range(double dMin = 0, double dMax = 0)
        {
            min = dMin;
            max = dMax;
        }

        public bool is_valid_price(double dValue)
        {
            if (dValue < CONST.ESP) return false;

            if (dValue < min || (dValue > max && max > 0)) return false;

            return true;
        }

        public bool is_valid_price(double dBid, double dAsk)
        {
            if (is_valid_price(dBid) && is_valid_price(dAsk))
                return true;

            return false;
        }
    }


}
