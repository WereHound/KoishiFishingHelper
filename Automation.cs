using System.Drawing.Imaging;

using Tesseract;
using System.Text.RegularExpressions;

using InputSimulatorStandard;
using InputSimulatorStandard.Native;

using System.Drawing.Drawing2D;

using System.Diagnostics;

class Automation
{
    public void Run(CancellationToken token, AutomationSettings settings, IProgress<AutomationResult> results, IProgress<int>? repetition = null, IProgress<double[]>? detectedTargets = null)
    {
        // Initialize InputSimulator.
        // Initialize Tesseract.
        // Initialize capture resources.

        // Your existing local functions:
        // CaptureRegion()
        // Upscale()
        // GetProgress()
        // GetPercentages()
        // MousePulse()
        // HoldUntil()

        // Your existing button execution loop.

        var sim = new InputSimulator();

        sim.Mouse.LeftButtonUp();

        Thread.Sleep(100);

        using Bitmap progressBitmap = new Bitmap(552, 1);

        using Graphics progressGraphics = Graphics.FromImage(progressBitmap);

        /*

        using var engine = new TesseractEngine(
            "./tessdata",
            "eng",
            EngineMode.Default
        );

        */

        using var engine = new TesseractEngine(
            Path.Combine(AppContext.BaseDirectory, "tessdata"),
            "eng",
            EngineMode.Default
        );

        engine.SetVariable(
            "tessedit_char_whitelist",
            "0123456789%"
        );

        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

        foreach (Screen screen in Screen.AllScreens)
        {
            Console.WriteLine($"{screen.DeviceName}: {screen.Bounds}");
        }

        Point[] buttons =
        {
            new Point(1750, 440),
            new Point(1930, 440),
            new Point(2110, 440)
        };
        for (int run = 0; run < settings.RepeatCount; run++)
        {
            repetition?.Report(run + 1);

            if (token.IsCancellationRequested)
                return;

            Console.WriteLine(
                $"Run {run + 1}/{settings.RepeatCount}"
            );

            List<double> targets = GetPercentages();

            if (targets.Count == 0)
                throw new InvalidOperationException(
                    "No percentages detected."
                );

            if (targets.Count > buttons.Length)
                throw new InvalidOperationException(
                    "Too many percentages detected."
                );

            if (Math.Abs(targets[^1] - 100.0) > 0.5)
                throw new InvalidOperationException(
                    $"Invalid OCR total: {targets[^1]:F2}%"
                );

            targets[^1] = 100.0;

            detectedTargets?.Report(targets.ToArray());

            for (int i = 0; i < targets.Count; i++)
            {
                if (token.IsCancellationRequested)
                    return;

                bool isLastButton = i == targets.Count - 1;

                double target = isLastButton
                    ? 100.0
                    : targets[i];

                HoldUntil(
                    buttons[i],
                    target,
                    i,
                    fineAdjustment: !isLastButton
                );

                if (token.WaitHandle.WaitOne(settings.ButtonDelay))
                    return;
            }

            if (token.IsCancellationRequested)
                return;

            FinishSequence();

            // Wait before starting the next repetition.
            if (run < settings.RepeatCount - 1)
            {
                if (token.WaitHandle.WaitOne(settings.RepeatDelay))
                    return;
            }
        }

        /*

        void FindCoordinates()
        {
            while (!token.IsCancellationRequested)
            {
                Point position = Cursor.Position;

                Console.Write(
                    $"\rX: {position.X,5} Y: {position.Y,5}"
                );

                Thread.Sleep(50);
            }
        }

        */

        static Bitmap CaptureRegion(int x, int y, int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height);

            using Graphics graphics = Graphics.FromImage(bitmap);

            graphics.CopyFromScreen(
                x, y, 0, 0,
                new Size(width, height)
            );

            return bitmap;
        }

        static Bitmap Upscale(Bitmap original, int scale = 4)
        {
            Bitmap resized = new Bitmap(
                original.Width * scale,
                original.Height * scale
            );

            using Graphics graphics = Graphics.FromImage(resized);

            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            graphics.DrawImage(
                original,
                0, 0,
                resized.Width,
                resized.Height
            );

            return resized;
        }

        double GetProgress()
        {
            progressGraphics.CopyFromScreen(
                1656, 558,
                0, 0,
                progressBitmap.Size
            );

            int filledPixels = 0;

            for (int x = 0; x < progressBitmap.Width; x++)
            {
                if (progressBitmap.GetPixel(x, 0).R > settings.RedThreshold)
                    filledPixels++;
            }

            return filledPixels * 100.0 / progressBitmap.Width;
        }

        List<double> GetPercentages()
        {

            List<double> percentages = new();

            Rectangle[] regions =
            {
                new Rectangle(1720, 465, 50, 30),
                new Rectangle(1900, 465, 50, 30),
                new Rectangle(2085, 465, 50, 30)
            };

            //int i = 0;

            foreach (Rectangle r in regions)
            {
                using Bitmap capture = CaptureRegion(r.X, r.Y, r.Width, r.Height);

                using Bitmap resized = Upscale(capture, settings.OcrScale);

                using MemoryStream stream = new();

                resized.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                using Pix image = Pix.LoadFromMemory(stream.ToArray());

                using Page page = engine.Process(image, PageSegMode.SingleWord);

                string text = page.GetText().Trim();

                //capture.Save($"Perc{i + 1}.png");
                //resized.Save($"Perc{i + 1}_Upscaled.png");
                //i++;

                Console.WriteLine($"Detected: {text} | Confidence: {page.GetMeanConfidence():P1}");

                if (double.TryParse(text.Replace("%", ""), out double value) && value >= 0 && value <= 100)
                {
                    percentages.Add(value + (percentages.Count > 0 ? percentages[^1] : 0));
                }

            }
            return percentages;

        }

