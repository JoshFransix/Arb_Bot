using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TradingBot.Common;
using TradingBot.Exchange;


namespace TradingBot.Bot
{
    public enum E_SWAP_STATE
    {
        NONE = 0,
        REQ_WITHDRAW = 1,
        REQ_SWAP_01 = 2,
        REQ_SWAP_02 = 3,
        REQ_DEPOSIT = 4,
        ERROR = 5
    }


    public class C_BOT_BASE
    {
        public double ex_d_lots;
        public int ex_n_allow_orders_cnt;
        public bool ex_b_allow_new_session;

        public const int _FIRST = 0;
        public const int _SECOND = 1;
        public const int _THIRD = 2;

        public string s_bot_name = "";
        public string s_bot_id = "";
        public C_PARAM m_params;
        public List<C_PRODUCT> m_lst_product = new List<C_PRODUCT>();

        public List<Dictionary<string, string>> m_lst_optimize_params = new List<Dictionary<string, string>>();
        private int m_n_optimize_id;

        public bool m_b_is_tick_updated = true;
        private string m_s_exchange_err = "";

        public virtual void onInit()
        {

        }

        public void save_params()
        {
            string configPath = Path.Combine(Application.StartupPath, "Config", "bots.json");

            if (!File.Exists(configPath))
                return;

            // Load and parse JSON
            var jConfig = JObject.Parse(File.ReadAllText(configPath));
            var bots = jConfig["bots"] as JArray;

            if (bots == null)
                return;

            foreach (var bot in bots)
            {
                if (bot["name"]?.ToString() != s_bot_name || bot["id"]?.ToString() != s_bot_id)
                    continue;

                var jParams = bot["params"] as JObject;
                if (jParams == null)
                    continue;

                int paramCount = m_params.get_count();
                for (int i = 0; i < paramCount; i++)
                {
                    string paramName = m_params.get_name(i);
                    if (paramName == "n_allow_orders_cnt")
                        continue;

                    var paramItem = m_params.get_param_item(i);
                    if (jParams[paramName] != null)
                        jParams[paramName]["val"] = paramItem.val;
                }
            }

            // Write updated JSON back to file
            File.WriteAllText(configPath, jConfig.ToString());
        }

        //public void publish_params()
        //{
        //    JObject jBot = new JObject();
        //    jBot.Add("bot_id", $"{s_bot_name}:{s_bot_id}");

        //    JArray jArray = new JArray();
        //    JObject jParam;

        //    int nCnt = m_params.get_count();
        //    C_BOT_PARAM_ITEM c_BOT_PARAM_ITEM;
        //    for (int i = 0; i < nCnt; i++)
        //    {
        //        c_BOT_PARAM_ITEM = m_params.get_param_item(i);
        //        jParam = new JObject();
        //        jParam.Add(m_params.get_name(i), c_BOT_PARAM_ITEM.val);
        //        jArray.Add(jParam);
        //    }
        //    jBot.Add("params", jArray);

        //}

        public string get_bot_params()
        {
            string sRet = "";

            int nCnt = m_params.get_count();
            C_BOT_PARAM_ITEM c_BOT_PARAM_ITEM;

            for (int i = 0; i < nCnt; i++)
            {
                c_BOT_PARAM_ITEM = m_params.get_param_item(i);
                sRet += string.Format("{0}={1}\r\n", m_params.get_name(i), c_BOT_PARAM_ITEM.val);
            }

            return sRet;
        }

        public void parse_params(JToken jParams)
        {
            m_params = new C_PARAM();
            Dictionary<string, JObject> dic_params = jParams.ToObject<Dictionary< string, JObject>>();

            foreach(KeyValuePair<string, JObject > kvp in dic_params)
            {
                m_params.add_param(kvp.Key, kvp.Value["val"].ToString(), 
                    kvp.Value["start"].ToString(), kvp.Value["step"].ToString(), 
                    kvp.Value["end"].ToString(), kvp.Value["optimize"].ToString());
            }
        }

        public void reg_product(C_PRODUCT c_PRODUCT)
        {
            m_lst_product.Add(c_PRODUCT);
        }

        public virtual string load_params()
        {
            if (!m_params.get_val_double("d_lots", ref ex_d_lots))
                return "Error : d_lots";
            if (!m_params.get_val_int("n_allow_orders_cnt", ref ex_n_allow_orders_cnt))
                return "Error : n_allow_orders_cnt";
            if (!m_params.get_val_bool("b_allow_new_session", ref ex_b_allow_new_session))
                return "Error : b_allow_new_session";
            return "OK";
        }

