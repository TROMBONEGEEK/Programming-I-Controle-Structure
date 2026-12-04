namespace Names
{
    partial class HomePage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePage));
            LiveChartsCore.Drawing.Padding padding3 = new LiveChartsCore.Drawing.Padding();
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
            LiveChartsCore.Drawing.Padding padding4 = new LiveChartsCore.Drawing.Padding();
            Timers = new Button();
            timerLogs = new DataGridView();
            ClassnameColumn = new DataGridViewTextBoxColumn();
            StartTimeColumn = new DataGridViewTextBoxColumn();
            StopTimeColumn = new DataGridViewTextBoxColumn();
            DurationColumn = new DataGridViewTextBoxColumn();
            DateColumn = new DataGridViewTextBoxColumn();
            cartesianChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            richTextBox1 = new RichTextBox();
            toolStrip1 = new ToolStrip();
            BoldButton = new ToolStripButton();
            ItalicButton = new ToolStripButton();
            UnderlineButton = new ToolStripButton();
            ColorButton = new ToolStripButton();
            BulletPointButton = new ToolStripButton();
            FontButton = new ToolStripButton();
            BackButton = new ToolStripButton();
            ForwardButton = new ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)timerLogs).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Timers
            // 
            Timers.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Timers.BackColor = Color.DarkOrange;
            Timers.FlatStyle = FlatStyle.Popup;
            Timers.Font = new Font("Franklin Gothic Medium Cond", 15F, FontStyle.Bold);
            Timers.ForeColor = SystemColors.ControlText;
            Timers.Location = new Point(1520, 965);
            Timers.Margin = new Padding(10);
            Timers.Name = "Timers";
            Timers.Size = new Size(120, 60);
            Timers.TabIndex = 5;
            Timers.Text = "Timers";
            Timers.UseVisualStyleBackColor = false;
            Timers.Click += Timers_Click;
            // 
            // timerLogs
            // 
            timerLogs.AllowUserToAddRows = false;
            timerLogs.AllowUserToDeleteRows = false;
            timerLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            timerLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            timerLogs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Silver;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            timerLogs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            timerLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            timerLogs.Columns.AddRange(new DataGridViewColumn[] { ClassnameColumn, StartTimeColumn, StopTimeColumn, DurationColumn, DateColumn });
            timerLogs.GridColor = SystemColors.Window;
            timerLogs.Location = new Point(739, 10);
            timerLogs.Margin = new Padding(0, 10, 10, 10);
            timerLogs.Name = "timerLogs";
            timerLogs.ReadOnly = true;
            timerLogs.RowHeadersWidth = 51;
            timerLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            timerLogs.Size = new Size(901, 497);
            timerLogs.TabIndex = 6;
            // 
            // ClassnameColumn
            // 
            ClassnameColumn.HeaderText = "Class";
            ClassnameColumn.MinimumWidth = 6;
            ClassnameColumn.Name = "ClassnameColumn";
            ClassnameColumn.ReadOnly = true;
            // 
            // StartTimeColumn
            // 
            StartTimeColumn.HeaderText = "Start Time";
            StartTimeColumn.MinimumWidth = 6;
            StartTimeColumn.Name = "StartTimeColumn";
            StartTimeColumn.ReadOnly = true;
            // 
            // StopTimeColumn
            // 
            StopTimeColumn.HeaderText = "Stop Time";
            StopTimeColumn.MinimumWidth = 6;
            StopTimeColumn.Name = "StopTimeColumn";
            StopTimeColumn.ReadOnly = true;
            // 
            // DurationColumn
            // 
            DurationColumn.HeaderText = "Duration";
            DurationColumn.MinimumWidth = 6;
            DurationColumn.Name = "DurationColumn";
            DurationColumn.ReadOnly = true;
            // 
            // DateColumn
            // 
            DateColumn.HeaderText = "Date";
            DateColumn.MinimumWidth = 6;
            DateColumn.Name = "DateColumn";
            DateColumn.ReadOnly = true;
            // 
            // cartesianChart
            // 
            cartesianChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cartesianChart.AutoSize = true;
            cartesianChart.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cartesianChart.AutoUpdateEnabled = true;
            cartesianChart.BackColor = Color.Silver;
            cartesianChart.BorderStyle = BorderStyle.Fixed3D;
            cartesianChart.ChartTheme = null;
            skDefaultLegend2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultLegend2.Content = null;
            skDefaultLegend2.IsValid = false;
            skDefaultLegend2.Opacity = 1F;
            padding3.Bottom = 0F;
            padding3.Left = 0F;
            padding3.Right = 0F;
            padding3.Top = 0F;
            skDefaultLegend2.Padding = padding3;
            skDefaultLegend2.RemoveOnCompleted = false;
            skDefaultLegend2.RotateTransform = 0F;
            skDefaultLegend2.X = 0F;
            skDefaultLegend2.Y = 0F;
            cartesianChart.Legend = skDefaultLegend2;
            cartesianChart.Location = new Point(10, 10);
            cartesianChart.Margin = new Padding(10, 10, 0, 10);
            cartesianChart.MatchAxesScreenDataRatio = false;
            cartesianChart.Name = "cartesianChart";
            cartesianChart.Size = new Size(719, 497);
            cartesianChart.TabIndex = 7;
            skDefaultTooltip2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultTooltip2.Content = null;
            skDefaultTooltip2.IsValid = false;
            skDefaultTooltip2.Opacity = 1F;
            padding4.Bottom = 0F;
            padding4.Left = 0F;
            padding4.Right = 0F;
            padding4.Top = 0F;
            skDefaultTooltip2.Padding = padding4;
            skDefaultTooltip2.RemoveOnCompleted = false;
            skDefaultTooltip2.RotateTransform = 0F;
            skDefaultTooltip2.Wedge = 10;
            skDefaultTooltip2.X = 0F;
            skDefaultTooltip2.Y = 0F;
            cartesianChart.Tooltip = skDefaultTooltip2;
            cartesianChart.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
            cartesianChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.24F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0.61F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.15F));
            tableLayoutPanel1.Controls.Add(Timers, 2, 1);
            tableLayoutPanel1.Controls.Add(cartesianChart, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 1);
            tableLayoutPanel1.Controls.Add(timerLogs, 2, 0);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1650, 1035);
            tableLayoutPanel1.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(richTextBox1);
            panel1.Controls.Add(toolStrip1);
            panel1.Location = new Point(0, 517);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(729, 518);
            panel1.TabIndex = 9;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(0, 27);
            richTextBox1.Margin = new Padding(0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBox1.Size = new Size(729, 491);
            richTextBox1.TabIndex = 8;
            richTextBox1.Text = "";
            // 
            // toolStrip1
            // 
            toolStrip1.GripMargin = new Padding(0);
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { BoldButton, ItalicButton, UnderlineButton, ColorButton, BulletPointButton, FontButton, BackButton, ForwardButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(729, 27);
            toolStrip1.TabIndex = 9;
            toolStrip1.Text = "toolStrip1";
            // 
            // BoldButton
            // 
            BoldButton.CheckOnClick = true;
            BoldButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            BoldButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BoldButton.ImageTransparentColor = Color.Magenta;
            BoldButton.Name = "BoldButton";
            BoldButton.Size = new Size(29, 24);
            BoldButton.Text = "B";
            BoldButton.ToolTipText = "Bold";
            BoldButton.Click += BoldButton_Click;
            // 
            // ItalicButton
            // 
            ItalicButton.CheckOnClick = true;
            ItalicButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ItalicButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic);
            ItalicButton.ImageTransparentColor = Color.Magenta;
            ItalicButton.Name = "ItalicButton";
            ItalicButton.Size = new Size(29, 24);
            ItalicButton.Text = "I";
            ItalicButton.ToolTipText = "Italic";
            ItalicButton.Click += ItalicButton_Click;
            // 
            // UnderlineButton
            // 
            UnderlineButton.CheckOnClick = true;
            UnderlineButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            UnderlineButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline);
            UnderlineButton.Image = (Image)resources.GetObject("UnderlineButton.Image");
            UnderlineButton.ImageTransparentColor = Color.Magenta;
            UnderlineButton.Name = "UnderlineButton";
            UnderlineButton.Size = new Size(29, 24);
            UnderlineButton.Text = "U";
            UnderlineButton.ToolTipText = "Underline";
            UnderlineButton.Click += UnderlineButton_Click;
            // 
            // ColorButton
            // 
            ColorButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ColorButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ColorButton.Image = (Image)resources.GetObject("ColorButton.Image");
            ColorButton.ImageTransparentColor = Color.Magenta;
            ColorButton.Name = "ColorButton";
            ColorButton.Size = new Size(50, 24);
            ColorButton.Text = "Color";
            ColorButton.ToolTipText = "Text Color";
            ColorButton.Click += ColorButton_Click;
            // 
            // BulletPointButton
            // 
            BulletPointButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            BulletPointButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BulletPointButton.Image = (Image)resources.GetObject("BulletPointButton.Image");
            BulletPointButton.ImageTransparentColor = Color.Magenta;
            BulletPointButton.Name = "BulletPointButton";
            BulletPointButton.Size = new Size(29, 24);
            BulletPointButton.Text = "•";
            BulletPointButton.ToolTipText = "Bullet Point";
            BulletPointButton.Click += toolStripButton4_Click;
            // 
            // FontButton
            // 
            FontButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            FontButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FontButton.Image = (Image)resources.GetObject("FontButton.Image");
            FontButton.ImageTransparentColor = Color.Magenta;
            FontButton.Name = "FontButton";
            FontButton.Size = new Size(45, 24);
            FontButton.Text = "Font";
            FontButton.ToolTipText = "Text Font";
            FontButton.Click += FontButton_Click;
            // 
            // BackButton
            // 
            BackButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            BackButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BackButton.Image = (Image)resources.GetObject("BackButton.Image");
            BackButton.ImageTransparentColor = Color.Magenta;
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(29, 24);
            BackButton.Text = "↶";
            BackButton.ToolTipText = "Back";
            BackButton.Click += BackButton_Click;
            // 
            // ForwardButton
            // 
            ForwardButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ForwardButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ForwardButton.Image = (Image)resources.GetObject("ForwardButton.Image");
            ForwardButton.ImageTransparentColor = Color.Magenta;
            ForwardButton.Name = "ForwardButton";
            ForwardButton.Size = new Size(29, 24);
            ForwardButton.Text = "↷";
            ForwardButton.ToolTipText = "Forward";
            ForwardButton.Click += ForwardButton_Click;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(tableLayoutPanel1);
            Name = "HomePage";
            Size = new Size(1650, 1035);
            Load += HomePage_Load;
            ((System.ComponentModel.ISupportInitialize)timerLogs).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart;
        private Button Timers;
        private DataGridView timerLogs;
        private DataGridViewTextBoxColumn ClassnameColumn;
        private DataGridViewTextBoxColumn StartTimeColumn;
        private DataGridViewTextBoxColumn StopTimeColumn;
        private DataGridViewTextBoxColumn DurationColumn;
        private DataGridViewTextBoxColumn DateColumn;
        private TableLayoutPanel tableLayoutPanel1;
        private RichTextBox richTextBox1;
        private Panel panel1;
        private ToolStrip toolStrip1;
        private ToolStripButton BoldButton;
        private ToolStripButton ItalicButton;
        private ToolStripButton UnderlineButton;
        private ToolStripButton ColorButton;
        private ToolStripButton BulletPointButton;
        private ToolStripButton FontButton;
        private ToolStripButton BackButton;
        private ToolStripButton ForwardButton;
    }
}