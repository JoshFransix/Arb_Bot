using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using TradingBot.Bot;
using TradingBot.Common;
using TradingBot.Exchange;
using TradingBot.Exchange.BTC;


namespace TradingBot
{
    public class CTradingCore
    {
        private const int TICKS_WAIT = 300;

        public static E_WORK_MODE m_eWork_mode = E_WORK_MODE.NONE;
        public static DateTime time_cur;
        public static bool is_simulate = false;

        public E_WORK_STATE m_eWork_state = E_WORK_STATE.STOP;
        private List<C_BOT_BASE> m_lst_bots = new List<C_BOT_BASE>();
        private List<C_EX_BASE> m_lst_exchanges = new List<C_EX_BASE>();

        public Action<int, string> m_action_status = null;

        private int m_nTicks_wait = 0;
        private double m_dBench_rate = 0;

        private DateTime m_dtLast_bench_check;

        public E_ERROR init_core()
        {
            C_LOGER.init_thread();

            E_ERROR eRet = E_ERROR.NONE;
            C_LOGER.output_proc("PAPER TRADING MODE : live prices, simulated orders. Live order placement is not included in this build.");
            C_LOGER.output_proc("Init exchanges...");
            eRet = init_exchanges();
            if (eRet != E_ERROR.NONE)
                return eRet;
            C_LOGER.output_proc("Init bots...");
            eRet = init_bots();

            return eRet;
        }

        //private void received_param(string sMsg)
        //{
        //    JObject jData = JObject.Parse(sMsg);
        //    string s_bot_name_id = jData.SelectToken("bot_id").ToString();
        //    foreach (C_BOT_BASE c_BOT_ITEM in m_lst_bots)
        //    {
        //        if (($"{c_BOT_ITEM.s_bot_name}:{c_BOT_ITEM.s_bot_id}").ToLower() == s_bot_name_id.ToLower())
        //        {
        //            c_BOT_ITEM.m_params.set_val_json(jData.SelectToken("params"));
        //            c_BOT_ITEM.load_params();
        //            c_BOT_ITEM.publish_params();
        //            break;
        //        }
        //    }
        //}
        //private void received_cmd(string sMsg)
        //{
        //    foreach (C_BOT_BASE c_BOT_ITEM in m_lst_bots)
        //        c_BOT_ITEM.recv_cmd(sMsg);
        //}

        private C_PRODUCT get_product(string s_product_name, string s_exchange_name)
        {
            foreach (C_EX_BASE c_EX_BASE in m_lst_exchanges)
            {
                if (c_EX_BASE.s_name == s_exchange_name)
                    return c_EX_BASE.get_product(s_product_name);
            }
            return null;
        }

        private C_BOT_BASE create_bot(JToken jBot)
        {
            C_BOT_BASE c_BOT_ITEM = null;
            string s_bot_name = jBot["name"].ToString();
            switch (s_bot_name)
            {
             
                case "hg_v2":
                    c_BOT_ITEM = new C_BOT_HG_V2(s_bot_name);
                    break;
                case "record_price":
                    c_BOT_ITEM = new C_BOT_PRICE_REC(s_bot_name);
                    break;
                default:
                    break;
            }
            if (c_BOT_ITEM == null)
                return null;
            c_BOT_ITEM.s_bot_id = jBot["id"].ToString();
            c_BOT_ITEM.parse_params(jBot["params"]);
            string sRet = c_BOT_ITEM.load_params();
            if (sRet != "OK")
            {
                C_LOGER.output_proc(sRet);
                return null;
            }

            JToken[] array_products = jBot.SelectToken("products").ToArray();
            string s_product_name = "";
            string s_exchange_name = "";
            C_PRODUCT c_PRODUCT = null;

            foreach (JToken jProduct in array_products)
            {
                s_product_name = jProduct["product"].ToString();
                s_exchange_name = jProduct["exchange"].ToString();
                c_PRODUCT = get_product(s_product_name, s_exchange_name);
                if (c_PRODUCT == null)
                {
                    C_LOGER.output_proc(string.Format("There is no product. exchange = {0}, product = {1}",
                        s_exchange_name, s_product_name));
                    return null;
                }
                c_BOT_ITEM.reg_product(c_PRODUCT);
            }
            return c_BOT_ITEM;
        }