        void MousePulse(int duration)
        {
            if (token.IsCancellationRequested)
                return;

            sim.Mouse.LeftButtonDown();

            try
            {
                token.WaitHandle.WaitOne(duration);
            }
            finally
            {
                sim.Mouse.LeftButtonUp();
            }
        }

        void HoldUntil(Point button, double target, int buttonIndex, bool fineAdjustment = true)
        {

            double adjustedTarget = fineAdjustment
                ? Math.Clamp(target + settings.Offset, 0, 100)
                : target;

            if (token.IsCancellationRequested)
                return;

            Cursor.Position = button;

            Thread.Sleep(settings.CursorDelay);

            double progress = GetProgress();

            if (progress >= adjustedTarget - settings.Tolerance)
                return;

            var timer = Stopwatch.StartNew();

            // Stage 1: Coarse adjustment
            double coarseTarget = fineAdjustment ? adjustedTarget - settings.FineThreshold : adjustedTarget;

            if (progress < coarseTarget)
            {
                if (fineAdjustment)
                {
                    HoldWithRetry(coarseTarget);
                }
                else
                {
                    // Keep your existing final button hold logic.
                    sim.Mouse.LeftButtonDown();

                    try
                    {
                        while (!token.IsCancellationRequested)
                        {
                            progress = GetProgress();

                            if (progress >= coarseTarget)
                                break;

                            if (timer.ElapsedMilliseconds >= settings.Timeout)
                                throw new TimeoutException("Hold timed out.");

                            Thread.Sleep(settings.PollingDelay);
                        }

                        if (!token.IsCancellationRequested)
                            token.WaitHandle.WaitOne(settings.FinalHoldDelay);
                    }
                    finally
                    {
                        sim.Mouse.LeftButtonUp();
                    }
                }
            }

            // Allow the progress bar to settle.
            Thread.Sleep(settings.PulseDelay);

            // Stage 2: Fine adjustment
            if (fineAdjustment)
            {

                while (!token.IsCancellationRequested)
                {
                    progress = GetProgress();

                    double remaining = adjustedTarget - progress;

                    if (remaining <= settings.Tolerance)
                        break;

                    if (timer.ElapsedMilliseconds >= 15000)
                        throw new TimeoutException("Adjustment timed out.");

                    int duration = remaining switch
                    {
                        > 5.0 => settings.LargePulse,
                        > 2.0 => settings.MediumPulse,
                        > 1.0 => settings.SmallPulse,
                        _ => settings.MinimumPulse
                    };

                    MousePulse(duration);

                    // Wait for the progress and acceleration to settle.
                    Thread.Sleep(settings.PulseDelay);
                }
            }

            double finalProgress = GetProgress();

            results.Report(
                new AutomationResult(
                    buttonIndex,
                    target,
                    finalProgress,
                    finalProgress - target,
                    settings.Tolerance,
                    fineAdjustment
                    )
                );
        }

        void FinishSequence()
        {
            if (token.IsCancellationRequested)
                return;

            // Wait for the final hold to complete.
            if (token.WaitHandle.WaitOne(200))
                return;

            // Click the first button.
            Cursor.Position = new Point(2000, 650);

            if (token.WaitHandle.WaitOne(50))
                return;

            sim.Mouse.LeftButtonClick();

            // Wait for the interface to update.
            if (token.WaitHandle.WaitOne(1500))
                return;

            // Scroll down.
            sim.Mouse.VerticalScroll(-6);

            // Wait for scrolling to finish.
            if (token.WaitHandle.WaitOne(300))
                return;

            // Click the second button.
            Cursor.Position = new Point(2000, 900);

            if (token.WaitHandle.WaitOne(50))
                return;

            sim.Mouse.LeftButtonClick();
        }

        void HoldWithRetry(double target)
        {
            var timer = Stopwatch.StartNew();
            var stallTimer = Stopwatch.StartNew();

            double lastProgress = GetProgress();
            int retries = 0;

            if (lastProgress >= target)
                return;

            token.ThrowIfCancellationRequested();

            try
            {
                sim.Mouse.LeftButtonDown();

                while (!token.IsCancellationRequested)
                {
                    double progress = GetProgress();

                    if (progress >= target)
                        return;

                    if (timer.ElapsedMilliseconds >= settings.Timeout)
                        throw new TimeoutException("Hold timed out.");

                    // Check whether progress is increasing.
                    if (progress > lastProgress)
                    {
                        lastProgress = progress;
                        stallTimer.Restart();
                    }

                    // Retry if the progress bar stops moving.
                    if (stallTimer.ElapsedMilliseconds >= settings.StallTimeout)
                    {
                        sim.Mouse.LeftButtonUp();

                        if (retries >= settings.MaxMouseRetries)
                            throw new InvalidOperationException(
                                "Progress stalled after multiple mouse presses."
                            );

                        retries++;

                        Debug.WriteLine($"Retrying mouse press: {retries}");

                        if (token.WaitHandle.WaitOne(settings.MouseRetryDelay))
                            return;

                        lastProgress = GetProgress();

                        if (lastProgress >= target)
                            return;

                        sim.Mouse.LeftButtonDown();

                        stallTimer.Restart();
                    }

                    Thread.Sleep(settings.PollingDelay);
                }
            }
            finally
            {
                sim.Mouse.LeftButtonUp();
            }
        }

    }
}