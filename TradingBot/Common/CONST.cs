using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace TradingBot.Common
{
    public enum E_WORK_MODE
    {
        NONE = 0,
        REALTIME,
        BACKTEST,
        OPTIMIZE,
    }

    public enum E_WORK_STATE
    {
        STOP = 0,
        RUN,
        PAUSE,
    }

    public enum E_ERROR
    {
        NONE = 0,
        UPDATE_PRICE,
        PROCESS_BOT,
        EXCUTE_ORDER,
        PRICE_END,
        INVALID_PRICE,
        FILE_NOT_EXIST,
        JSON_PARSE,
        BOT_NOT_EXIST,
    }

    public enum E_TRADE_OP
    {
        NONE = 0,
        BUY = 0x1,
        SELL = 0x10,
        BUY_CLOSE = 0x100,
        SELL_CLOSE = 0x1000,
    }

    public enum E_ORDER_TYPE
    {
        MARKET = 200,
        PENDING_STOP = 201,
        PENDING_LIMIT = 202
    }

    public enum E_ORDER_RET
    {
        FULL_FILLED = 0,
        FAIL = 1,
        PARTIAL_FILLED = 2
    }

    public class CONST
    {
        public const double ESP = 1e-10;
        public const int CACHE_SIZE = 2000;
        public const string NO_SAVE = "NO_SAVE";

        public const string TOPIC_CMD_BOT = "TOPIC_CMD_BOT";
        public const string TOPIC_PARAM_BOT = "TOPIC_PARAM_BOT";

        public const string TOPIC_PARAM_MON = "TOPIC_PARAM_MON";
        public const string TOPIC_LOG_MON = "TOPIC_LOG_MON";
        public const string TOPIC_VAR_MON = "TOPIC_VAR_MON";

        public const string QUEUE_PARAM = "BOT_QUE_PARAM";
        public const string QUEUE_CMD = "BOT_QUE_CMD";

        public const int RATE_REC_BUF = 100;
    }

    public static class CONFIG
    {
        public static string host = "127.0.0.1";
        public static string user = "";
        public static string password = "";

        public static int rest_from_hour = 0;
        public static int rest_from_min = 0;
        public static int rest_to_hour = 0;
        public static int rest_to_min = 0;

        public static void load_config()
        {
            string sConfig_file = Path.Combine(Application.StartupPath, "Config", "general.json");
            if ( !File.Exists(sConfig_file))
            {
                C_LOGER.output_proc("There is no config file general.json.");
                return;
            }

            try
            {
                JObject jConfig = JObject.Parse(File.ReadAllText(sConfig_file));
                host = jConfig.SelectToken("mq_host").ToString();
                user = jConfig.SelectToken("mq_user").ToString();
                password = jConfig.SelectToken("mq_password").ToString();

                rest_from_hour = Convert.ToInt32( jConfig.SelectToken("rest_from_hour").ToString());
                rest_from_min = Convert.ToInt32(jConfig.SelectToken("rest_from_min").ToString());
                rest_to_hour = Convert.ToInt32(jConfig.SelectToken("rest_to_hour").ToString());
                rest_to_min = Convert.ToInt32(jConfig.SelectToken("rest_to_min").ToString());
            }
            catch
            {
                C_LOGER.output_proc("Incorrect format config file general.json");
            }
        }

        public static bool is_rest_time()
        {
            if (CTradingCore.m_eWork_mode != E_WORK_MODE.REALTIME)
                return false;

            DateTime dt_time_cur = DateTime.Now;
            int cur_mins = dt_time_cur.Hour * 60 + dt_time_cur.Minute;
            int rest_start_mins = rest_from_hour * 60 + rest_from_min;
            int rest_end_mins = rest_to_hour * 60 + rest_to_min;

            if (rest_start_mins == rest_end_mins)
                return false;

            if (cur_mins >= rest_start_mins && cur_mins <= rest_end_mins)
                return true;

            return false;
        }
    }

    
}
