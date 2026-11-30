using System.Drawing.Drawing2D;
using System.Security.Cryptography.X509Certificates;

namespace Names
{
    partial class Timers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Timers));
            Close = new Button();
            Minamize = new Button();
            classTimersPanel = new FlowLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // Close
            // 
            Close.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Close.BackColor = Color.Red;
            Close.Location = new Point(464, 5);
            Close.Margin = new Padding(5);
            Close.Name = "Close";
            Close.Size = new Size(51, 34);
            Close.TabIndex = 0;
            Close.Text = "X";
            Close.UseVisualStyleBackColor = false;
            Close.Click += Close_Click;
            // 
            // Minamize
            // 
            Minamize.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Minamize.BackColor = Color.LightSlateGray;
            Minamize.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Minamize.ForeColor = SystemColors.Desktop;
            Minamize.Location = new Point(405, 5);
            Minamize.Margin = new Padding(5);
            Minamize.Name = "Minamize";
            Minamize.Size = new Size(49, 34);
            Minamize.TabIndex = 1;
            Minamize.Text = "-";
            Minamize.UseVisualStyleBackColor = false;
            Minamize.Click += Timers_Activated;
            // 
            // classTimersPanel
            // 
            classTimersPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            classTimersPanel.AutoScroll = true;
            classTimersPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            classTimersPanel.BackColor = SystemColors.ScrollBar;
            classTimersPanel.FlowDirection = FlowDirection.TopDown;
            classTimersPanel.Location = new Point(0, 0);
            classTimersPanel.Margin = new Padding(0);
            classTimersPanel.Name = "classTimersPanel";
            tableLayoutPanel1.SetRowSpan(classTimersPanel, 2);
            classTimersPanel.Size = new Size(400, 350);
            classTimersPanel.TabIndex = 2;
            classTimersPanel.WrapContents = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76.92377F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.5381155F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.5381155F));
            tableLayoutPanel1.Controls.Add(classTimersPanel, 0, 0);
            tableLayoutPanel1.Controls.Add(Close, 2, 0);
            tableLayoutPanel1.Controls.Add(Minamize, 1, 0);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.857F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 87.143F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(520, 350);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // Timers
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuText;
            ClientSize = new Size(520, 350);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(1920, 1020);
            Name = "Timers";
            Text = "Timers";
            TopMost = true;
            Activated += Timers_Activated;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            //
            //
            //
        }
        #endregion

        private Button Close;
        private Button Minamize;
        private FlowLayoutPanel classTimersPanel;
        private TableLayoutPanel tableLayoutPanel1;
    }
}