        private bool is_tick_updated()
        {
            if (m_lst_product.Count != 2)
                return true;

            DateTime dtLastTime_first = m_lst_product[_FIRST].get_tick_price(0).time;
            DateTime dtLastTime_second = m_lst_product[_SECOND].get_tick_price(0).time;

            DateTime dtTimeShift_first = m_lst_product[_FIRST].get_tick_price(100).time;
            DateTime dtTimeShift_second = m_lst_product[_SECOND].get_tick_price(100).time;

            // is second product update  ?
            if (dtTimeShift_first > dtLastTime_second)
            {
                m_s_exchange_err = m_lst_product[_SECOND].get_exchange_name() + "/" + m_lst_product[_SECOND].s_name;
                return false;
            }

            // is first product update  ?
            if (dtTimeShift_second > dtLastTime_first)
            {
                m_s_exchange_err = m_lst_product[_FIRST].get_exchange_name() + "/" + m_lst_product[_FIRST].s_name;
                return false;
            }

            return true;
        }

        public void check_update_tick()
        {
            if (CTradingCore.m_eWork_mode != E_WORK_MODE.REALTIME)
                return;

            bool b_is_tick_updated = is_tick_updated();

            if (m_b_is_tick_updated != b_is_tick_updated)
            {
                if (!b_is_tick_updated)
                    C_LOGER.output_proc($"DO NOT TICK_UPDATE    {m_s_exchange_err}");
                else
                    C_LOGER.output_proc($"TICK UPDATE    {m_s_exchange_err}");
            }
            m_b_is_tick_updated = b_is_tick_updated;
        }
        public virtual void onTick()
        {

        }

        public virtual void onDeinit()
        {

        }
        //public virtual void recv_cmd(string s_msg) // Json format
        //{
        //    JObject jData = JObject.Parse(s_msg);

        //    string s_cmd = jData.SelectToken("cmd").ToString();

        //    if (s_cmd == "update_param")
        //    {
        //        publish_params();
        //        return;
        //    }

        //    if ( s_cmd == "save_param" )
        //    {
        //        save_params();
        //        return;
        //    }

        //}
        public string get_opt_param_str()
        {
            string sRet = "";
            int nCnt = m_params.get_count();
            C_BOT_PARAM_ITEM c_BOT_PARAM_ITEM;
            for ( int i = 0; i < nCnt; i ++ )
            {
                c_BOT_PARAM_ITEM = m_params.get_param_item(i);
                //if (!c_BOT_PARAM_ITEM.is_optimize)
                //    continue;
                sRet += m_params.get_name(i); 
                sRet += ",";
                sRet += c_BOT_PARAM_ITEM.val;
                sRet += ",";
            }
            return sRet;
        }

        public int make_opt_available_params()
        {
            m_lst_optimize_params.Clear();
            m_n_optimize_id = 0;
            List<int> lst_sub_indexs = new List<int>();
            make_opt_param(lst_sub_indexs);
            return m_lst_optimize_params.Count;
        }

        private void make_opt_add_param(List<int> lst_sub_indexs)
        {
            C_BOT_PARAM_ITEM c_BOT_PARAM_ITEM;
            string sName = "";
            string sVal = "";
            Dictionary<string, string> pair_param = new Dictionary<string, string>();
            for (int i = 0; i < m_params.get_count(); i++)
            {
                sName = m_params.get_name(i);
                c_BOT_PARAM_ITEM = m_params.get_param_item(i);
                sVal = c_BOT_PARAM_ITEM.get_opt_val(lst_sub_indexs[i]);
                pair_param.Add(sName, sVal);
            }

            m_lst_optimize_params.Add(pair_param);
        }

        private void make_opt_param(List<int> lst_sub_indexs)
        {
            if (lst_sub_indexs.Count == m_params.get_count())
            {
                make_opt_add_param(lst_sub_indexs);
                return;
            }

            C_BOT_PARAM_ITEM c_BOT_PARAM_ITEM;
            int n_param_index = lst_sub_indexs.Count;
            c_BOT_PARAM_ITEM = m_params.get_param_item(n_param_index);

            lst_sub_indexs.Add(0);
            int nCnt = c_BOT_PARAM_ITEM.get_opt_count();
            if (nCnt == 0)
            {
                make_opt_param(new List<int>(lst_sub_indexs));
                return;
            }
            for (int i = 0; i < nCnt; i++)
            {
                lst_sub_indexs[n_param_index] = i;
                make_opt_param(new List<int>(lst_sub_indexs));
            }
        }

        public bool next_opt_params()
        {
            if (m_n_optimize_id >= m_lst_optimize_params.Count)
                return false;
            Dictionary<string, string> dicParams = m_lst_optimize_params[m_n_optimize_id];
            for (int i = 0; i < dicParams.Count; i++)
                m_params.set_val(dicParams.ElementAt(i).Key, dicParams.ElementAt(i).Value);

            m_n_optimize_id ++;
            return true;
        }

    }
}
