using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using TradingBot.Common;

namespace TradingBot
{
    public partial class FrmMain : Form
    {
        CTradingCore cTradingCore = new CTradingCore();
        
        bool is_running = false;
        Thread thread_check_rest = null;

        public FrmMain()
        {
            InitializeComponent();

            C_LOGER.add_log_ui = addLog;
            C_LOGER.set_bot_vars = setBotVars;
            C_LOGER.set_bot_params = setBotParams;
            C_LOGER.set_bot_benchmark = setBenchmark;
            C_LOGER.update_status = update_status;
        }

        private void check_rest_time()
        {
            while(is_running)
            {
                Thread.Sleep(1000);
                if (!is_running)
                    break;
                if ( CONFIG.is_rest_time() )
                {
                    if (cTradingCore.m_eWork_state == E_WORK_STATE.RUN)
                    {
                        addLog("Rest time!");
                        core_stop();
                    }
                }
                else
                {
                    if (cTradingCore.m_eWork_state == E_WORK_STATE.STOP)
                    {
                        addLog("Work time!");
                        core_run();
                    }
                }
            }
        }

        private void core_run()
        {
            CTradingCore.m_eWork_mode = E_WORK_MODE.REALTIME;
            E_ERROR eRet = cTradingCore.init_core();
            if (eRet == E_ERROR.NONE)
            { 
                Task.Run( cTradingCore.run );
                Thread.Sleep(100);
                Task.Run(cTradingCore.check_benchmark);

                if (thread_check_rest == null)
                {
                    is_running = true;
                    thread_check_rest = new Thread(check_rest_time);
                    thread_check_rest.Start();
                }
            }
        }
        private void core_stop()
        {
            cTradingCore.m_eWork_state = E_WORK_STATE.STOP;
        }
        private void btn_run_Click(object sender, EventArgs e)
        {
            CTradingCore.is_simulate = chk_simulate.Checked;
            
            if (btn_run.Text == "Run")
            {
                core_run();
                btn_run.Text = "Stop";
                update_status("Started");
            }
            else
            {
                is_running = false;

                if (thread_check_rest != null)
                {
                    thread_check_rest.Join();
                    thread_check_rest = null;
                }

                core_stop();
                btn_run.Text = "Run";
                update_status("Stopped");
            }
        }

        public void setBenchmark(string s_rate)
        {
            if (lbl_bench_value.InvokeRequired)
            {
                lbl_bench_value.Invoke((MethodInvoker)delegate
                {
                    lbl_bench_value.Text = s_rate;
                });
            }
        }

        public void addLog(string sLog)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke((MethodInvoker)delegate
                {
                    if (txtLog.Text.Length > 5000)
                        txtLog.Text = "";
                    txtLog.Text += sLog;
                    txtLog.Text += "\r\n";

                    txtLog.SelectionStart = txtLog.Text.Length;
                    txtLog.ScrollToCaret();
                });
            }
        }

        public void setBotVars(string s_bot_vars)
        {
            if (s_bot_vars == "" || s_bot_vars == null)
                return;
            if (txt_vars.InvokeRequired)
            {
                txt_vars.Invoke((MethodInvoker)delegate
                {
                    txt_vars.Text = s_bot_vars;
                });
            }
            else
            {
                txt_vars.Text = s_bot_vars;
            }
        }

        public void setBotParams(string s_bot_params)
        {
            if (s_bot_params == "" || s_bot_params == null)
                return;
            if (txt_params.InvokeRequired)
            {
                txt_params.Invoke((MethodInvoker)delegate
                {
                    txt_params.Text = s_bot_params;
                });
            }
            else
            {
                txt_params.Text = s_bot_params;
            }
        }

        private void update_status(string sStatus)
        {
            statusStrip1.Invoke((MethodInvoker)delegate
            {
                ctl_status_label.Text = sStatus;
            });
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            is_running = false;
            core_stop();
        }

        private void chk_simulate_CheckedChanged(object sender, EventArgs e)
        {
            CTradingCore.is_simulate = chk_simulate.Checked;
        }
    }
}
