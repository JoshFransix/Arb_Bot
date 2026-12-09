using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
namespace TradingBot.Common
{
    public static class C_LOGER
    {
        public static string PATH_PROC = "_log\\log_proc";
        public static string PATH_OPTIMIZE = "_log\\log_optimize";

        public static string PATH_REC_PRICE = "_log\\price_records";
        public static string PATH_VIRTUAL_POSITION = "_log\\virtual_position\\";
        public static string PATH_VIRTUAL_ORDER = "_log\\virtual_order\\";
        public static string PATH_CACHE = "_log\\cache_vars\\";

        public static Action<string> add_log_ui = null;
        public static Action<string> set_bot_vars = null;
        public static Action<string> set_bot_params = null;
        public static Action<string> set_bot_benchmark = null;
        public static Action<string> update_status = null;

        private static string m_s_log_file_proc = "";
        private static string m_s_log_file_opt = "";

        private static StreamWriter m_fileLog_proc = null;
        private static Dictionary<string, string> m_dic_rec_price_file = new Dictionary<string, string>();
        private static Dictionary<string, List<string>> m_dic_price_lst = new Dictionary<string, List<string>>();

        private static Thread thread_log_proc = null;
        public static ConcurrentQueue<string> m_lst_logs = new ConcurrentQueue<string>();

        private static void init()
        {
            m_s_log_file_proc = Path.Combine(Application.StartupPath, PATH_PROC, DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss_fff") + ".log");
            string sFolder = Path.Combine(Application.StartupPath, PATH_PROC);
            if (!Directory.Exists(sFolder))
                Directory.CreateDirectory(sFolder);
            m_fileLog_proc = new StreamWriter(m_s_log_file_proc, true);
            m_fileLog_proc.AutoFlush = true;

            m_s_log_file_opt = Path.Combine(Application.StartupPath, PATH_OPTIMIZE, DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss_fff") + ".csv");
            sFolder = Path.Combine(Application.StartupPath, PATH_OPTIMIZE);
            if (!Directory.Exists(sFolder))
                Directory.CreateDirectory(sFolder);

            sFolder = Path.Combine(Application.StartupPath, PATH_VIRTUAL_POSITION);
            if (!Directory.Exists(sFolder))
                Directory.CreateDirectory(sFolder);

            sFolder = Path.Combine(Application.StartupPath, PATH_CACHE);
            if (!Directory.Exists(sFolder))
                Directory.CreateDirectory(sFolder);

        }
        public static void init_thread()
        {
            thread_log_proc = new Thread(func_thread_log_proc);
            thread_log_proc.Start();
        }

        public static void deinit_thread()
        {
            if ( thread_log_proc !=  null )  thread_log_proc.Abort();
        }

        
        public static void func_thread_log_proc()
        {
            string s_msg = "";
            while(true)
            {
                Thread.Sleep(10);
                if (!m_lst_logs.TryDequeue(out s_msg))
                    continue;
                

                try
                {
                    if (m_s_log_file_proc.Length == 0)
                        init();

                    string sLog = string.Format("[{0}]: {1}\r\n", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), s_msg);
                    m_fileLog_proc.Write(sLog);

                    if (C_LOGER.add_log_ui != null)
                        C_LOGER.add_log_ui(sLog);

                }
                catch (Exception ex)
                {
                    string sLog = string.Format($"ERROR: {ex.Message}");
                }
            }
        }

        public static string _s_log_prev = "";
        public static DateTime _dt_log_update = DateTime.Now;
        public static void output_proc(string sTxt)
        {
            //if ((DateTime.Now - _dt_log_update).TotalSeconds < 1 && _s_log_prev == sTxt)
            if ((DateTime.Now - _dt_log_update).TotalSeconds < 1 && m_lst_logs.Contains(sTxt))
                return;
            
            m_lst_logs.Enqueue(sTxt);
            
            _s_log_prev = sTxt;
            _dt_log_update = DateTime.Now;
        }

        private static void make_price_file_name(string s_log_folder, string s_product_name = "")
        {
            string s_key_name = s_log_folder + s_product_name;
            
            m_dic_rec_price_file[s_key_name] = Path.Combine(Application.StartupPath, PATH_REC_PRICE, 
                s_log_folder, s_product_name.Replace('/', '_').Replace(':','_') + "^" + DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss_fff") + ".csv");
            
            m_dic_price_lst[s_key_name] = new List<string>();
            string sFolder = Path.Combine(Application.StartupPath, PATH_REC_PRICE, s_log_folder);
            
            if (!Directory.Exists(sFolder))
                Directory.CreateDirectory(sFolder);
        }

        public static void record_price_done()
        {
            foreach (string key in m_dic_price_lst.Keys)
            {
                if (m_dic_price_lst[key].Count > 0)
                {
                    File.AppendAllLines(m_dic_rec_price_file[key], m_dic_price_lst[key]);
                    m_dic_price_lst[key].Clear();
                }
            }

            m_dic_rec_price_file.Clear();
            m_dic_price_lst.Clear();
        }

        public static void record_price(string s_log_folder, string s_price, string s_product_name = "")
        {
            string s_key_name = s_log_folder + s_product_name;
            if (!m_dic_rec_price_file.ContainsKey(s_key_name))
                make_price_file_name(s_log_folder, s_product_name);

            if (m_dic_price_lst[s_key_name].Count < CONST.RATE_REC_BUF)
            {
                m_dic_price_lst[s_key_name].Add(s_price);
                return;
            }
            // waitHandle.WaitOne();
            
            File.AppendAllLines(m_dic_rec_price_file[s_key_name], m_dic_price_lst[s_key_name]);

            // waitHandle.Set();
            m_dic_price_lst[s_key_name].Clear();
            m_dic_price_lst[s_key_name].Add(s_price);

            //If FileSize over than 2MB
            FileInfo fileInfo = new FileInfo(m_dic_rec_price_file[s_key_name]);
            if (fileInfo.Length > 10 * 1024 * 1024)
                make_price_file_name(s_log_folder, s_product_name);
        }
    }
}
