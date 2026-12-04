using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;

namespace Names
{
    public partial class Timers : Form
    {
        private sealed class TimerCardControls
        {
            public required Panel Panel { get; init; }
            public required Label TimeLabel { get; init; }
            public required Button StartButton { get; init; }
            public required Button StopButton { get; init; }
        }

        private readonly HomePage loadLogs;
        private readonly Dictionary<string, Stopwatch> stopwatches = new();
        private readonly Dictionary<string, Label> timeLabels = new();
        private readonly Dictionary<string, TimerCardControls> timerCards = new();
        private readonly Dictionary<string, long> timeDataIds = new();
        private System.Windows.Forms.Timer displayTimer;
        private readonly HashSet<string> timeLimitReached = new();
        private TimeSpan timeLimit = TimeSpan.FromHours(0.75); // Set the time limit to 45 minutes
        private readonly DatabaseHelper databaseHelper;
        public Timers(HomePage homePage)
        {
            InitializeComponent();

            databaseHelper = new DatabaseHelper();
            loadLogs = homePage;

            StartPosition = FormStartPosition.Manual;
            Rectangle workingArea = Screen.FromControl(homePage).WorkingArea;
            Width = (int)(workingArea.Width * 0.26041);
            Height = (int)(workingArea.Height * 0.32407);
            Location = new Point(
                workingArea.Right - Width,
                workingArea.Bottom - Height
            );

            classTimersPanel.Resize += ClassTimersPanel_Resize;
            Shown += Form_Shown;

            displayTimer = new System.Windows.Forms.Timer
            {
                Interval = 100
            };
            displayTimer.Tick += DisplayTimer_Tick;
            displayTimer.Start();
        }



        // 
        private void Form_Shown(object sender, EventArgs e)
        {
            LoadClasses();
            LayoutAllTimerCards();
        }



        // 
        private void ClassTimersPanel_Resize(object? sender, EventArgs e)
        {
            LayoutAllTimerCards();
        }



        //
        private void LayoutAllTimerCards()
        {
            if (classTimersPanel.ClientSize.Width <= 0 || classTimersPanel.ClientSize.Height <= 0)
                return;

            int winW = ClientSize.Width;
            int winH = ClientSize.Height;

            // --- Adjustable ratios based on Timers window (baseline: 520 x 350) ---
            double buttonWidthRatio = 0.19231;      // 100 / 520
            double buttonHeightRatio = 0.11429;     // 40 / 350
            double buttonGapRatio = 0.01923;        // 10 / 520
            double startMarginLeftRatio = 0.00962;  // 5 / 520
            double marginBottomRatio = 0.01429;     // 5 / 350

            int buttonWidth = Math.Max(40, (int)(winW * buttonWidthRatio));
            int buttonHeight = Math.Max(16, (int)(winH * buttonHeightRatio));
            int buttonGap = Math.Max(4, (int)(winW * buttonGapRatio));

            int startMarginLeft = Math.Max(2, (int)(winW * startMarginLeftRatio));
            int marginBottom = Math.Max(2, (int)(winH * marginBottomRatio));

            Padding startMargin = new Padding(startMarginLeft, 0, 0, marginBottom);
            Padding stopMargin = new Padding(0, 0, 0, marginBottom);

            // --- Card & label sizing relative to Timers window ---
            int scrollbarWidth = classTimersPanel.VerticalScroll.Visible
                ? SystemInformation.VerticalScrollBarWidth
                : 0;

            int cardWidth = Math.Max(140, classTimersPanel.ClientSize.Width - scrollbarWidth);
            int cardHeight = Math.Max(85, (int)(winH * 0.31429)); // ~110 on a 350px tall window

            int labelHeight = Math.Max(36, cardHeight - buttonHeight - marginBottom * 3);
            int buttonY = startMarginLeft + labelHeight + marginBottom;

            // --- Font sizes relative to Timers window ---
            float labelFontSize = Math.Clamp(winH * 0.034f, 8.5f, 18f);   // ~12pt at 350px height
            float buttonFontSize = Math.Clamp(winH * 0.026f, 7.5f, 14f);  // ~9pt at 350px height

            classTimersPanel.SuspendLayout();
            try
            {
                foreach (TimerCardControls card in timerCards.Values)
                {
                    card.Panel.SuspendLayout();

                    card.Panel.Margin = new Padding(startMarginLeft, 0, startMarginLeft, marginBottom);
                    card.Panel.Size = new Size(cardWidth, cardHeight);

                    card.TimeLabel.Location = new Point(startMarginLeft, startMarginLeft);
                    card.TimeLabel.Size = new Size(Math.Max(60, cardWidth - startMarginLeft * 2), labelHeight);
                    ReplaceFont(card.TimeLabel, "Segoe UI", labelFontSize, FontStyle.Regular);

                    card.StartButton.Margin = startMargin;
                    PositionButton(card.StartButton, startMarginLeft, buttonY, buttonWidth, buttonHeight, buttonFontSize);

                    card.StopButton.Margin = stopMargin;
                    PositionButton(card.StopButton, startMarginLeft + buttonWidth + buttonGap, buttonY, buttonWidth, buttonHeight, buttonFontSize);

                    card.Panel.ResumeLayout(false);
                }
            }
            finally
            {
                classTimersPanel.ResumeLayout(true);
            }

            classTimersPanel.HorizontalScroll.Enabled = false;
            classTimersPanel.HorizontalScroll.Visible = false;
        }



