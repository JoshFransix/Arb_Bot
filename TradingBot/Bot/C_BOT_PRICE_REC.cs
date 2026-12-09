using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingBot.Common;
using TradingBot.Exchange;
using Newtonsoft.Json.Linq;

namespace TradingBot.Bot
{
    public class C_BOT_PRICE_REC : C_BOT_BASE
    {
        private string ex_s_log_folder = "default";

        Dictionary<string, string> m_dicPrevVal = new Dictionary<string, string>();
        private DateTime _last_publish_vars = DateTime.Now;

        public C_BOT_PRICE_REC(string s_name)
        {
            s_bot_name = s_name;
        }

        public override string load_params()
        {
            if (!m_params.get_val_str("s_log_folder", ref ex_s_log_folder))
                return "Error : s_log_folder";
            return base.load_params();
        }
        public override void onInit()
        {
            C_LOGER.output_proc("Price_record init :");
            load_params();

            base.onInit();
        }

        public override void onDeinit()
        {
            C_LOGER.record_price_done();
            base.onDeinit();
        }
        public override void onTick()
        {

            if (CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME || CTradingCore.is_simulate)
                publish_vars();

            string sCurTime = CTradingCore.time_cur.ToString("yyyy/MM/dd HH:mm:ss.fff");

            string sVal = "";
            string sKeyName = "";
            if (m_dicPrevVal.Count == 0)
            {
                foreach (C_PRODUCT product in m_lst_product)
                {
                    sKeyName = product.get_exchange_name() + "^" + product.s_name;
                    m_dicPrevVal.Add(sKeyName, "");
                }
            }

            foreach (C_PRODUCT product in m_lst_product)
            {
                double dAsk = product.get_ask();
                double dBid = product.get_bid();

                if (dAsk < CONST.ESP || dBid < CONST.ESP) continue;

                sKeyName = product.get_exchange_name() + "^" + product.s_name;

                sVal = string.Format("{0},{1}", dBid, dAsk);

                if (m_dicPrevVal[sKeyName] != sVal)
                {
                    C_LOGER.record_price(ex_s_log_folder, sCurTime + "," + sVal, sKeyName);
                    m_dicPrevVal[sKeyName] = sVal;
                }
            }

            base.onTick();
        }


        private void publish_vars()
        {
            if (!(CTradingCore.m_eWork_mode == E_WORK_MODE.REALTIME || CTradingCore.is_simulate))
                return;

            if ((DateTime.Now - _last_publish_vars).TotalMilliseconds < 3000)
                return;

            _last_publish_vars = DateTime.Now;


            JObject jData = new JObject();
            jData.Add("bot_id", $"{s_bot_name}:{s_bot_id}");

            JObject jVars = new JObject();

            jVars.Add("update time", CTradingCore.time_cur.ToString("yyyy/MM/dd HH:mm:ss.fff"));

            jData.Add("vars", jVars);
        }
    }
}
