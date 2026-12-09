using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingBot.Common;
using Newtonsoft.Json.Linq;

namespace TradingBot.Bot
{
    public class C_PARAM
    {
        private Dictionary<string, C_BOT_PARAM_ITEM> m_params = new Dictionary<string, C_BOT_PARAM_ITEM>();
        
        public void set_val_json(JToken jParams)
        {
            Dictionary<string, string > dic_params = jParams.ToObject<Dictionary<string, string>>();
            foreach (KeyValuePair<string, string> kvp in dic_params)
            {
                if ( m_params.ContainsKey(kvp.Key))
                    m_params[kvp.Key].val = kvp.Value;
            }
        }

        public bool get_val_str(string sName, ref string sVal)
        {
            if (!m_params.ContainsKey(sName))
                return false;
            sVal = m_params[sName].val;
            return true;
        }
        
        public bool get_val_double(string sName, ref double dVal)
        {
            if (!m_params.ContainsKey(sName))
                return false;
            dVal = Convert.ToDouble(m_params[sName].val);
            return true;
        }

        public bool get_val_int(string sName, ref int nVal)
        {
            if (!m_params.ContainsKey(sName))
                return false;
            nVal = (int)(Convert.ToDouble(m_params[sName].val));
            return true;
        }

        public bool get_val_bool(string sName, ref bool bVal)
        {
            if (!m_params.ContainsKey(sName))
                return false;
            bVal = Convert.ToBoolean(m_params[sName].val);
            return true;
        }

        public void add_param(string sKey, string sVal, string sStart, string sStep, string sEnd, string sOptimize)
        {
            C_BOT_PARAM_ITEM param = new C_BOT_PARAM_ITEM();
            param.val = sVal;
            param.start = sStart;
            param.step = sStep;
            param.end = sEnd;
            param.is_optimize = Convert.ToBoolean( sOptimize);
            m_params.Add(sKey, param);
        }

        public int get_count()
        {
            return m_params.Count();
        }

        public C_BOT_PARAM_ITEM get_param_item(int nID)
        {
            return m_params.ElementAt(nID).Value;
        }
        
        public string get_name(int nID)
        {
            return m_params.ElementAt(nID).Key;
        }

        public void set_val(string sName, string sVal)
        {
            if (m_params.ContainsKey(sName))
                m_params[sName].val = sVal;
        }

        public string get_string()
        {
            string sRet = "";
            for (int i = 0; i < m_params.Count; i++)
                sRet += string.Format("{0}={1},", m_params.ElementAt(i).Key, m_params.ElementAt(i).Value.val);
            return sRet;
        }
    }
}