        private E_ERROR init_bots()
        {
            if (m_lst_bots.Count > 0)
            {
                foreach (C_BOT_BASE c_BOT_ITEM in m_lst_bots)
                    c_BOT_ITEM.onInit();
                return E_ERROR.NONE;
            }
            C_LOGER.output_proc("load config file : bots.json...");
            string sFile = Path.Combine(Application.StartupPath, "Config", "bots.json");
            if (!File.Exists(sFile))
            {
                C_LOGER.output_proc("bots.json file don't exist.");
                return E_ERROR.FILE_NOT_EXIST;
            }

            try
            {
                JObject jConfig = JObject.Parse(File.ReadAllText(sFile));
                JToken[] array_bots = jConfig.SelectToken("bots").ToArray();
                C_BOT_BASE c_BOT_BASE = null;
                foreach (JToken jBot in array_bots)
                {
                    C_LOGER.output_proc($"create bots... {jBot["name"].ToString()}");
                    c_BOT_BASE = create_bot(jBot);
                    if (c_BOT_BASE == null)
                    {
                        C_LOGER.output_proc("Error : bot not exist.");
                        return E_ERROR.BOT_NOT_EXIST;
                    }
                    m_lst_bots.Add(c_BOT_BASE);
                }
            }
            catch
            {
                C_LOGER.output_proc("Error : init_bots.");
                return E_ERROR.JSON_PARSE;
            }
            foreach (C_BOT_BASE c_BOT_ITEM in m_lst_bots)
                c_BOT_ITEM.onInit();
            return E_ERROR.NONE;
        }
        private void deinit_bots()
        {
            foreach (C_BOT_BASE c_BOT_ITEM in m_lst_bots)
                c_BOT_ITEM.onDeinit();
            if ( m_eWork_mode != E_WORK_MODE.OPTIMIZE)
                m_lst_bots.Clear();
        }
        private C_EX_BASE create_exchange(JToken jExchange)
        {
            C_EX_BASE c_EXCHANGE_ITEM = null;
            string s_exchange_name = jExchange["name"].ToString();

                switch (s_exchange_name)
                {
                    case "HYPER":
                        c_EXCHANGE_ITEM = new C_EX_Hyperliquid();
                        break;
                    case "LIGHTER":
                        c_EXCHANGE_ITEM = new C_EX_Lighter();
                        break;
                    case "ASTER":
                        c_EXCHANGE_ITEM = new C_EX_Asterdex();
                        break;
                    default:
                        break;
                }

            if (c_EXCHANGE_ITEM == null)
                return null;

            try
            {
                C_LOGER.output_proc($"Exchange {s_exchange_name}  : read config..");

                // Paper mode needs no credentials. Keys must never be stored in exchanges.json.
                c_EXCHANGE_ITEM.s_name = s_exchange_name;
                c_EXCHANGE_ITEM.s_user_id = jExchange["id"]?.ToString() ?? "";
                c_EXCHANGE_ITEM.s_password = "";
                c_EXCHANGE_ITEM.s_auth = "";
                c_EXCHANGE_ITEM.s_params = jExchange["params"]?.ToString();

                C_LOGER.output_proc($"Exchange {s_exchange_name}  : reg products");

                JToken[] array_products = jExchange.SelectToken("products").ToArray();

                string s_product_name = "";
                double d_contract_size = 0;
                double d_commission = 0;
                int n_digits = 0;
                double d_price_max = 0;
                double d_price_min = 0;

                foreach (JToken jProduct in array_products)
                {
                    s_product_name = jProduct["name"].ToString();
                    d_contract_size = Convert.ToDouble(jProduct["contract_size"].ToString());
                    d_commission = Convert.ToDouble(jProduct["commission"].ToString());
                    n_digits = Convert.ToInt32(jProduct["digits"].ToString());
                    d_price_max = Convert.ToDouble(jProduct["max"].ToString());
                    d_price_min = Convert.ToDouble(jProduct["min"].ToString());
                    c_EXCHANGE_ITEM.reg_product(s_product_name, d_contract_size, d_commission, n_digits, d_price_min, d_price_max);
                }
                C_LOGER.output_proc($"Exchange {s_exchange_name}  init...");
                c_EXCHANGE_ITEM.init();
                C_LOGER.output_proc($"Exchange {s_exchange_name}  init done!");
            }
            catch
            {
                C_LOGER.output_proc("Exchange json parse error. name = " + s_exchange_name);
                return null;
            }
            return c_EXCHANGE_ITEM;
        }

        private void deinit_exchanges()
        {
            foreach (C_EX_BASE c_EX_ITEM in m_lst_exchanges)
                c_EX_ITEM.deinit();
        }

