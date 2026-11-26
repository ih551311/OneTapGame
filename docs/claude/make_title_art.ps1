# 타이틀 배경(Title_Background.png)과 로고(Title_Logo.png)를 그린다 (2026-11-27 사용자 요청: 메인화면 배경 교체, 이름 ReChroma).
# 사용: powershell -File docs\claude\make_title_art.ps1 -OutDir Assets\UI
# 배경: 어두운 캔버스 천 위에 마른 붓 자국. 왼쪽은 색이 빠진 회색, 오른쪽으로 갈수록 물감 색이 돌아온다.
# 로고: ReChroma 글자 하나하나를 물감 색으로, 살짝 기울이고 어긋나게.
param([string]$OutDir = "Assets\UI")

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public static class TitleArt
{
    static Random rnd = new Random(20261127);

    static double R() { return rnd.NextDouble(); }

    // 마른 붓 자국 하나: 점 4개로 이은 곡선을 따라, 가는 털(선)을 폭 전체에 깐다
    static void Stroke(Graphics g, PointF[] p, float width, Color color, float dryness)
    {
        int steps = 160;
        int bristles = (int)(width / 2.2f);
        for (int b = 0; b < bristles; b++)
        {
            float off = ((float)b / (bristles - 1) - 0.5f) * width;
            // 털마다 시작·끝이 달라서 끝이 갈라져 보인다
            double s0 = R() * 0.04 * (1 + dryness * 4);
            double s1 = 1.0 - R() * 0.10 * (1 + dryness * 6) - (R() < dryness ? R() * 0.35 : 0);
            float shade = (float)(0.80 + R() * 0.38);
            int a = (int)(255 * (0.55 + R() * 0.45));
            if (R() < dryness * 0.35) a = (int)(a * 0.25); // 군데군데 비어 보이는 털
            Color c = Color.FromArgb(a,
                (int)Math.Min(255, color.R * shade), (int)Math.Min(255, color.G * shade), (int)Math.Min(255, color.B * shade));
            using (var pen = new Pen(c, 2.6f + (float)R() * 1.6f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                PointF prev = new PointF();
                bool have = false;
                for (int i = 0; i <= steps; i++)
                {
                    double t = (double)i / steps;
                    if (t < s0 || t > s1) { have = false; continue; }
                    PointF pt = Bez(p, (float)t);
                    PointF d = Bez(p, (float)Math.Min(1.0, t + 0.01));
                    PointF d0 = Bez(p, (float)Math.Max(0.0, t - 0.01));
                    float dx = d.X - d0.X, dy = d.Y - d0.Y;
                    float len = (float)Math.Sqrt(dx * dx + dy * dy); if (len < 0.001f) len = 1f;
                    // 끝으로 갈수록 폭이 살짝 줄고, 털이 조금씩 흔들린다
                    float taper = 1f - 0.25f * (float)t;
                    float wob = (float)Math.Sin(t * 14 + b * 0.7) * 1.8f;
                    PointF q = new PointF(pt.X + (-dy / len) * (off * taper + wob), pt.Y + (dx / len) * (off * taper + wob));
                    if (have) g.DrawLine(pen, prev, q);
                    prev = q; have = true;
                }
            }
        }
    }

    static PointF Bez(PointF[] p, float t)
    {
        float u = 1 - t;
        float x = u*u*u*p[0].X + 3*u*u*t*p[1].X + 3*u*t*t*p[2].X + t*t*t*p[3].X;
        float y = u*u*u*p[0].Y + 3*u*u*t*p[1].Y + 3*u*t*t*p[2].Y + t*t*t*p[3].Y;
        return new PointF(x, y);
    }

    static void Splatter(Graphics g, float cx, float cy, float spread, Color c, int n)
    {
        for (int i = 0; i < n; i++)
        {
            double ang = R() * Math.PI * 2;
            double dist = Math.Pow(R(), 1.8) * spread;
            float r = (float)(1.5 + Math.Pow(R(), 3) * 9);
            using (var br = new SolidBrush(Color.FromArgb((int)(120 + R() * 120), c)))
                g.FillEllipse(br, (float)(cx + Math.Cos(ang) * dist), (float)(cy + Math.Sin(ang) * dist), r, r);
        }
    }

    public static void Background(string file)
    {
        int W = 1920, H = 1080;
        using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // 바탕: 어두운 푸른 숯색 + 위쪽 가운데가 살짝 밝다
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(34, 33, 42), Color.FromArgb(18, 17, 24), 90f))
                g.FillRectangle(br, 0, 0, W, H);
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(W * 0.2f, -H * 0.25f, W * 0.6f, H * 0.9f);
                using (var pb = new PathGradientBrush(path))
                {
                    pb.CenterColor = Color.FromArgb(46, 70, 66, 86);
                    pb.SurroundColors = new Color[] { Color.FromArgb(0, 70, 66, 86) };
                    g.FillPath(pb, path);
                }
            }

            // 왼쪽: 색이 빠진 회색 붓 자국
            Stroke(g, new PointF[]{ new PointF(-120, 170), new PointF(260, 60), new PointF(520, 330), new PointF(860, 210) }, 150, Color.FromArgb(214, 212, 206), 0.35f);
            Stroke(g, new PointF[]{ new PointF(-150, 470), new PointF(190, 380), new PointF(300, 640), new PointF(640, 560) }, 120, Color.FromArgb(118, 117, 124), 0.5f);
            Stroke(g, new PointF[]{ new PointF(-100, 850), new PointF(260, 760), new PointF(420, 960), new PointF(800, 900) }, 170, Color.FromArgb(70, 69, 78), 0.45f);
            Stroke(g, new PointF[]{ new PointF(-140, 1010), new PointF(150, 940), new PointF(330, 1090), new PointF(620, 1040) }, 90, Color.FromArgb(180, 178, 172), 0.6f);

            // 오른쪽: 물감 색이 돌아온다
            // 간격과 기울기를 일부러 들쭉날쭉하게, 서로 살짝 겹치게
            Stroke(g, new PointF[]{ new PointF(2040, 90), new PointF(1730, 20), new PointF(1500, 330), new PointF(1150, 190) }, 170, Color.FromArgb(239, 68, 68), 0.35f);
            Stroke(g, new PointF[]{ new PointF(2060, 380), new PointF(1800, 240), new PointF(1620, 520), new PointF(1330, 470) }, 120, Color.FromArgb(249, 115, 22), 0.4f);
            Stroke(g, new PointF[]{ new PointF(2040, 470), new PointF(1850, 520), new PointF(1700, 700), new PointF(1450, 560) }, 105, Color.FromArgb(250, 204, 21), 0.5f);
            Stroke(g, new PointF[]{ new PointF(2050, 760), new PointF(1760, 620), new PointF(1560, 880), new PointF(1290, 820) }, 150, Color.FromArgb(34, 197, 94), 0.4f);
            Stroke(g, new PointF[]{ new PointF(2060, 930), new PointF(1840, 880), new PointF(1560, 1040), new PointF(1330, 990) }, 120, Color.FromArgb(59, 130, 246), 0.45f);
            Stroke(g, new PointF[]{ new PointF(2040, 1060), new PointF(1900, 940), new PointF(1760, 1120), new PointF(1560, 1080) }, 85, Color.FromArgb(247, 85, 166), 0.55f);

            // 튄 물감 방울
            Splatter(g, 1560, 330, 330, Color.FromArgb(247, 85, 166), 46);
            Splatter(g, 1500, 760, 360, Color.FromArgb(250, 204, 21), 36);
            Splatter(g, 300, 330, 300, Color.FromArgb(214, 212, 206), 36);
            Splatter(g, 380, 800, 300, Color.FromArgb(118, 117, 124), 30);

            // 캔버스 천 결: 가는 가로·세로 줄과 잡티
            using (var pen = new Pen(Color.FromArgb(5, 255, 255, 255), 1f))
            {
                for (int y = 0; y < H; y += 4) g.DrawLine(pen, 0, y, W, y);
                for (int x = 0; x < W; x += 4) g.DrawLine(pen, x, 0, x, H);
            }

            // 가운데(메뉴 자리)를 어둡게 눌러 글자가 또렷하게
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(W * 0.30f, H * 0.08f, W * 0.40f, H * 0.92f);
                using (var pb = new PathGradientBrush(path))
                {
                    pb.CenterColor = Color.FromArgb(205, 16, 15, 22);
                    pb.SurroundColors = new Color[] { Color.FromArgb(0, 16, 15, 22) };
                    g.FillPath(pb, path);
                }
            }
            // 가장자리 어둡게
            using (var path = new GraphicsPath())
            {
                path.AddRectangle(new Rectangle(-W / 3, -H / 3, W * 5 / 3, H * 5 / 3));
                using (var pb = new PathGradientBrush(path))
                {
                    pb.CenterColor = Color.FromArgb(0, 0, 0, 0);
                    pb.SurroundColors = new Color[] { Color.FromArgb(110, 0, 0, 0) };
                    pb.FocusScales = new PointF(0.62f, 0.62f);
                    g.FillPath(pb, path);
                }
            }
            bmp.Save(file, ImageFormat.Png);
        }
    }

    public static void Logo(string path)
    {
        int W = 1200, H = 360;
        string word = "ReChroma";
        Color[] cols = {
            Color.FromArgb(239, 68, 68), Color.FromArgb(249, 115, 22), Color.FromArgb(250, 204, 21), Color.FromArgb(34, 197, 94),
            Color.FromArgb(59, 130, 246), Color.FromArgb(168, 85, 247), Color.FromArgb(247, 85, 166), Color.FromArgb(245, 245, 240)
        };
        float[] tilt = { -4, 3, -2, 4, -3, 2, -4, 3 };
        float[] drop = { 6, -8, 4, -6, 8, -4, 5, -7 };
        using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp))
        using (var font = new Font("Arial Rounded MT Bold", 230f, FontStyle.Regular, GraphicsUnit.Pixel))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var fmt = StringFormat.GenericTypographic;
            // 글자 폭을 재서 가운데 맞춤
            float[] w = new float[word.Length]; float total = 0;
            for (int i = 0; i < word.Length; i++) { w[i] = g.MeasureString(word[i].ToString(), font, 2000, fmt).Width + 2; total += w[i]; }
            float x = (W - total) / 2f;
            for (int i = 0; i < word.Length; i++)
            {
                var st = g.Save();
                g.TranslateTransform(x + w[i] / 2, H / 2f + drop[i]);
                g.RotateTransform(tilt[i]);
                using (var gp = new GraphicsPath())
                {
                    gp.AddString(word[i].ToString(), font.FontFamily, (int)FontStyle.Regular, 230f, new PointF(-w[i] / 2, -130f), fmt);
                    using (var sh = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                    using (var m = new System.Drawing.Drawing2D.Matrix())
                    {
                        m.Translate(7, 9);
                        var sp = (GraphicsPath)gp.Clone(); sp.Transform(m);
                        g.FillPath(sh, sp);
                    }
                    using (var pen = new Pen(Color.FromArgb(28, 22, 30), 16f) { LineJoin = LineJoin.Round })
                        g.DrawPath(pen, gp);
                    using (var br = new SolidBrush(cols[i]))
                        g.FillPath(br, gp);
                    // 위쪽 윤기
                    using (var hl = new Pen(Color.FromArgb(70, 255, 255, 255), 5f) { LineJoin = LineJoin.Round })
                    {
                        g.SetClip(gp);
                        g.TranslateTransform(-3, -4);
                        g.DrawPath(hl, gp);
                        g.ResetClip();
                    }
                }
                g.Restore(st);
                x += w[i] - 6; // 글자끼리 살짝 겹치게
            }
            bmp.Save(path, ImageFormat.Png);
        }
    }
}
"@

$out = Resolve-Path $OutDir
[TitleArt]::Background((Join-Path $out "Title_Background.png"))
[TitleArt]::Logo((Join-Path $out "Title_Logo.png"))
"done"
