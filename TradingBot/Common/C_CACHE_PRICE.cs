using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TradingBot.Common
{
    public class C_CACHE_PRICE
    {
        public List<C_PRICE_TICK> m_lst_tick = new List<C_PRICE_TICK>();
        public List<C_PRICE_MIN> m_lst_min = new List<C_PRICE_MIN>();

        public double m_d_ema = 0;
        private int m_n_ema_period = 1;

        public int m_nCurPos_tick = -1;
        public int m_nCurPos_min = -1;

        private bool m_bIgnore_same_tick = true;
        private bool m_bUpdate_min = false;
        private string m_sName = "";

        public C_CACHE_PRICE(string sName, bool bUpdate_min = false) 
        {
            m_sName = sName;
            m_bUpdate_min= bUpdate_min;
        }

        public void init()
        {
            clear_data();
            load_data();
        }

        public void set_ema(int nPeriod)
        {
            m_n_ema_period= nPeriod;
        }

        public double get_ema(int nPeriod)
        {
            m_n_ema_period = nPeriod;
            return m_d_ema;
        }

        public double get_std(int nPeriod)
        {
            if (nPeriod <= 1)
                return 0;

            double d_std = 0;
            double x = 0;
            for (int i = 0; i < nPeriod; i ++ )
            {
                x = (get_tick_price(i).get_mid() - m_d_ema);
                d_std += x * x;
            }
            d_std = d_std / (nPeriod - 1);
            d_std = Math.Sqrt(d_std);
            return d_std;
        }

        private void calc_ema(double x)
        {
            double r = 2.0 / (1.0 + m_n_ema_period);
            m_d_ema = m_d_ema * (1.0 - r) + x * r;
        }

        
        public void set_ignore_same_tick(bool bVal)
        {
            m_bIgnore_same_tick = bVal;
        }

        public void deinit()
        {
            save_data();
        }

        public void clear_data()
        {
            m_nCurPos_tick = -1;
            m_nCurPos_min = -1;

            m_lst_tick.Clear();
            m_lst_min.Clear();
        }

        public void push_tick(double dAsk, double dBid, DateTime dtTime)
        {
            //check same tick
            if (m_bIgnore_same_tick)
            {
                if (m_nCurPos_tick >= 0)
                {
                    if (Math.Abs(m_lst_tick[m_nCurPos_tick].ask - dAsk) < CONST.ESP &&
                        Math.Abs(m_lst_tick[m_nCurPos_tick].bid - dBid) < CONST.ESP)
                        return;
                }
            }

            m_nCurPos_tick++;
            if (m_lst_tick.Count < CONST.CACHE_SIZE)
            {
                C_PRICE_TICK tick = new C_PRICE_TICK();
                tick.ask = dAsk;
                tick.bid = dBid;
                tick.time = dtTime;
                m_lst_tick.Add(tick);
            }
            else
            {
                if (m_nCurPos_tick == CONST.CACHE_SIZE)
                    m_nCurPos_tick = 0;
                m_lst_tick[m_nCurPos_tick].ask = dAsk;
                m_lst_tick[m_nCurPos_tick].bid = dBid;
                m_lst_tick[m_nCurPos_tick].time = dtTime;
            }

            calc_ema((dAsk + dBid) / 2);

            if (m_bUpdate_min)
                push_min(dAsk, dBid, dtTime);
        }

        private void push_min(double dAsk, double dBid, DateTime dtTime)
        {
            bool bIsNewBar = false;
            if (m_lst_min.Count == 0)
                bIsNewBar = true;
            else
            {
                if ((dtTime - m_lst_min[m_nCurPos_min].m_dtTime).TotalSeconds >= 60)
                {
                    //60 s after new 1 min data
                    bIsNewBar = true;
                }
            }

            if (bIsNewBar)
                m_nCurPos_min++;

            if (bIsNewBar && m_lst_min.Count < CONST.CACHE_SIZE)
            {
                C_PRICE_MIN minData = new C_PRICE_MIN();
                minData.set_val_min(dAsk, dAsk, dAsk, dAsk, dBid, dBid, dBid, dBid);
                minData.m_dtTime = dtTime; //Set open time of 1 min
                m_lst_min.Add(minData);
                return;
            }

            if (m_nCurPos_min == CONST.CACHE_SIZE)
                m_nCurPos_min = 0;

            if (bIsNewBar)
            {
                m_lst_min[m_nCurPos_min].set_val_min(dAsk, dAsk, dAsk, dAsk, dBid, dBid, dBid, dBid);
                m_lst_min[m_nCurPos_min].m_dtTime = dtTime; //Set open time of 1 min
            }
            else
                m_lst_min[m_nCurPos_min].set_val_tick(dAsk, dBid);
        }

        public int get_count_ticks()
        {
            return m_lst_tick.Count;
        }
        public int get_count_mins()
        {
            return m_lst_min.Count;
        }

        public C_PRICE_TICK get_tick_price(int nPos)
        {
            if (m_lst_tick.Count == 0)
                return new C_PRICE_TICK();

            if (m_nCurPos_tick >= nPos)
                return m_lst_tick[m_nCurPos_tick - nPos];

            if (m_lst_tick.Count < CONST.CACHE_SIZE)
                return m_lst_tick[0];

            int nRetPos = m_lst_tick.Count - (nPos - m_nCurPos_tick);
            if (nRetPos < 0) nRetPos = 0;
            if (nRetPos > m_lst_tick.Count - 1) nRetPos = m_lst_tick.Count - 1;
            return m_lst_tick[nRetPos];
        }

        public C_PRICE_MIN get_min_price(int nPos)
        {
            if (m_lst_min.Count == 0)
                return new C_PRICE_MIN();

            if (m_nCurPos_min >= nPos)
                return m_lst_min[m_nCurPos_min - nPos];

            if (m_lst_min.Count < CONST.CACHE_SIZE)
                return m_lst_min[0];

            int nRetPos = m_lst_min.Count - (nPos - m_nCurPos_min);
            if (nRetPos < 0) nRetPos = 0;
            if (nRetPos > m_lst_min.Count - 1) nRetPos = m_lst_min.Count - 1;

            return m_lst_min[nRetPos];
        }

        private string get_file_name()
        {
            string sRet = Path.Combine(Application.StartupPath, C_LOGER.PATH_CACHE + m_sName + ".xml");

            return sRet;
        }

        private bool is_need_save()
        {
            if (m_sName == CONST.NO_SAVE)
                return false;
            if (CTradingCore.m_eWork_mode != E_WORK_MODE.REALTIME)
                return false;
            return true;
        }
        private void save_data()
        {

            if (!is_need_save())
                return;

            string sFile = get_file_name();
            if (File.Exists(sFile))
                File.Delete(sFile);
            try
            {
                var xs = new XmlSerializer(typeof(C_CACHE_PRICE));
                using (TextWriter sw = new StreamWriter(sFile))
                {
                    xs.Serialize(sw, this);
                }
            }
            catch
            {

            }

        }

        private void load_data()
        {
            if (!is_need_save())
                return;

            string sFile = get_file_name();

            if (!File.Exists(sFile))
            {
                C_LOGER.output_proc("Error on load_data, don't exist file :  " + sFile);
                return;
            }

            var xs = new XmlSerializer(typeof(C_CACHE_PRICE));

            using (var sr = new StreamReader(sFile))
            {
                var tempObject = (C_CACHE_PRICE)xs.Deserialize(sr);
                m_lst_tick = tempObject.m_lst_tick;
                m_lst_min = tempObject.m_lst_min;
                
                m_nCurPos_tick = tempObject.m_nCurPos_tick;
                m_nCurPos_min = tempObject.m_nCurPos_min;
            }

            C_LOGER.output_proc("File loaded : " + sFile);
        }

        public double get_MA(int n_period)
        {
            return 0;
        }
    }
}
