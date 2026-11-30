namespace Names
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            navigationPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            homeButton = new Button();
            classesButton = new Button();
            appearanceButton = new Button();
            pagePanel = new Panel();
            navigationPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // navigationPanel
            // 
            navigationPanel.AccessibleRole = AccessibleRole.MenuBar;
            navigationPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            navigationPanel.BackColor = Color.DarkGray;
            navigationPanel.Controls.Add(tableLayoutPanel1);
            navigationPanel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navigationPanel.Location = new Point(0, 0);
            navigationPanel.Margin = new Padding(0);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(250, 1035);
            navigationPanel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(homeButton, 0, 0);
            tableLayoutPanel1.Controls.Add(classesButton, 0, 1);
            tableLayoutPanel1.Controls.Add(appearanceButton, 0, 2);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 735F));
            tableLayoutPanel1.Size = new Size(250, 1035);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // homeButton
            // 
            homeButton.BackColor = Color.DarkOrange;
            homeButton.FlatStyle = FlatStyle.Popup;
            homeButton.Font = new Font("Franklin Gothic Medium Cond", 10F, FontStyle.Bold);
            homeButton.Location = new Point(10, 10);
            homeButton.Margin = new Padding(10);
            homeButton.Name = "homeButton";
            homeButton.Size = new Size(230, 40);
            homeButton.TabIndex = 0;
            homeButton.Text = "Home";
            homeButton.UseVisualStyleBackColor = false;
            homeButton.Click += homeButton_Click;
            // 
            // classesButton
            // 
            classesButton.BackColor = Color.DarkOrange;
            classesButton.FlatStyle = FlatStyle.Popup;
            classesButton.Font = new Font("Franklin Gothic Medium Cond", 10F, FontStyle.Bold);
            classesButton.Location = new Point(10, 70);
            classesButton.Margin = new Padding(10);
            classesButton.Name = "classesButton";
            classesButton.Size = new Size(230, 40);
            classesButton.TabIndex = 1;
            classesButton.Text = "Class Settings";
            classesButton.UseVisualStyleBackColor = false;
            classesButton.Click += classesButton_Click;
            // 
            // appearanceButton
            // 
            appearanceButton.BackColor = Color.DarkOrange;
            appearanceButton.FlatStyle = FlatStyle.Popup;
            appearanceButton.Font = new Font("Franklin Gothic Medium Cond", 10F, FontStyle.Bold);
            appearanceButton.Location = new Point(10, 130);
            appearanceButton.Margin = new Padding(10);
            appearanceButton.Name = "appearanceButton";
            appearanceButton.Size = new Size(230, 40);
            appearanceButton.TabIndex = 2;
            appearanceButton.Text = "Appearance";
            appearanceButton.UseVisualStyleBackColor = false;
            appearanceButton.Click += appearanceButton_Click;
            // 
            // pagePanel
            // 
            pagePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pagePanel.BackColor = SystemColors.ControlDarkDark;
            pagePanel.BorderStyle = BorderStyle.FixedSingle;
            pagePanel.Location = new Point(250, 0);
            pagePanel.Margin = new Padding(0);
            pagePanel.Name = "pagePanel";
            pagePanel.Size = new Size(1650, 1035);
            pagePanel.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1900, 1035);
            Controls.Add(pagePanel);
            Controls.Add(navigationPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Homework Time Tracker     Version: 1.1.6";
            WindowState = FormWindowState.Maximized;
            navigationPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private Panel navigationPanel;
        private Button appearanceButton;
        private Button classesButton;
        private Button homeButton;
        private Panel pagePanel;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