        private E_ERROR init_exchanges()
        {
            if (m_lst_exchanges.Count > 0)
            {
                foreach (C_EX_BASE c_EX_ITEM in m_lst_exchanges)
                {
                    C_LOGER.output_proc($"{c_EX_ITEM.s_name} : init...");
                    c_EX_ITEM.init();
                }
                return E_ERROR.NONE;
            }
            string sFile = Path.Combine(Application.StartupPath, "Config", "exchanges.json");
            if (!File.Exists(sFile))
            {
                C_LOGER.output_proc("exchanges.json file don't exist.");
                return E_ERROR.FILE_NOT_EXIST;
            }

            try
            {
                JObject jConfig = JObject.Parse(File.ReadAllText(sFile));
                JToken[] array_exchanges = jConfig.SelectToken("exchanges").ToArray();
                C_EX_BASE c_EXCHAGE_ITEM = null;
                foreach (JToken jExchange in array_exchanges)
                {
                    c_EXCHAGE_ITEM = create_exchange(jExchange);
                    if (c_EXCHAGE_ITEM == null)
                    {
                        C_LOGER.output_proc("Error : exchange not exist.");
                        return E_ERROR.BOT_NOT_EXIST;
                    }
                    m_lst_exchanges.Add(c_EXCHAGE_ITEM);
                }
            }
            catch
            {
                C_LOGER.output_proc("Error : init_exchanges.");
                return E_ERROR.JSON_PARSE;
            }
            return E_ERROR.NONE;
        }

        private void wait_for_performance()
        {
            if ( m_eWork_mode == E_WORK_MODE.BACKTEST || m_eWork_mode == E_WORK_MODE.OPTIMIZE )
                return;

            if (TICKS_WAIT == 0)
                return;

            m_nTicks_wait++;
            if ( m_nTicks_wait > TICKS_WAIT )
            {
                m_nTicks_wait = 0;
                Thread.Sleep(1);
            }

        }

        public void check_benchmark()
        {
            while (m_eWork_state != E_WORK_STATE.STOP)
            {
                Thread.Sleep(1000);
                C_LOGER.set_bot_benchmark(m_dBench_rate.ToString());                
            }
        }

        public void run()
        {
            int nBench_cnt = 0;
            m_dtLast_bench_check = DateTime.Now;

            E_ERROR eRet = E_ERROR.NONE;
            m_eWork_state = E_WORK_STATE.RUN;
            //System.Diagnostics.Debug.WriteLine("start : " + DateTime.Now.Ticks.ToString());
            DateTime dt_start = DateTime.Now;
            while ( m_eWork_state != E_WORK_STATE.STOP )
            {

                eRet = update_exchange_price();

                if (CTradingCore.is_simulate)
                    Thread.Sleep(100);

                if (eRet == E_ERROR.PRICE_END)
                    break;
                if ( eRet == E_ERROR.NONE)
                    eRet = process_bot_items();
                wait_for_performance();

                nBench_cnt++;

                if(nBench_cnt == 1000)
                {
                    m_dBench_rate = (DateTime.Now - m_dtLast_bench_check).TotalMilliseconds / 1000.0;
                    m_dtLast_bench_check = DateTime.Now;
                    nBench_cnt = 0;
                }
            }
            System.Diagnostics.Debug.WriteLine("cal time: " + (DateTime.Now - dt_start).TotalMilliseconds.ToString());

            deinit_core();
        }

        private E_ERROR update_exchange_price()
        {
            if ( m_eWork_mode == E_WORK_MODE.REALTIME)
                time_cur = DateTime.Now;

            // Keep the first error: a missing price on any exchange must stop this tick.
            E_ERROR eRet = E_ERROR.NONE;
            foreach(C_EX_BASE c_EX_ITEM in m_lst_exchanges)
            {
                E_ERROR eEx = c_EX_ITEM.update_tick();
                if (eRet == E_ERROR.NONE)
                    eRet = eEx;
            }
            return eRet;
        }

        //private E_ERROR excute_exchange_orders()
        //{
        //    return E_ERROR.NONE;
        //}

        private E_ERROR process_bot_items()
        {
            foreach (C_BOT_BASE cBotItem in m_lst_bots)
            {
                cBotItem.onTick();
            }

            //Stopwatch sw = Stopwatch.StartNew();

            //sw.Stop();

            //// 4. Extract microsecond or nanosecond measurements
            //double microseconds = (double)sw.ElapsedTicks / TimeSpan.TicksPerMillisecond * 1000;
            //double nanoseconds = ((double)sw.ElapsedTicks / Stopwatch.Frequency) * 1_000_000_000;

            //Console.WriteLine($"Execution Time: {microseconds:F2} μs (microseconds)");
            //Console.WriteLine($"Execution Time: {nanoseconds:F0} ns (nanoseconds)");

            return E_ERROR.NONE;
        }

        private void deinit_core()
        {
            deinit_exchanges();
            //if (CTradingCore.m_eWork_mode == E_WORK_MODE.OPTIMIZE)
            //{
            //    C_LOGER.output_opt(m_lst_bots[0].get_opt_param_str());
            //    C_LOGER.output_opt("\r\n");
            //}
            deinit_bots();
            C_LOGER.deinit_thread();
        }
    }
}
