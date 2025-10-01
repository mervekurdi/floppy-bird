namespace FloppyBird;

public partial class Form1 : Form
{
    private RectangleF bird;
    private float birdVelocity;
    private float gravity = 0.5f;
    private float jumpStrength = -8.5f;
    private bool isGameRunning = true;

    private sealed class PipeColumn
    {
        public RectangleF Top;
        public RectangleF Bottom;
        public bool Scored;
    }

    private readonly List<PipeColumn> pipes = new();
    private readonly Random random = new();
    private float pipeSpeed = 3.0f;
    private int pipeWidth = 60;
    private int pipeSpawnIntervalMs = 1300;
    private int gapHeight = 150;
    private int timeSinceLastSpawnMs = 0;
    private int score = 0;

    public Form1()
    {
        InitializeComponent();
        ResetGame();
    }

    private void ResetGame()
    {
        bird = new RectangleF(80, ClientSize.Height / 2f - 15, 30, 30);
        birdVelocity = 0f;
        isGameRunning = true;
        pipes.Clear();
        timeSinceLastSpawnMs = 0;
        score = 0;
        Invalidate();
    }

    private void gameTimer_Tick(object? sender, EventArgs e)
    {
        if (!isGameRunning) return;

        birdVelocity += gravity;
        bird.Y += birdVelocity;

        if (bird.Y < 0)
        {
            bird.Y = 0;
            birdVelocity = 0;
        }

        if (bird.Bottom >= ClientSize.Height)
        {
            bird.Y = ClientSize.Height - bird.Height;
            isGameRunning = false;
        }

        // spawn pipes
        timeSinceLastSpawnMs += 16; // gameTimer interval is 16ms
        if (timeSinceLastSpawnMs >= pipeSpawnIntervalMs)
        {
            timeSinceLastSpawnMs = 0;
            SpawnPipe();
        }

        // move pipes
        for (int i = 0; i < pipes.Count; i++)
        {
            var p = pipes[i];
            p.Top.X -= pipeSpeed;
            p.Bottom.X -= pipeSpeed;
        }

        // remove off-screen pipes
        pipes.RemoveAll(p => p.Top.Right < 0);

        // collisions and scoring
        foreach (var p in pipes)
        {
            if (bird.IntersectsWith(p.Top) || bird.IntersectsWith(p.Bottom))
            {
                isGameRunning = false;
            }

            if (!p.Scored && p.Top.Right < bird.X)
            {
                p.Scored = true;
                score++;
            }
        }

        Invalidate();
    }

    private void Flap()
    {
        if (!isGameRunning)
        {
            ResetGame();
            return;
        }
        birdVelocity = jumpStrength;
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
        {
            Flap();
        }
    }

    private void Form1_MouseDown(object? sender, MouseEventArgs e)
    {
        Flap();
    }

    private void Form1_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var birdBrush = new SolidBrush(Color.Gold);
        using var eyeBrush = new SolidBrush(Color.White);
        using var pupilBrush = new SolidBrush(Color.Black);
        using var groundBrush = new SolidBrush(Color.ForestGreen);
        using var pipeBrush = new SolidBrush(Color.Green);
        using var textBrush = new SolidBrush(Color.White);

        // Draw bird
        g.FillEllipse(birdBrush, bird);
        var eyeRect = new RectangleF(bird.Right - 12, bird.Top + 6, 8, 8);
        g.FillEllipse(eyeBrush, eyeRect);
        var pupilRect = new RectangleF(eyeRect.Left + 3, eyeRect.Top + 3, 3, 3);
        g.FillEllipse(pupilBrush, pupilRect);

        // Draw pipes
        foreach (var p in pipes)
        {
            g.FillRectangle(pipeBrush, p.Top);
            g.FillRectangle(pipeBrush, p.Bottom);
        }

        // Draw ground line
        g.FillRectangle(groundBrush, 0, ClientSize.Height - 20, ClientSize.Width, 20);

        // Score
        g.DrawString($"Score: {score}", Font, textBrush, new PointF(10, 10));

        if (!isGameRunning)
        {
            using var overlay = new SolidBrush(Color.FromArgb(160, Color.Black));
            g.FillRectangle(overlay, ClientRectangle);
            var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Game Over - Click or Press Space to Restart", Font, textBrush, ClientRectangle, format);
        }
    }

    private void SpawnPipe()
    {
        int playHeight = ClientSize.Height - 20; // keep ground area free
        int minGapTop = 40;
        int maxGapTop = Math.Max(minGapTop + 20, playHeight - gapHeight - 40);
        int gapTop = random.Next(minGapTop, maxGapTop);

        float x = ClientSize.Width + pipeWidth; // start slightly off-screen
        var topRect = new RectangleF(x, 0, pipeWidth, gapTop);
        var bottomRect = new RectangleF(x, gapTop + gapHeight, pipeWidth, playHeight - (gapTop + gapHeight));

        pipes.Add(new PipeColumn { Top = topRect, Bottom = bottomRect, Scored = false });
    }
}
