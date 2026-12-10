using System.Drawing;
using System.Windows.Forms;

class MainForm : Form
{
    private readonly Button startButton;
    private readonly Button stopButton;
    private readonly Label statusLabel;

    private CancellationTokenSource? cts;

    private bool closeRequested;

    private readonly AutomationSettings settings = AutomationSettings.Load("settings.json");

    private readonly TableLayoutPanel resultsPanel = new()
    {
        ColumnCount = 4,
        RowCount = 4,
        AutoSize = true,
        Dock = DockStyle.Top
    };

    private readonly Label[] targetLabels = new Label[3];
    private readonly Label[] finalLabels = new Label[3];
    private readonly Label[] errorLabels = new Label[3];

    private readonly TableLayoutPanel settingsPanel = new()
    {
        ColumnCount = 2,
        AutoSize = true,
        Dock = DockStyle.Top
    };

    public MainForm()
    {
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        Text = "Auto Mix +";
        ClientSize = new Size(450, 600);
        MinimumSize = new Size(400, 300);
        StartPosition = FormStartPosition.CenterScreen;

        TableLayoutPanel mainPanel = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(10),
            AutoScroll = true
        };

        mainPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100)
        );

        for (int i = 0; i < 4; i++)
        {
            mainPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize)
            );
        }

        FlowLayoutPanel buttonPanel = new()
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = false
        };


        startButton = new Button
        {
            Text = "Start",
            Location = new Point(20, 20),
            Size = new Size(170, 40)
        };

        stopButton = new Button
        {
            Text = "Stop",
            Location = new Point(210, 20),
            Size = new Size(170, 40),
            Enabled = false
        };

        startButton.Click += StartClicked;
        stopButton.Click += StopClicked;

        buttonPanel.Controls.Add(startButton);
        buttonPanel.Controls.Add(stopButton);

        mainPanel.Controls.Add(buttonPanel, 0, 0);

        statusLabel = new Label
        {
            Text = "Status: Idle",
            Location = new Point(20, 85),
            AutoSize = true
        };

        mainPanel.Controls.Add(statusLabel, 0, 1);

        InitializeResultsPanel();

        mainPanel.Controls.Add(resultsPanel, 0, 2);

        settingsPanel.RowCount = 0;

        settingsPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 65)
        );

        settingsPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 35)
        );

        // Repetition
        AddSection("Repetition");

        AddNumericSetting(
            "Repeat count",
            settings.RepeatCount,
            1, 1000, 1, 0,
            v => settings.RepeatCount = (int)v
        );

        AddNumericSetting(
            "Repeat delay (ms)",
            settings.RepeatDelay,
            0, 10000, 100, 0,
            v => settings.RepeatDelay = (int)v
        );


        // Progress detection
        AddSection("Progress detection");

        AddNumericSetting(
            "Red threshold",
            settings.RedThreshold,
            0, 255, 1, 0,
            v => settings.RedThreshold = (int)v
        );

        AddNumericSetting(
            "Offset (%)",
            (decimal)settings.Offset,
            -5, 5, 0.01m, 2,
            v => settings.Offset = (double)v
        );

        AddNumericSetting(
            "Tolerance (%)",
            (decimal)settings.Tolerance,
            0, 5, 0.05m, 2,
            v => settings.Tolerance = (double)v
        );


        // Mouse control
        AddSection("Mouse control");

        AddNumericSetting(
            "Fine threshold (%)",
            (decimal)settings.FineThreshold,
            0, 20, 0.5m, 2,
            v => settings.FineThreshold = (double)v
        );


        // Timing (milliseconds)
        AddSection("Timing (milliseconds)");

        AddNumericSetting(
            "Cursor delay (ms)",
            settings.CursorDelay,
            0, 1000, 10, 0,
            v => settings.CursorDelay = (int)v
        );

        AddNumericSetting(
            "Button delay (ms)",
            settings.ButtonDelay,
            0, 2000, 10, 0,
            v => settings.ButtonDelay = (int)v
        );

        AddNumericSetting(
            "Polling delay (ms)",
            settings.PollingDelay,
            0, 100, 1, 0,
            v => settings.PollingDelay = (int)v
        );

        AddNumericSetting(
            "Final hold delay (ms)",
            settings.FinalHoldDelay,
            0, 2000, 25, 0,
            v => settings.FinalHoldDelay = (int)v
        );

        AddNumericSetting(
            "Timeout delay (ms)",
            settings.Timeout,
            0, 60000, 1500, 0,
            v => settings.Timeout = (int)v
        );


        // Fine adjustment
        AddSection("Fine adjustment");

        AddNumericSetting(
            "Large Pulse delay (ms)",
            settings.LargePulse,
            0, 2000, 10, 0,
            v => settings.LargePulse = (int)v
        );

        AddNumericSetting(
            "Medium Pulse delay (ms)",
            settings.MediumPulse,
            0, 2000, 10, 0,
            v => settings.MediumPulse = (int)v
        );

        AddNumericSetting(
            "Small Pulse delay (ms)",
            settings.SmallPulse,
            0, 2000, 10, 0,
            v => settings.SmallPulse = (int)v
        );

        AddNumericSetting(
            "Minimum Pulse delay (ms)",
            settings.MinimumPulse,
            0, 2000, 10, 0,
            v => settings.MinimumPulse = (int)v
        );

        AddNumericSetting(
            "Inter Pulse delay (ms)",
            settings.PulseDelay,
            0, 2000, 10, 0,
            v => settings.PulseDelay = (int)v
        );

        // Mouse reliability
        AddSection("Mouse reliability");

        AddNumericSetting(
            "Stall timeout (ms)",
            settings.StallTimeout,
            100, 5000, 50, 0,
            v => settings.StallTimeout = (int)v
        );

        AddNumericSetting(
            "Maximum mouse retries",
            settings.MaxMouseRetries,
            0, 10, 1, 0,
            v => settings.MaxMouseRetries = (int)v
        );

        AddNumericSetting(
            "Mouse retry delay (ms)",
            settings.MouseRetryDelay,
            0, 1000, 25, 0,
            v => settings.MouseRetryDelay = (int)v
        );

        // OCR
        AddSection("OCR");

        AddNumericSetting(
            "OCR scale",
            settings.OcrScale,
            1, 8, 1, 0,
            v => settings.OcrScale = (int)v
        );

        mainPanel.Controls.Add(settingsPanel, 0, 3);

        Controls.Add(mainPanel);

    }

    private async void StartClicked(object? sender, EventArgs e)
    {
        if (cts != null)
            return;

        cts = new CancellationTokenSource();

        startButton.Enabled = false;
        stopButton.Enabled = true;

        statusLabel.Text = "Status: Running";

        try
        {

            IProgress<AutomationResult> results = new Progress<AutomationResult>(UpdateResult);

            IProgress<double[]> detectedTargets = new Progress<double[]>(UpdateTargets);

            AutomationSettings runSettings = settings.Clone();

            IProgress<int> repetition = new Progress<int>(current =>
            {
                statusLabel.Text =
                    $"Running: {current}/{runSettings.RepeatCount}";

                ResetResults();
            });

            var automation = new Automation();

            settingsPanel.Enabled = false;

            settings.Save("settings.json");

            await Task.Run(() => automation.Run(cts.Token, runSettings, results, repetition, detectedTargets));

            statusLabel.Text = cts.IsCancellationRequested
                ? "Status: Cancelled"
                : "Status: Finished";
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Error: {ex.Message}";
        }
        finally
        {
            cts.Dispose();
            cts = null;

            startButton.Enabled = true;
            stopButton.Enabled = false;
            settingsPanel.Enabled = true;

            if (closeRequested)
                Close();
        }
    }

    private void StopClicked(object? sender, EventArgs e)
    {
        cts?.Cancel();

        statusLabel.Text = "Status: Stopping...";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (cts != null)
        {
            e.Cancel = true;
            closeRequested = true;

            cts.Cancel();

            statusLabel.Text = "Stopping before closing...";
        }

        base.OnFormClosing(e);
        if (!e.Cancel)
        {
            try
            {
                settings.Save("settings.json");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not save settings: {ex.Message}"
                );
            }
        }
    }

    private NumericUpDown AddNumericSetting(
    string label,
    decimal value,
    decimal min,
    decimal max,
    decimal increment,
    int decimalPlaces,
    Action<decimal> onChanged)
    {
        Label title = new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(5)
        };

        NumericUpDown input = new NumericUpDown
        {
            Minimum = min,
            Maximum = max,
            Increment = increment,
            DecimalPlaces = decimalPlaces,
            Value = value,
            Width = 120,
            Margin = new Padding(5)
        };

        input.MouseWheel += (sender, e) =>
        {
            if (e is HandledMouseEventArgs handled)
                handled.Handled = true;
        };

        input.ValueChanged += (sender, e) =>
        {
            onChanged(input.Value);
        };

        int row = settingsPanel.RowCount++;

        settingsPanel.RowStyles.Add(
            new RowStyle(SizeType.AutoSize)
        );

        settingsPanel.Controls.Add(title, 0, row);
        settingsPanel.Controls.Add(input, 1, row);

        return input;
    }

    private void AddSection(string text)
    {
        Label dividerLabel = new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Margin = new Padding(5, 15, 5, 5),
            Dock = DockStyle.Fill
        };

        int row = settingsPanel.RowCount++;

        settingsPanel.RowStyles.Add(
            new RowStyle(SizeType.AutoSize)
        );

        settingsPanel.Controls.Add(dividerLabel, 0, row);
        settingsPanel.SetColumnSpan(dividerLabel, 2);
    }

    private Label CreateResultLabel(string text, bool bold = false)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Font = bold
                ? new Font(Font, FontStyle.Bold)
                : Font,
            Margin = new Padding(5)
        };
    }

    private void InitializeResultsPanel()
    {
        for (int i = 0; i < 4; i++)
        {
            resultsPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25)
            );

            resultsPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize)
            );
        }

        resultsPanel.Controls.Add(
            CreateResultLabel("Button", true), 0, 0);

        resultsPanel.Controls.Add(
            CreateResultLabel("Target", true), 1, 0);

        resultsPanel.Controls.Add(
            CreateResultLabel("Final", true), 2, 0);

        resultsPanel.Controls.Add(
            CreateResultLabel("Error", true), 3, 0);

        for (int i = 0; i < 3; i++)
        {
            targetLabels[i] = CreateResultLabel("—");
            finalLabels[i] = CreateResultLabel("—");
            errorLabels[i] = CreateResultLabel("—");

            resultsPanel.Controls.Add(
                CreateResultLabel($"#{i + 1}"), 0, i + 1);

            resultsPanel.Controls.Add(
                targetLabels[i], 1, i + 1);

            resultsPanel.Controls.Add(
                finalLabels[i], 2, i + 1);

            resultsPanel.Controls.Add(
                errorLabels[i], 3, i + 1);
        }
    }

    private void UpdateResult(AutomationResult result)
    {
        int i = result.ButtonIndex;

        finalLabels[i].Text = $"{result.FinalProgress:F2}%";

        if (!result.FineAdjustment)
        {
            errorLabels[i].Text = "—";
            errorLabels[i].ForeColor = SystemColors.ControlText;
            return;
        }

        errorLabels[i].Text =
            $"{result.Error:+0.00;-0.00;0.00}%";

        errorLabels[i].ForeColor =
            Math.Abs(result.Error) <= result.Tolerance
                ? Color.ForestGreen
                : Color.Firebrick;
    }

    private void UpdateTargets(double[] targets)
    {
        for (int i = 0; i < targetLabels.Length; i++)
        {
            targetLabels[i].Text = i < targets.Length
                ? $"{targets[i]:F2}%"
                : "—";
        }
    }

    private void ResetResults()
    {
        for (int i = 0; i < 3; i++)
        {
            targetLabels[i].Text = "—";
            finalLabels[i].Text = "—";
            errorLabels[i].Text = "—";

            errorLabels[i].ForeColor =
                SystemColors.ControlText;
        }
    }

}