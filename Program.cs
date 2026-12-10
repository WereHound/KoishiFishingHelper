using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.Run(new MainForm());
    }
}

/*
using System.Drawing.Imaging;

using Tesseract;
using System.Text.RegularExpressions;

using InputSimulatorStandard;
using InputSimulatorStandard.Native;

using System.Drawing.Drawing2D;

using System.Diagnostics;

class Program
{
    static void Main()
    {

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        var sim = new InputSimulator();

        using Bitmap progressBitmap = new Bitmap(552, 1);

        using Graphics progressGraphics = Graphics.FromImage(progressBitmap);

        using var engine = new TesseractEngine(
            "./tessdata",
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

        List<double> targets = GetPercentages();

        for (int i = 0; i < targets.Count; i++)
        {
            if (cts.IsCancellationRequested)
                break;

            HoldUntil(buttons[i], targets[i]);

            Thread.Sleep(200);
        }

        foreach (double target in targets)
        {
            Console.WriteLine($"{target}%");
        }





        void FindCoordinates()
        {
            while (!cts.IsCancellationRequested)
            {
                Point position = Cursor.Position;

                Console.Write(
                    $"\rX: {position.X,5} Y: {position.Y,5}"
                );

                Thread.Sleep(50);
            }
        }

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
                if (progressBitmap.GetPixel(x, 0).R > 150)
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

            int i = 0;

            foreach (Rectangle r in regions)
            {
                using Bitmap capture = CaptureRegion(r.X, r.Y, r.Width, r.Height);

                using Bitmap resized = Upscale(capture, 4);

                using MemoryStream stream = new();

                resized.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                using Pix image = Pix.LoadFromMemory(stream.ToArray());

                using Page page = engine.Process(image, PageSegMode.SingleWord);

                string text = page.GetText().Trim();

                capture.Save($"Perc{i + 1}.png");
                resized.Save($"Perc{i + 1}_Upscaled.png");

                i++;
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
            if (cts.IsCancellationRequested)
                return;

            sim.Mouse.LeftButtonDown();

            try
            {
                cts.Token.WaitHandle.WaitOne(duration);
            }
            finally
            {
                sim.Mouse.LeftButtonUp();
            }
        }

        void HoldUntil(Point button, double target)
        {
            if (cts.IsCancellationRequested)
                return;

            const double compensation = 0;
            const double fineThreshold = 5.0;
            const double tolerance = 0.3;

            Cursor.Position = button;

            Thread.Sleep(50);

            double progress = GetProgress();

            if (progress >= target - tolerance)
                return;

            var timer = Stopwatch.StartNew();

            // Stage 1: Coarse adjustment
            double coarseTarget =
                target - fineThreshold - compensation;

            if (progress < coarseTarget)
            {
                sim.Mouse.LeftButtonDown();

                try
                {
                    while (!cts.IsCancellationRequested)
                    {
                        progress = GetProgress();

                        if (progress >= coarseTarget)
                            break;

                        if (timer.ElapsedMilliseconds >= 15000)
                            throw new TimeoutException("Hold timed out.");

                        Thread.Sleep(1);
                    }
                }
                finally
                {
                    sim.Mouse.LeftButtonUp();
                }
            }

            // Allow the progress bar to settle.
            Thread.Sleep(100);

            // Stage 2: Fine adjustment
            while (!cts.IsCancellationRequested)
            {
                progress = GetProgress();

                double remaining = target - progress;

                if (remaining <= tolerance)
                    break;

                if (timer.ElapsedMilliseconds >= 15000)
                    throw new TimeoutException("Adjustment timed out.");

                int duration = remaining switch
                {
                    > 5.0 => 500,
                    > 2.5 => 400,
                    > 1.25 => 300,
                    _ => 150
                };

                MousePulse(duration);

                // Wait for the progress and acceleration to settle.
                Thread.Sleep(100);
            }

            double finalProgress = GetProgress();

            Console.WriteLine(
                $"Target: {target:F2}% | " +
                $"Final: {finalProgress:F2}% | " +
                $"Error: {finalProgress + 0.22 - target:F2}%"
            );
        }

    }
}
*/