        // 
        private static void PositionButton(Button button, int x, int y, int width, int height, float fontSize)
        {
            button.Location = new Point(x, y);
            button.Size = new Size(width, height);
            ReplaceFont(button, "Segoe UI", fontSize, FontStyle.Bold);
        }



        //
        private static void ReplaceFont(Control control, string fontFamily, float size, FontStyle style)
        {
            Font? oldFont = control.Font;
            control.Font = new Font(fontFamily, size, style);
            oldFont?.Dispose();
        }



        //
        private void Timers_Activated(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                WindowState = FormWindowState.Minimized;
            }
        }



        //
        private void Close_Click(object sender, EventArgs e)
        {
            Close();
        }



        //
        private void DisplayTimer_Tick(object sender, EventArgs e)
        {
            foreach (var kvp in stopwatches)
            {
                string className = kvp.Key;
                Stopwatch stopwatch = kvp.Value;

                // Check if the elapsed time has reached the time limit
                if (stopwatch.Elapsed >= timeLimit && !timeLimitReached.Contains(className))
                {
                    timeLimitReached.Add(className);
                    stopwatch.Stop();

                    MessageBox.Show("You have reached the time limit for this class.");
                   
                    using var connection = new SqliteConnection($"Data Source={databaseHelper.timeDataPath}");
                    connection.Open();

                    using var command = connection.CreateCommand();
                    command.CommandText = @"
                        UPDATE TimeData 
                        SET StopTime = @StopTime,
                            Duration = @Duration
                        WHERE ID = @Id";
                    command.Parameters.AddWithValue("@StopTime", DateTime.Now);
                    command.Parameters.AddWithValue("@Duration", stopwatch.Elapsed);
                    command.Parameters.AddWithValue("@Id", timeDataIds[className]);
                    command.ExecuteNonQuery();

                    loadLogs.LoadLogs();
                    loadLogs.LoadChart();

                    stopwatches[className].Reset();
                    timeLabels[className].Text = $"{className}:\r\n00:00:00";
                    timeDataIds.Remove(className);
                    timeLimitReached.Remove(className);
                }
                // Update the corresponding label with the elapsed time
                if (timeLabels.TryGetValue(className, out Label? timeLabel))
                {
                    TimeSpan elapsed = stopwatch.Elapsed;
                    timeLabel.Text = $"{className}:\r\n" +
                                     $"{(int)elapsed.TotalHours:00}:" +
                                     $"{elapsed.Minutes:00}:" +
                                     $"{elapsed.Seconds:00}";
                }
            }
        }


 
        //
        private void CreateClassTimer(string className)
        {
            if (!stopwatches.ContainsKey(className))
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatches[className] = stopwatch;

                Panel classPanel = new Panel
                {
                    BackColor = Color.FromArgb(50, 50, 50)
                };
                
                Label timeLabel = new Label
                {
                    AutoSize = false,
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Text = $"{className}:\r\n00:00:00"
                };
               


                //
                Button startButton = new Button
                {
                    Name = "startButton",
                    BackColor = Color.FromArgb(0, 255, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Padding = Padding.Empty,
                    Text = "Start"
                };
                
                // Start Button Starts The Stopwatch and Inserts Data Into The Database
                startButton.Click += (sender, e) =>
                {
                    stopwatches[className].Start();

                    using var connection = new SqliteConnection($"Data Source={databaseHelper.timeDataPath}");
                    connection.Open();

                    using var createTableCommand = connection.CreateCommand();
                    createTableCommand.CommandText = @"
                        CREATE TABLE IF NOT EXISTS TimeData 
                        (
                            ID INTEGER PRIMARY KEY AUTOINCREMENT,
                            ClassName TEXT,
                            StartTime TEXT,
                            StopTime TEXT,
                            Duration TEXT,
                            Date TEXT
                        )";
                    createTableCommand.ExecuteNonQuery();

                    using var command = connection.CreateCommand();
                    command.CommandText = @"
                        INSERT INTO TimeData 
                            (ClassName, StartTime, Date) 
                        VALUES 
                            (@ClassName, @StartTime, @Date)";
                    command.Parameters.AddWithValue("@ClassName", className);
                    command.Parameters.AddWithValue("@StartTime", DateTime.Now);
                    command.Parameters.AddWithValue("@Date", DateTime.Now.Date);
                    command.ExecuteNonQuery();

                    using var idCommand = connection.CreateCommand();
                    idCommand.CommandText = "SELECT last_insert_rowid()";

                    long id = (long)idCommand?.ExecuteScalar()!;
                    timeDataIds[className] = id;

                    loadLogs.LoadLogs();
                    loadLogs.LoadChart();
                };



                // Stop Button Stops The Stopwatch and Inserts Data Into The Database.
                Button stopButton = new Button
                {
                    Name = "stopbutton",
                    BackColor = Color.FromArgb(255, 0, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Padding = Padding.Empty,
                    Text = "Stop"
                };


                // Stop Button Click Event Handler
                stopButton.Click += (sender, e) =>
                {
                    stopwatches[className].Stop();

                    using var connection = new SqliteConnection($"Data Source={databaseHelper.timeDataPath}");
                    connection.Open();

                    using var command = connection.CreateCommand();
                    command.CommandText = @"
                        UPDATE TimeData 
                        SET StopTime = @StopTime,
                            Duration = @Duration
                        WHERE ID = @Id";
                    command.Parameters.AddWithValue("@StopTime", DateTime.Now);
                    command.Parameters.AddWithValue("@Duration", stopwatches[className].Elapsed);
                    command.Parameters.AddWithValue("@Id", timeDataIds[className]);
                    command.ExecuteNonQuery();

                    loadLogs.LoadLogs();
                    loadLogs.LoadChart();

                    stopwatches[className].Reset();
                    timeLabels[className].Text = $"{className}:\r\n00:00:00";
                    timeDataIds.Remove(className);
                    timeLimitReached.Remove(className);
                };


                // Add the timeLabel to the classTimersPanel
                classPanel.Controls.Add(timeLabel);
                // Add the startButton and stopButton to the classPanel
                classPanel.Controls.Add(startButton);
                // Add the stopButton to the classPanel
                classPanel.Controls.Add(stopButton);
                classTimersPanel.Controls.Add(classPanel);


                // Add the timeLabel to the classTimersPanel and store it in the timeLabels dictionary
                timeLabels[className] = timeLabel;
                timerCards[className] = new TimerCardControls
                {
                    Panel = classPanel,
                    TimeLabel = timeLabel,
                    StartButton = startButton,
                    StopButton = stopButton
                };
            }
        }



        //
        private void LoadClasses()
        {
            using var connection = new SqliteConnection($"Data Source={databaseHelper.classesPath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Name FROM Classes";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                string className = reader["Name"]?.ToString() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(className))
                {
                    CreateClassTimer(className);
                }
            }
        }
    }
}