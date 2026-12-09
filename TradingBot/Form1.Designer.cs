namespace TradingBot
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_run = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.chk_simulate = new System.Windows.Forms.CheckBox();
            this.lbl_Bench_Head = new System.Windows.Forms.Label();
            this.lbl_bench_value = new System.Windows.Forms.Label();
            this.txt_vars = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txt_params = new System.Windows.Forms.TextBox();
            this.ctl_status_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.gbox_log = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.gbox_log.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_run
            // 
            this.btn_run.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_run.Location = new System.Drawing.Point(19, 23);
            this.btn_run.Name = "btn_run";
            this.btn_run.Size = new System.Drawing.Size(87, 27);
            this.btn_run.TabIndex = 1;
            this.btn_run.Text = "Run";
            this.btn_run.UseVisualStyleBackColor = true;
            this.btn_run.Click += new System.EventHandler(this.btn_run_Click);
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.Location = new System.Drawing.Point(6, 22);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(441, 419);
            this.txtLog.TabIndex = 3;
            // 
            // chk_simulate
            // 
            this.chk_simulate.AutoSize = true;
            this.chk_simulate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_simulate.Location = new System.Drawing.Point(651, 26);
            this.chk_simulate.Name = "chk_simulate";
            this.chk_simulate.Size = new System.Drawing.Size(89, 21);
            this.chk_simulate.TabIndex = 4;
            this.chk_simulate.Text = "Simulate";
            this.chk_simulate.UseVisualStyleBackColor = true;
            this.chk_simulate.CheckedChanged += new System.EventHandler(this.chk_simulate_CheckedChanged);
            // 
            // lbl_Bench_Head
            // 
            this.lbl_Bench_Head.AutoSize = true;
            this.lbl_Bench_Head.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bench_Head.Location = new System.Drawing.Point(126, 27);
            this.lbl_Bench_Head.Name = "lbl_Bench_Head";
            this.lbl_Bench_Head.Size = new System.Drawing.Size(190, 17);
            this.lbl_Bench_Head.TabIndex = 5;
            this.lbl_Bench_Head.Text = "BenchMark ( ms / tick ) : ";
            // 
            // lbl_bench_value
            // 
            this.lbl_bench_value.AutoSize = true;
            this.lbl_bench_value.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bench_value.Location = new System.Drawing.Point(320, 28);
            this.lbl_bench_value.Name = "lbl_bench_value";
            this.lbl_bench_value.Size = new System.Drawing.Size(17, 17);
            this.lbl_bench_value.TabIndex = 6;
            this.lbl_bench_value.Text = "0";
            // 
            // txt_vars
            // 
            this.txt_vars.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_vars.Location = new System.Drawing.Point(6, 3);
            this.txt_vars.Multiline = true;
            this.txt_vars.Name = "txt_vars";
            this.txt_vars.ReadOnly = true;
            this.txt_vars.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_vars.Size = new System.Drawing.Size(278, 381);
            this.txt_vars.TabIndex = 7;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(6, 22);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(298, 419);
            this.tabControl1.TabIndex = 8;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txt_vars);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(290, 390);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Vars";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.txt_params);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(290, 390);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Params";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txt_params
            // 
            this.txt_params.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_params.Location = new System.Drawing.Point(6, 5);
            this.txt_params.Multiline = true;
            this.txt_params.Name = "txt_params";
            this.txt_params.ReadOnly = true;
            this.txt_params.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_params.Size = new System.Drawing.Size(278, 394);
            this.txt_params.TabIndex = 8;
            // 
            // ctl_status_label
            // 
            this.ctl_status_label.AutoSize = false;
            this.ctl_status_label.Name = "ctl_status_label";
            this.ctl_status_label.Size = new System.Drawing.Size(200, 23);
            this.ctl_status_label.Text = "status :";
            this.ctl_status_label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctl_status_label});
            this.statusStrip1.Location = new System.Drawing.Point(0, 539);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(797, 28);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // gbox_log
            // 
            this.gbox_log.Controls.Add(this.txtLog);
            this.gbox_log.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbox_log.Location = new System.Drawing.Point(12, 84);
            this.gbox_log.Name = "gbox_log";
            this.gbox_log.Size = new System.Drawing.Size(453, 447);
            this.gbox_log.TabIndex = 9;
            this.gbox_log.TabStop = false;
            this.gbox_log.Text = "Logger";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tabControl1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(471, 84);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(314, 447);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Bot Info";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_run);
            this.groupBox2.Controls.Add(this.chk_simulate);
            this.groupBox2.Controls.Add(this.lbl_Bench_Head);
            this.groupBox2.Controls.Add(this.lbl_bench_value);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(759, 66);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Controller";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.ClientSize = new System.Drawing.Size(797, 567);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbox_log);
            this.Controls.Add(this.statusStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmMain";
            this.Text = "Trading Bot";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.gbox_log.ResumeLayout(false);
            this.gbox_log.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_run;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.CheckBox chk_simulate;
        private System.Windows.Forms.Label lbl_Bench_Head;
        private System.Windows.Forms.Label lbl_bench_value;
        private System.Windows.Forms.TextBox txt_vars;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox txt_params;
        private System.Windows.Forms.ToolStripStatusLabel ctl_status_label;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.GroupBox gbox_log;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}

