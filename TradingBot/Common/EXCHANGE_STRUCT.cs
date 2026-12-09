using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingBot.Common
{
    public struct T_WORKTIME_ITEM
    {
        public int start_mins;
        public int end_mins;
    }

    public class C_ACCOUNT_INFO
    {
        public string s_name;
        public double d_balance;
        public double d_equity;
        public double d_margin;
        public double d_free_margin;
        public double d_profit;
        public string s_currency;
        public void init()
        {
            s_name = "";
            d_balance = 0;
            d_equity = 0;
            d_margin = 0;
            d_free_margin = 0;
            d_profit = 0;
            s_currency = "";
        }
    }

    public class C_TRADE_REPORT
    {
        public double profit;
        public int trade_count;
        public void init()
        {
            profit = 0;
            trade_count = 0;
        }
    }
}
