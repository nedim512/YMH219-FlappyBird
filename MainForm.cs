using System.Drawing.Drawing2D;
using System.Diagnostics;

namespace FlappyBird;

internal sealed class MainForm : Form
{
    private readonly Flight flight = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private bool spaceHeld;

    public MainForm()
    {
        Text = "Rüzgâr Postası";
        ClientSize = new Size(920, 575);
        MinimumSize = new Size(580, 400);
        DoubleBuffered = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(13, 32, 48);
        var restart = new Button
        {
            Text = "Yeni oyun", Dock = DockStyle.Bottom, Height = 47, TabStop = false,
            BackColor = Color.FromArgb(255, 204, 123), FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        restart.Click += (_, _) => StartFlight();
        Controls.Add(restart);
        timer.Tick += (_, _) =>
        {
            float elapsed = Math.Min(0.045f, (float)clock.Elapsed.TotalSeconds);
            clock.Restart();
            flight.Tick(elapsed);
            if (flight.Running || flight.Over) Invalidate();
        };
        Deactivate += (_, _) => spaceHeld = false;
        Resize += (_, _) => Invalidate();
        timer.Start();
    }

    private void StartFlight()
    {
        ActiveControl = null;
        flight.Reset();
        flight.Flap();
        Invalidate();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.R)
        {
            StartFlight();
            return true;
        }
        if (keyData != Keys.Space) return base.ProcessCmdKey(ref msg, keyData);
        if (!spaceHeld) flight.Flap();
        spaceHeld = true;
        Invalidate();
        return true;
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space) spaceHeld = false;
        base.OnKeyUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        const int sceneHeight = 460;
        float scale = Math.Min(ClientSize.Width / 800f, (ClientSize.Height - 47) / 460f);
        if (scale <= 0) return;
        g.TranslateTransform((ClientSize.Width - 800 * scale) / 2, (ClientSize.Height - 47 - sceneHeight * scale) / 2);
        g.ScaleTransform(scale, scale);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.SetClip(new Rectangle(0, 0, 800, sceneHeight));
        using var sky = new LinearGradientBrush(new Rectangle(0, 0, 800, sceneHeight),
            Color.FromArgb(16, 50, 77), Color.FromArgb(132, 107, 144), 90f);
        using var sun = new SolidBrush(Color.FromArgb(255, 208, 132));
        using var hill = new SolidBrush(Color.FromArgb(42, 64, 88));
        using var ground = new SolidBrush(Color.FromArgb(22, 40, 57));
        using var gateBrush = new SolidBrush(Color.FromArgb(39, 112, 123));
        using var trim = new SolidBrush(Color.FromArgb(110, 204, 184));
        using var white = new SolidBrush(Color.FromArgb(255, 244, 218));
        g.FillRectangle(sky, 0, 0, 800, sceneHeight);
        g.FillEllipse(sun, 610, 70, 105, 105);
        g.FillPolygon(hill, [new Point(0, 410), new(0, 332), new(145, 225), new(300, 353),
            new(435, 253), new(580, 365), new(717, 282), new(800, 342), new(800, 430)]);
        foreach (var gate in flight.Gates)
        {
            var top = gate.Center - Flight.HalfGap;
            var bottom = gate.Center + Flight.HalfGap;
            g.FillRectangle(gateBrush, gate.X, 0, Flight.GateWidth, top);
            g.FillRectangle(gateBrush, gate.X, bottom, Flight.GateWidth, Flight.Ground - bottom);
            g.FillRectangle(trim, gate.X, top - 6, Flight.GateWidth, 6);
            g.FillRectangle(trim, gate.X, bottom, Flight.GateWidth, 6);
        }

        float y = flight.Running || flight.Over ? flight.Y : 210;
        g.FillEllipse(sun, Flight.BirdX - 15, y - 13, 30, 26);
        g.FillEllipse(white, Flight.BirdX - 16, y - 4, 17, 10);
        g.FillEllipse(ground, Flight.BirdX + 6, y - 7, 4, 4);
        g.FillPolygon(trim, [new PointF(156, y - 1), new(164, y + 2), new(156, y + 4)]);
        g.FillRectangle(ground, 0, Flight.Ground, 800, sceneHeight - Flight.Ground);
        using var large = new Font("Segoe UI", 27, FontStyle.Bold, GraphicsUnit.Pixel);
        using var small = new Font("Segoe UI", 16, FontStyle.Regular, GraphicsUnit.Pixel);
        g.DrawString($"Skor   {flight.Score}", large, white, 23, 20);
        g.DrawString("BOŞLUK  Uçuş    R  Yeniden başlat", small, white, 23, 430);
        if (flight.Running) return;
        g.FillRectangle(ground, 247, 161, 320, 115);
        g.DrawString(flight.Over ? "Oyun bitti" : "Rüzgâr Postası", large, white, 272, 181);
        g.DrawString(flight.Over ? "R ile yeniden başlat" : "Başlamak için Boşluk'a bas", small, white, 272, 229);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }
}
