namespace STaTool {
    partial class MainForm {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            groupBox_connection_info = new GroupBox();
            label_ip = new Label();
            label_port = new Label();
            comboBox_ip = new ComboBox();
            comboBox_port = new ComboBox();
            button_connect = new Button();
            button_disconnect = new Button();
            groupBox_realtime_log = new GroupBox();
            button_clear_log = new Button();
            textBox_realtime_log = new TextBox();
            groupBox_storage_settings = new GroupBox();
            button_browse_curve = new Button();
            textBox_curve_storage_path = new TextBox();
            label_curve_storage_path = new Label();
            button_browse = new Button();
            textBox_storage_path = new TextBox();
            label_storage_path = new Label();
            groupBox_curve_settings = new GroupBox();
            label_close_btn_img = new Label();
            groupBox_plc_settings = new GroupBox();
            textBox_plc_flag_pos = new TextBox();
            textBox_plc_heartbeat_pos = new TextBox();
            label_plc_flag_pos = new Label();
            label_plc_ip = new Label();
            label_plc_heartbeat_pos = new Label();
            label_plc_port = new Label();
            comboBox_plc_ip = new ComboBox();
            comboBox_plc_port = new ComboBox();
            label_save_btn_img = new Label();
            label_blm_btn_img = new Label();
            label_export_btn_img = new Label();
            label_crv_header_img = new Label();
            label_ok_btn_img = new Label();
            comboBox_ok_btn_img = new ComboBox();
            button_ok_btn_img = new Button();
            comboBox_close_btn_img = new ComboBox();
            button_close_btn_img = new Button();
            comboBox_save_btn_img = new ComboBox();
            comboBox_blm_btn_img = new ComboBox();
            button_save_btn_img = new Button();
            label_update_btn_img = new Label();
            button_blm_btn_img = new Button();
            comboBox_crv_header_img = new ComboBox();
            comboBox_export_btn_img = new ComboBox();
            button_crv_header_img = new Button();
            button_export_btn_img = new Button();
            comboBox_update_btn_img = new ComboBox();
            button_capture_update_btn_img = new Button();
            button_start_fetch = new Button();
            checkBox_auto_startup = new CheckBox();
            checkBox_auto_fetch = new CheckBox();
            groupBox1 = new GroupBox();
            groupBox_connection_info.SuspendLayout();
            groupBox_realtime_log.SuspendLayout();
            groupBox_storage_settings.SuspendLayout();
            groupBox_curve_settings.SuspendLayout();
            groupBox_plc_settings.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox_connection_info
            // 
            groupBox_connection_info.Controls.Add(label_ip);
            groupBox_connection_info.Controls.Add(label_port);
            groupBox_connection_info.Controls.Add(comboBox_ip);
            groupBox_connection_info.Controls.Add(comboBox_port);
            groupBox_connection_info.Controls.Add(button_connect);
            groupBox_connection_info.Controls.Add(button_disconnect);
            groupBox_connection_info.Location = new Point(13, 11);
            groupBox_connection_info.Name = "groupBox_connection_info";
            groupBox_connection_info.Size = new Size(805, 136);
            groupBox_connection_info.TabIndex = 0;
            groupBox_connection_info.TabStop = false;
            groupBox_connection_info.Text = "连接信息";
            // 
            // label_ip
            // 
            label_ip.AutoSize = true;
            label_ip.Location = new Point(28, 40);
            label_ip.Name = "label_ip";
            label_ip.Size = new Size(62, 24);
            label_ip.TabIndex = 2;
            label_ip.Text = "IP地址";
            // 
            // label_port
            // 
            label_port.AutoSize = true;
            label_port.Location = new Point(354, 40);
            label_port.Name = "label_port";
            label_port.Size = new Size(64, 24);
            label_port.TabIndex = 2;
            label_port.Text = "端口号";
            // 
            // comboBox_ip
            // 
            comboBox_ip.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_ip.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_ip.FormattingEnabled = true;
            comboBox_ip.Location = new Point(28, 66);
            comboBox_ip.Name = "comboBox_ip";
            comboBox_ip.Size = new Size(295, 32);
            comboBox_ip.TabIndex = 0;
            // 
            // comboBox_port
            // 
            comboBox_port.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_port.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_port.FormattingEnabled = true;
            comboBox_port.Location = new Point(354, 66);
            comboBox_port.Name = "comboBox_port";
            comboBox_port.Size = new Size(145, 32);
            comboBox_port.TabIndex = 1;
            // 
            // button_connect
            // 
            button_connect.Location = new Point(537, 65);
            button_connect.Name = "button_connect";
            button_connect.Size = new Size(112, 34);
            button_connect.TabIndex = 2;
            button_connect.Text = "连接";
            button_connect.UseVisualStyleBackColor = true;
            // 
            // button_disconnect
            // 
            button_disconnect.Enabled = false;
            button_disconnect.Location = new Point(665, 65);
            button_disconnect.Name = "button_disconnect";
            button_disconnect.Size = new Size(112, 34);
            button_disconnect.TabIndex = 3;
            button_disconnect.Text = "断开";
            button_disconnect.UseVisualStyleBackColor = true;
            // 
            // groupBox_realtime_log
            // 
            groupBox_realtime_log.Controls.Add(button_clear_log);
            groupBox_realtime_log.Controls.Add(textBox_realtime_log);
            groupBox_realtime_log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox_realtime_log.Location = new Point(831, 300);
            groupBox_realtime_log.Name = "groupBox_realtime_log";
            groupBox_realtime_log.Size = new Size(805, 397);
            groupBox_realtime_log.TabIndex = 1;
            groupBox_realtime_log.TabStop = false;
            groupBox_realtime_log.Text = "实时日志";
            // 
            // button_clear_log
            // 
            button_clear_log.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_clear_log.Location = new Point(665, 18);
            button_clear_log.Name = "button_clear_log";
            button_clear_log.Size = new Size(112, 34);
            button_clear_log.TabIndex = 1;
            button_clear_log.Text = "清除";
            button_clear_log.UseVisualStyleBackColor = true;
            // 
            // textBox_realtime_log
            // 
            textBox_realtime_log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_realtime_log.BackColor = SystemColors.ButtonHighlight;
            textBox_realtime_log.BorderStyle = BorderStyle.FixedSingle;
            textBox_realtime_log.Location = new Point(28, 58);
            textBox_realtime_log.Multiline = true;
            textBox_realtime_log.Name = "textBox_realtime_log";
            textBox_realtime_log.ReadOnly = true;
            textBox_realtime_log.ScrollBars = ScrollBars.Both;
            textBox_realtime_log.Size = new Size(748, 321);
            textBox_realtime_log.TabIndex = 0;
            textBox_realtime_log.TabStop = false;
            textBox_realtime_log.WordWrap = false;
            // 
            // groupBox_storage_settings
            // 
            groupBox_storage_settings.Controls.Add(button_browse_curve);
            groupBox_storage_settings.Controls.Add(textBox_curve_storage_path);
            groupBox_storage_settings.Controls.Add(label_curve_storage_path);
            groupBox_storage_settings.Controls.Add(button_browse);
            groupBox_storage_settings.Controls.Add(textBox_storage_path);
            groupBox_storage_settings.Controls.Add(label_storage_path);
            groupBox_storage_settings.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            groupBox_storage_settings.Location = new Point(831, 100);
            groupBox_storage_settings.Name = "groupBox_storage_settings";
            groupBox_storage_settings.Size = new Size(805, 192);
            groupBox_storage_settings.TabIndex = 2;
            groupBox_storage_settings.TabStop = false;
            groupBox_storage_settings.Text = "存储配置";
            // 
            // button_browse_curve
            // 
            button_browse_curve.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_browse_curve.Location = new Point(665, 131);
            button_browse_curve.Name = "button_browse_curve";
            button_browse_curve.Size = new Size(112, 34);
            button_browse_curve.TabIndex = 7;
            button_browse_curve.Text = "浏览";
            button_browse_curve.UseVisualStyleBackColor = true;
            // 
            // textBox_curve_storage_path
            // 
            textBox_curve_storage_path.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox_curve_storage_path.Location = new Point(28, 132);
            textBox_curve_storage_path.Name = "textBox_curve_storage_path";
            textBox_curve_storage_path.Size = new Size(622, 30);
            textBox_curve_storage_path.TabIndex = 6;
            // 
            // label_curve_storage_path
            // 
            label_curve_storage_path.AutoSize = true;
            label_curve_storage_path.Location = new Point(28, 106);
            label_curve_storage_path.Name = "label_curve_storage_path";
            label_curve_storage_path.Size = new Size(154, 24);
            label_curve_storage_path.TabIndex = 5;
            label_curve_storage_path.Text = "曲线数据存储路径";
            // 
            // button_browse
            // 
            button_browse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_browse.Location = new Point(665, 65);
            button_browse.Name = "button_browse";
            button_browse.Size = new Size(112, 34);
            button_browse.TabIndex = 4;
            button_browse.Text = "浏览";
            button_browse.UseVisualStyleBackColor = true;
            // 
            // textBox_storage_path
            // 
            textBox_storage_path.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox_storage_path.Location = new Point(28, 66);
            textBox_storage_path.Name = "textBox_storage_path";
            textBox_storage_path.Size = new Size(622, 30);
            textBox_storage_path.TabIndex = 3;
            // 
            // label_storage_path
            // 
            label_storage_path.AutoSize = true;
            label_storage_path.Location = new Point(28, 40);
            label_storage_path.Name = "label_storage_path";
            label_storage_path.Size = new Size(154, 24);
            label_storage_path.TabIndex = 2;
            label_storage_path.Text = "拧紧数据存储路径";
            // 
            // groupBox_curve_settings
            // 
            groupBox_curve_settings.Controls.Add(label_close_btn_img);
            groupBox_curve_settings.Controls.Add(label_ok_btn_img);
            groupBox_curve_settings.Controls.Add(comboBox_ok_btn_img);
            groupBox_curve_settings.Controls.Add(button_ok_btn_img);
            groupBox_curve_settings.Controls.Add(groupBox_plc_settings);
            groupBox_curve_settings.Controls.Add(label_save_btn_img);
            groupBox_curve_settings.Controls.Add(label_blm_btn_img);
            groupBox_curve_settings.Controls.Add(label_export_btn_img);
            groupBox_curve_settings.Controls.Add(label_crv_header_img);
            groupBox_curve_settings.Controls.Add(comboBox_close_btn_img);
            groupBox_curve_settings.Controls.Add(button_close_btn_img);
            groupBox_curve_settings.Controls.Add(comboBox_save_btn_img);
            groupBox_curve_settings.Controls.Add(comboBox_blm_btn_img);
            groupBox_curve_settings.Controls.Add(button_save_btn_img);
            groupBox_curve_settings.Controls.Add(label_update_btn_img);
            groupBox_curve_settings.Controls.Add(button_blm_btn_img);
            groupBox_curve_settings.Controls.Add(comboBox_crv_header_img);
            groupBox_curve_settings.Controls.Add(comboBox_export_btn_img);
            groupBox_curve_settings.Controls.Add(button_crv_header_img);
            groupBox_curve_settings.Controls.Add(button_export_btn_img);
            groupBox_curve_settings.Controls.Add(comboBox_update_btn_img);
            groupBox_curve_settings.Controls.Add(button_capture_update_btn_img);
            groupBox_curve_settings.Controls.Add(button_start_fetch);
            groupBox_curve_settings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox_curve_settings.Location = new Point(13, 154);
            groupBox_curve_settings.Name = "groupBox_curve_settings";
            groupBox_curve_settings.Size = new Size(805, 543);
            groupBox_curve_settings.TabIndex = 3;
            groupBox_curve_settings.TabStop = false;
            groupBox_curve_settings.Text = "曲线抓取配置";
            // 
            // label_close_btn_img
            // 
            label_close_btn_img.AutoSize = true;
            label_close_btn_img.Location = new Point(28, 267);
            label_close_btn_img.Name = "label_close_btn_img";
            label_close_btn_img.Size = new Size(154, 24);
            label_close_btn_img.TabIndex = 2;
            label_close_btn_img.Text = "【关闭】按钮图片";
            //
            // label_ok_btn_img
            //
            label_ok_btn_img.AutoSize = true;
            label_ok_btn_img.Location = new Point(434, 191);
            label_ok_btn_img.Name = "label_ok_btn_img";
            label_ok_btn_img.Size = new Size(154, 24);
            label_ok_btn_img.TabIndex = 2;
            label_ok_btn_img.Text = "【确认】按钮图片";
            // 
            // groupBox_plc_settings
            // 
            groupBox_plc_settings.Controls.Add(textBox_plc_flag_pos);
            groupBox_plc_settings.Controls.Add(textBox_plc_heartbeat_pos);
            groupBox_plc_settings.Controls.Add(label_plc_flag_pos);
            groupBox_plc_settings.Controls.Add(label_plc_ip);
            groupBox_plc_settings.Controls.Add(label_plc_heartbeat_pos);
            groupBox_plc_settings.Controls.Add(label_plc_port);
            groupBox_plc_settings.Controls.Add(comboBox_plc_ip);
            groupBox_plc_settings.Controls.Add(comboBox_plc_port);
            groupBox_plc_settings.Location = new Point(28, 353);
            groupBox_plc_settings.Name = "groupBox_plc_settings";
            groupBox_plc_settings.Size = new Size(750, 119);
            groupBox_plc_settings.TabIndex = 0;
            groupBox_plc_settings.TabStop = false;
            groupBox_plc_settings.Text = "PLC配置";
            // 
            // textBox_plc_flag_pos
            // 
            textBox_plc_flag_pos.Location = new Point(647, 59);
            textBox_plc_flag_pos.Name = "textBox_plc_flag_pos";
            textBox_plc_flag_pos.Size = new Size(64, 30);
            textBox_plc_flag_pos.TabIndex = 3;
            // 
            // textBox_plc_heartbeat_pos
            // 
            textBox_plc_heartbeat_pos.Location = new Point(552, 59);
            textBox_plc_heartbeat_pos.Name = "textBox_plc_heartbeat_pos";
            textBox_plc_heartbeat_pos.Size = new Size(64, 30);
            textBox_plc_heartbeat_pos.TabIndex = 2;
            // 
            // label_plc_flag_pos
            // 
            label_plc_flag_pos.AutoSize = true;
            label_plc_flag_pos.Location = new Point(647, 32);
            label_plc_flag_pos.Name = "label_plc_flag_pos";
            label_plc_flag_pos.Size = new Size(64, 24);
            label_plc_flag_pos.TabIndex = 2;
            label_plc_flag_pos.Text = "标识位";
            // 
            // label_plc_ip
            // 
            label_plc_ip.AutoSize = true;
            label_plc_ip.Location = new Point(33, 35);
            label_plc_ip.Name = "label_plc_ip";
            label_plc_ip.Size = new Size(62, 24);
            label_plc_ip.TabIndex = 2;
            label_plc_ip.Text = "IP地址";
            // 
            // label_plc_heartbeat_pos
            // 
            label_plc_heartbeat_pos.AutoSize = true;
            label_plc_heartbeat_pos.Location = new Point(552, 32);
            label_plc_heartbeat_pos.Name = "label_plc_heartbeat_pos";
            label_plc_heartbeat_pos.Size = new Size(64, 24);
            label_plc_heartbeat_pos.TabIndex = 2;
            label_plc_heartbeat_pos.Text = "心跳位";
            // 
            // label_plc_port
            // 
            label_plc_port.AutoSize = true;
            label_plc_port.Location = new Point(365, 32);
            label_plc_port.Name = "label_plc_port";
            label_plc_port.Size = new Size(64, 24);
            label_plc_port.TabIndex = 2;
            label_plc_port.Text = "端口号";
            // 
            // comboBox_plc_ip
            // 
            comboBox_plc_ip.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_plc_ip.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_plc_ip.FormattingEnabled = true;
            comboBox_plc_ip.Location = new Point(33, 62);
            comboBox_plc_ip.Name = "comboBox_plc_ip";
            comboBox_plc_ip.Size = new Size(295, 32);
            comboBox_plc_ip.TabIndex = 0;
            // 
            // comboBox_plc_port
            // 
            comboBox_plc_port.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_plc_port.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_plc_port.FormattingEnabled = true;
            comboBox_plc_port.Location = new Point(365, 59);
            comboBox_plc_port.Name = "comboBox_plc_port";
            comboBox_plc_port.Size = new Size(145, 32);
            comboBox_plc_port.TabIndex = 1;
            // 
            // label_save_btn_img
            // 
            label_save_btn_img.AutoSize = true;
            label_save_btn_img.Location = new Point(28, 191);
            label_save_btn_img.Name = "label_save_btn_img";
            label_save_btn_img.Size = new Size(154, 24);
            label_save_btn_img.TabIndex = 2;
            label_save_btn_img.Text = "【保存】按钮图片";
            // 
            // label_blm_btn_img
            // 
            label_blm_btn_img.AutoSize = true;
            label_blm_btn_img.Location = new Point(434, 114);
            label_blm_btn_img.Name = "label_blm_btn_img";
            label_blm_btn_img.Size = new Size(210, 24);
            label_blm_btn_img.TabIndex = 2;
            label_blm_btn_img.Text = "【BLM Curve】按钮图片";
            // 
            // label_export_btn_img
            // 
            label_export_btn_img.AutoSize = true;
            label_export_btn_img.Location = new Point(28, 117);
            label_export_btn_img.Name = "label_export_btn_img";
            label_export_btn_img.Size = new Size(197, 24);
            label_export_btn_img.TabIndex = 2;
            label_export_btn_img.Text = "【导出到crv】按钮图片";
            // 
            // label_crv_header_img
            // 
            label_crv_header_img.AutoSize = true;
            label_crv_header_img.Location = new Point(434, 42);
            label_crv_header_img.Name = "label_crv_header_img";
            label_crv_header_img.Size = new Size(154, 24);
            label_crv_header_img.TabIndex = 2;
            label_crv_header_img.Text = "【曲线】表头图片";
            // 
            // comboBox_close_btn_img
            // 
            comboBox_close_btn_img.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_close_btn_img.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_close_btn_img.FormattingEnabled = true;
            comboBox_close_btn_img.Location = new Point(28, 293);
            comboBox_close_btn_img.Name = "comboBox_close_btn_img";
            comboBox_close_btn_img.Size = new Size(244, 32);
            comboBox_close_btn_img.TabIndex = 1;
            //
            // comboBox_ok_btn_img
            //
            comboBox_ok_btn_img.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_ok_btn_img.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_ok_btn_img.FormattingEnabled = true;
            comboBox_ok_btn_img.Location = new Point(434, 217);
            comboBox_ok_btn_img.Name = "comboBox_ok_btn_img";
            comboBox_ok_btn_img.Size = new Size(244, 32);
            comboBox_ok_btn_img.TabIndex = 1;
            // 
            // button_close_btn_img
            // 
            button_close_btn_img.Location = new Point(280, 291);
            button_close_btn_img.Name = "button_close_btn_img";
            button_close_btn_img.Size = new Size(93, 34);
            button_close_btn_img.TabIndex = 3;
            button_close_btn_img.Text = "截图";
            button_close_btn_img.UseVisualStyleBackColor = true;
            //
            // button_ok_btn_img
            //
            button_ok_btn_img.Location = new Point(684, 215);
            button_ok_btn_img.Name = "button_ok_btn_img";
            button_ok_btn_img.Size = new Size(93, 34);
            button_ok_btn_img.TabIndex = 3;
            button_ok_btn_img.Text = "截图";
            button_ok_btn_img.UseVisualStyleBackColor = true;
            // 
            // comboBox_save_btn_img
            // 
            comboBox_save_btn_img.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_save_btn_img.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_save_btn_img.FormattingEnabled = true;
            comboBox_save_btn_img.Location = new Point(28, 217);
            comboBox_save_btn_img.Name = "comboBox_save_btn_img";
            comboBox_save_btn_img.Size = new Size(244, 32);
            comboBox_save_btn_img.TabIndex = 1;
            // 
            // comboBox_blm_btn_img
            // 
            comboBox_blm_btn_img.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_blm_btn_img.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_blm_btn_img.FormattingEnabled = true;
            comboBox_blm_btn_img.Location = new Point(434, 143);
            comboBox_blm_btn_img.Name = "comboBox_blm_btn_img";
            comboBox_blm_btn_img.Size = new Size(244, 32);
            comboBox_blm_btn_img.TabIndex = 1;
            // 
            // button_save_btn_img
            // 
            button_save_btn_img.Location = new Point(280, 215);
            button_save_btn_img.Name = "button_save_btn_img";
            button_save_btn_img.Size = new Size(93, 34);
            button_save_btn_img.TabIndex = 3;
            button_save_btn_img.Text = "截图";
            button_save_btn_img.UseVisualStyleBackColor = true;
            // 
            // label_update_btn_img
            // 
            label_update_btn_img.AutoSize = true;
            label_update_btn_img.Location = new Point(28, 45);
            label_update_btn_img.Name = "label_update_btn_img";
            label_update_btn_img.Size = new Size(154, 24);
            label_update_btn_img.TabIndex = 2;
            label_update_btn_img.Text = "【更新】按钮图片";
            // 
            // button_blm_btn_img
            // 
            button_blm_btn_img.Location = new Point(684, 140);
            button_blm_btn_img.Name = "button_blm_btn_img";
            button_blm_btn_img.Size = new Size(93, 34);
            button_blm_btn_img.TabIndex = 3;
            button_blm_btn_img.Text = "截图";
            button_blm_btn_img.UseVisualStyleBackColor = true;
            // 
            // comboBox_crv_header_img
            // 
            comboBox_crv_header_img.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_crv_header_img.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_crv_header_img.FormattingEnabled = true;
            comboBox_crv_header_img.Location = new Point(434, 71);
            comboBox_crv_header_img.Name = "comboBox_crv_header_img";
            comboBox_crv_header_img.Size = new Size(244, 32);
            comboBox_crv_header_img.TabIndex = 1;
            // 
            // comboBox_export_btn_img
            // 
            comboBox_export_btn_img.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_export_btn_img.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_export_btn_img.FormattingEnabled = true;
            comboBox_export_btn_img.Location = new Point(28, 144);
            comboBox_export_btn_img.Name = "comboBox_export_btn_img";
            comboBox_export_btn_img.Size = new Size(244, 32);
            comboBox_export_btn_img.TabIndex = 1;
            // 
            // button_crv_header_img
            // 
            button_crv_header_img.Location = new Point(684, 68);
            button_crv_header_img.Name = "button_crv_header_img";
            button_crv_header_img.Size = new Size(93, 34);
            button_crv_header_img.TabIndex = 3;
            button_crv_header_img.Text = "截图";
            button_crv_header_img.UseVisualStyleBackColor = true;
            // 
            // button_export_btn_img
            // 
            button_export_btn_img.Location = new Point(280, 143);
            button_export_btn_img.Name = "button_export_btn_img";
            button_export_btn_img.Size = new Size(93, 34);
            button_export_btn_img.TabIndex = 3;
            button_export_btn_img.Text = "截图";
            button_export_btn_img.UseVisualStyleBackColor = true;
            // 
            // comboBox_update_btn_img
            // 
            comboBox_update_btn_img.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBox_update_btn_img.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox_update_btn_img.FormattingEnabled = true;
            comboBox_update_btn_img.Location = new Point(28, 72);
            comboBox_update_btn_img.Name = "comboBox_update_btn_img";
            comboBox_update_btn_img.Size = new Size(244, 32);
            comboBox_update_btn_img.TabIndex = 1;
            // 
            // button_capture_update_btn_img
            // 
            button_capture_update_btn_img.Location = new Point(280, 71);
            button_capture_update_btn_img.Name = "button_capture_update_btn_img";
            button_capture_update_btn_img.Size = new Size(93, 34);
            button_capture_update_btn_img.TabIndex = 3;
            button_capture_update_btn_img.Text = "截图";
            button_capture_update_btn_img.UseVisualStyleBackColor = true;
            // 
            // button_start_fetch
            // 
            button_start_fetch.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            button_start_fetch.Anchor = AnchorStyles.Bottom;
            button_start_fetch.Location = new Point(665, 491);
            button_start_fetch.Name = "button_start_fetch";
            button_start_fetch.Size = new Size(112, 34);
            button_start_fetch.TabIndex = 3;
            button_start_fetch.Text = "开始抓取";
            button_start_fetch.UseVisualStyleBackColor = true;
            // 
            // checkBox_auto_startup
            // 
            checkBox_auto_startup.AutoSize = true;
            checkBox_auto_startup.Location = new Point(28, 40);
            checkBox_auto_startup.Name = "checkBox_auto_startup";
            checkBox_auto_startup.Size = new Size(144, 28);
            checkBox_auto_startup.TabIndex = 0;
            checkBox_auto_startup.Text = "开机自动启动";
            checkBox_auto_startup.UseVisualStyleBackColor = true;
            // 
            // checkBox_auto_fetch
            // 
            checkBox_auto_fetch.AutoSize = true;
            checkBox_auto_fetch.Location = new Point(200, 40);
            checkBox_auto_fetch.Name = "checkBox_auto_fetch";
            checkBox_auto_fetch.Size = new Size(144, 28);
            checkBox_auto_fetch.TabIndex = 1;
            checkBox_auto_fetch.Text = "启动自动抓取";
            checkBox_auto_fetch.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBox_auto_fetch);
            groupBox1.Controls.Add(checkBox_auto_startup);
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            groupBox1.Location = new Point(831, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(805, 83);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "其他设置";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1649, 712);
            Controls.Add(groupBox1);
            Controls.Add(groupBox_curve_settings);
            Controls.Add(groupBox_storage_settings);
            Controls.Add(groupBox_realtime_log);
            Controls.Add(groupBox_connection_info);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STa Tool";
            groupBox_connection_info.ResumeLayout(false);
            groupBox_connection_info.PerformLayout();
            groupBox_realtime_log.ResumeLayout(false);
            groupBox_realtime_log.PerformLayout();
            groupBox_storage_settings.ResumeLayout(false);
            groupBox_storage_settings.PerformLayout();
            groupBox_curve_settings.ResumeLayout(false);
            groupBox_curve_settings.PerformLayout();
            groupBox_plc_settings.ResumeLayout(false);
            groupBox_plc_settings.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox_connection_info;
        private ComboBox comboBox_ip;
        private Label label_ip;
        private Label label_port;
        private ComboBox comboBox_port;
        private Button button_disconnect;
        private Button button_connect;
        private GroupBox groupBox_realtime_log;
        private TextBox textBox_realtime_log;
        private Button button_clear_log;
        private GroupBox groupBox_storage_settings;
        private Button button_browse;
        private TextBox textBox_storage_path;
        private Label label_storage_path;
        private GroupBox groupBox_curve_settings;
        private Label label_update_btn_img;
        private ComboBox comboBox_update_btn_img;
        private Button button_start_fetch;
        private Button button_capture_update_btn_img;
        private Label label_blm_btn_img;
        private Label label_export_btn_img;
        private Label label_crv_header_img;
        private ComboBox comboBox_blm_btn_img;
        private Button button_blm_btn_img;
        private ComboBox comboBox_crv_header_img;
        private ComboBox comboBox_export_btn_img;
        private Button button_crv_header_img;
        private Button button_export_btn_img;
        private Label label_save_btn_img;
        private ComboBox comboBox_save_btn_img;
        private Button button_save_btn_img;
        private Label label_close_btn_img;
        private ComboBox comboBox_close_btn_img;
        private Button button_close_btn_img;
        private Label label_ok_btn_img;
        private ComboBox comboBox_ok_btn_img;
        private Button button_ok_btn_img;
        private GroupBox groupBox_plc_settings;
        private Label label_plc_ip;
        private Label label_plc_heartbeat_pos;
        private Label label_plc_port;
        private ComboBox comboBox_plc_ip;
        private ComboBox comboBox_plc_port;
        private TextBox textBox_plc_heartbeat_pos;
        private TextBox textBox_plc_flag_pos;
        private Label label_plc_flag_pos;
        private CheckBox checkBox_auto_startup;
        private CheckBox checkBox_auto_fetch;
        private GroupBox groupBox1;
        private Button button_browse_curve;
        private TextBox textBox_curve_storage_path;
        private Label label_curve_storage_path;
    }
}
