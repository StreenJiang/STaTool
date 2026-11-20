namespace STaTool.utils {
    partial class ImageButtonClickerToolForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            label_info = new Label();
            button_start_fetch = new Button();
            button_stop_fetch = new Button();
            label5 = new Label();
            label6 = new Label();
            textBox_check_interval = new TextBox();
            label_log = new Label();
            textBox_tool_log = new TextBox();
            SuspendLayout();
            //
            // label_info
            //
            label_info.AutoSize = true;
            label_info.Location = new Point(223, 18);
            label_info.Name = "label_info";
            label_info.Size = new Size(214, 24);
            label_info.TabIndex = 0;
            label_info.Text = "提示：按 F10 可停止抓取";
            //
            // button_start_fetch
            //
            button_start_fetch.Location = new Point(204, 332);
            button_start_fetch.Name = "button_start_fetch";
            button_start_fetch.Size = new Size(112, 34);
            button_start_fetch.TabIndex = 1;
            button_start_fetch.Text = "开始抓取";
            button_start_fetch.UseVisualStyleBackColor = true;
            //
            // button_stop_fetch
            //
            button_stop_fetch.Enabled = false;
            button_stop_fetch.Location = new Point(344, 332);
            button_stop_fetch.Name = "button_stop_fetch";
            button_stop_fetch.Size = new Size(112, 34);
            button_stop_fetch.TabIndex = 1;
            button_stop_fetch.Text = "停止抓取";
            button_stop_fetch.UseVisualStyleBackColor = false;
            //
            // label5
            //
            label5.AutoSize = true;
            label5.Location = new Point(16, 62);
            label5.Name = "label5";
            label5.Size = new Size(118, 24);
            label5.TabIndex = 2;
            label5.Text = "标识检查间隔";
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Location = new Point(248, 59);
            label6.Name = "label6";
            label6.Size = new Size(35, 24);
            label6.TabIndex = 2;
            label6.Text = "ms";
            //
            // textBox_check_interval
            //
            textBox_check_interval.Location = new Point(155, 56);
            textBox_check_interval.Name = "textBox_check_interval";
            textBox_check_interval.Size = new Size(87, 30);
            textBox_check_interval.TabIndex = 3;
            textBox_check_interval.Text = "500";
            //
            // label_log
            //
            label_log.AutoSize = true;
            label_log.Location = new Point(16, 104);
            label_log.Name = "label_log";
            label_log.Size = new Size(82, 24);
            label_log.TabIndex = 2;
            label_log.Text = "抓取日志";
            //
            // textBox_tool_log
            //
            textBox_tool_log.BackColor = SystemColors.ButtonHighlight;
            textBox_tool_log.BorderStyle = BorderStyle.FixedSingle;
            textBox_tool_log.Location = new Point(16, 130);
            textBox_tool_log.Multiline = true;
            textBox_tool_log.Name = "textBox_tool_log";
            textBox_tool_log.ReadOnly = true;
            textBox_tool_log.ScrollBars = ScrollBars.Both;
            textBox_tool_log.Size = new Size(628, 188);
            textBox_tool_log.TabIndex = 4;
            textBox_tool_log.TabStop = false;
            textBox_tool_log.WordWrap = false;
            //
            // ImageButtonClickerToolForm
            //
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(660, 380);
            Controls.Add(textBox_tool_log);
            Controls.Add(label_log);
            Controls.Add(textBox_check_interval);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(button_stop_fetch);
            Controls.Add(button_start_fetch);
            Controls.Add(label_info);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ImageButtonClickerToolForm";
            StartPosition = FormStartPosition.Manual;
            Text = "曲线抓取";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_info;
        private Button button_start_fetch;
        private Button button_stop_fetch;
        private Label label5;
        private Label label6;
        private TextBox textBox_check_interval;
        private Label label_log;
        private TextBox textBox_tool_log;
    }
}
