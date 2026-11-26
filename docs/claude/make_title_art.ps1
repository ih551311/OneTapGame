# 타이틀 배경(Title_Background.png)과 로고(Title_Logo.png)를 그린다 (2026-11-27 사용자 요청: 메인화면 배경 교체, 이름 ReChroma. 같은 날 한 번 다시 그림).
# 사용: powershell -File docs\claude\make_title_art.ps1 -OutDir Assets\UI   (이 파일은 BOM 있는 UTF-8이어야 한글 주석이 안 깨진다)
# 배경: 버튼(나무)·액자(금색)와 어울리는 미술관 벽. 짙은 청록 벽, 위에서 떨어지는 따뜻한 조명, 아래쪽 나무 징두리 벽, 옅은 물감 얼룩.
# 로고: 따뜻한 크림색 Cooper Black 글자 + 갈색 테두리, 아래에 물감 방울 9개.
param([string]$OutDir = "Assets\UI")

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public static class TitleArt
{
    static Random rnd = new Random(1127);
    static double R() { return rnd.NextDouble(); }

    // 가장자리가 부드러운 물감 얼룩: 크기가 다른 타원을 겹치고 겹칠수록 진해진다
    static void Blob(Graphics g, float cx, float cy, float r, Color c, int alpha)
    {
        for (int i = 0; i < 22; i++)
        {
            double a = R() * Math.PI * 2;
            float d = (float)(R() * r * 0.45);
            float rr = (float)(r * (0.35 + R() * 0.45));
            using (var br = new SolidBrush(Color.FromArgb(alpha / 4, c)))
                g.FillEllipse(br, cx + (float)Math.Cos(a) * d - rr, cy + (float)Math.Sin(a) * d - rr * 0.85f, rr * 2, rr * 1.7f);
        }
        for (int i = 0; i < 26; i++)
        {
            double a = R() * Math.PI * 2;
            double dist = r * (0.9 + R() * 1.3);
            float s = (float)(2 + Math.Pow(R(), 2) * 10);
            using (var br = new SolidBrush(Color.FromArgb(alpha, c)))
                g.FillEllipse(br, cx + (float)(Math.Cos(a) * dist), cy + (float)(Math.Sin(a) * dist), s, s);
        }
    }

    public static void Background(string file)
    {
        int W = 1920, H = 1080;
        int wall = 770; // 벽과 징두리(나무) 경계
        using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // 벽: 짙은 청록
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, wall), Color.FromArgb(40, 66, 70), Color.FromArgb(22, 38, 42), 90f))
                g.FillRectangle(br, 0, 0, W, wall);
            // 벽 잡티 (회벽 질감)
            for (int i = 0; i < 26000; i++)
            {
                int a = (int)(R() * 16);
                using (var br = new SolidBrush(Color.FromArgb(a, R() < 0.5 ? 255 : 0, R() < 0.5 ? 255 : 0, 255)))
                    g.FillRectangle(br, (float)(R() * W), (float)(R() * wall), 2f, 2f);
            }
            // 위쪽 몰딩에서 흘러내린 물감 (가장자리에만, 가운데는 비운다)
            Color[] dc = { Color.FromArgb(200, 76, 64), Color.FromArgb(222, 140, 56), Color.FromArgb(226, 190, 70), Color.FromArgb(70, 150, 110), Color.FromArgb(80, 120, 200), Color.FromArgb(150, 96, 190), Color.FromArgb(222, 100, 160) };
            float[] dxs = { 40, 96, 150, 215, 290, 1620, 1690, 1745, 1810, 1872 };
            for (int i = 0; i < dxs.Length; i++)
            {
                float w = 16 + (float)R() * 14, len = 90 + (float)R() * (i % 5 == 2 ? 360 : 230);
                if (dxs[i] < 400 && len > 210) len = 210; // 프로필 액자와 겹치지 않게
                Color c = dc[(i * 3 + 1) % dc.Length];
                using (var br = new SolidBrush(Color.FromArgb(235, c)))
                {
                    g.FillRectangle(br, dxs[i], 30, w, len);
                    g.FillEllipse(br, dxs[i] - 2, 30 + len - w * 0.6f, w + 4, w * 1.5f);
                    g.FillEllipse(br, dxs[i] - 6, 24, w + 12, 16);
                }
                using (var br = new SolidBrush(Color.FromArgb(70, 255, 255, 255)))
                    g.FillRectangle(br, dxs[i] + w * 0.2f, 40, w * 0.18f, len - 16);
            }            // 몰딩(위쪽 걸개 레일)
            using (var br = new SolidBrush(Color.FromArgb(34, 24, 20)))
                g.FillRectangle(br, 0, 0, W, 30);
            using (var br = new SolidBrush(Color.FromArgb(96, 70, 48)))
                g.FillRectangle(br, 0, 30, W, 5);

            // 징두리 나무 벽: 가로 널빤지
            using (var br = new LinearGradientBrush(new Rectangle(0, wall, W, H - wall), Color.FromArgb(86, 56, 36), Color.FromArgb(40, 26, 18), 90f))
                g.FillRectangle(br, 0, wall, W, H - wall);
            for (int y = wall + 14; y < H; y += 58)
            {
                using (var pen = new Pen(Color.FromArgb(120, 20, 12, 8), 2f)) g.DrawLine(pen, 0, y, W, y);
                // 나뭇결
                for (int k = 0; k < 40; k++)
                {
                    float gy = y + 6 + (float)(R() * 40), gx = (float)(R() * W), len = (float)(80 + R() * 380);
                    using (var pen = new Pen(Color.FromArgb(28, 0, 0, 0), 1.2f)) g.DrawLine(pen, gx, gy, gx + len, gy + (float)(R() * 2 - 1));
                }
            }
            // 걸레받이 턱
            using (var br = new SolidBrush(Color.FromArgb(150, 108, 74)))
                g.FillRectangle(br, 0, wall - 6, W, 8);
            using (var br = new LinearGradientBrush(new Rectangle(0, wall + 2, W, 40), Color.FromArgb(120, 0, 0, 0), Color.FromArgb(0, 0, 0, 0), 90f))
                g.FillRectangle(br, 0, wall + 2, W, 40);

            // 위에서 떨어지는 따뜻한 조명 (원뿔 두 개 + 중앙 빛무리)
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(W / 2f - 700, 120, 1400, 760);
                using (var pb = new PathGradientBrush(path))
                {
                    pb.CenterColor = Color.FromArgb(62, 255, 214, 150);
                    pb.SurroundColors = new Color[] { Color.FromArgb(0, 255, 214, 150) };
                    g.FillPath(pb, path);
                }
            }
            // 조명 기구
            using (var br = new SolidBrush(Color.FromArgb(24, 18, 14)))
                g.FillRectangle(br, W / 2f - 70, 28, 140, 16);
            using (var br = new SolidBrush(Color.FromArgb(255, 238, 190)))
                g.FillEllipse(br, W / 2f - 44, 36, 88, 10);

            // 가장자리 어둡게
            using (var path = new GraphicsPath())
            {
                path.AddRectangle(new Rectangle(-W / 3, -H / 3, W * 5 / 3, H * 5 / 3));
                using (var pb = new PathGradientBrush(path))
                {
                    pb.CenterColor = Color.FromArgb(0, 0, 0, 0);
                    pb.SurroundColors = new Color[] { Color.FromArgb(150, 0, 0, 0) };
                    pb.FocusScales = new PointF(0.60f, 0.60f);
                    g.FillPath(pb, path);
                }
            }
            bmp.Save(file, ImageFormat.Png);
        }
    }

    public static void Logo(string file)
    {
        int W = 1200, H = 360;
        string top = "ReChroma";
        Color[] dabs = {
            Color.FromArgb(239, 68, 68), Color.FromArgb(249, 115, 22), Color.FromArgb(250, 204, 21),
            Color.FromArgb(34, 197, 94), Color.FromArgb(59, 130, 246), Color.FromArgb(168, 85, 247),
            Color.FromArgb(247, 85, 166), Color.FromArgb(245, 245, 240), Color.FromArgb(30, 30, 34)
        };
        using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp))
        using (var big = new Font("Cooper Black", 220f, FontStyle.Regular, GraphicsUnit.Pixel))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var fmt = StringFormat.GenericTypographic;
            SizeF sz = g.MeasureString(top, big, 3000, fmt);
            float x = (W - sz.Width) / 2f, y = 14f;
            using (var gp = new GraphicsPath())
            {
                gp.AddString(top, big.FontFamily, (int)FontStyle.Regular, 220f, new PointF(x, y), fmt);
                // 그림자
                using (var m = new System.Drawing.Drawing2D.Matrix())
                {
                    m.Translate(0, 10);
                    var sp = (GraphicsPath)gp.Clone(); sp.Transform(m);
                    using (var pen = new Pen(Color.FromArgb(150, 0, 0, 0), 22f) { LineJoin = LineJoin.Round }) g.DrawPath(pen, sp);
                }
                // 갈색 테두리
                using (var pen = new Pen(Color.FromArgb(58, 36, 22), 20f) { LineJoin = LineJoin.Round }) g.DrawPath(pen, gp);
                // 크림색 속 + 위에서 아래로 살짝 어두워지는 칠
                RectangleF rc = gp.GetBounds();
                using (var br = new LinearGradientBrush(rc, Color.FromArgb(255, 248, 226), Color.FromArgb(232, 206, 160), 90f))
                    g.FillPath(br, gp);
                // 윤곽 안쪽 가는 선
                using (var pen = new Pen(Color.FromArgb(120, 150, 100, 60), 3f) { LineJoin = LineJoin.Round }) g.DrawPath(pen, gp);
            }
            // 아래 물감 방울 9개
            float dw = 34f, gap = 22f, total = dabs.Length * dw + (dabs.Length - 1) * gap, dx = (W - total) / 2f, dy = H - 70f;
            for (int i = 0; i < dabs.Length; i++)
            {
                float cx = dx + i * (dw + gap);
                using (var br = new SolidBrush(Color.FromArgb(58, 36, 22))) g.FillEllipse(br, cx - 4, dy - 4, dw + 8, dw + 8);
                using (var br = new SolidBrush(dabs[i])) g.FillEllipse(br, cx, dy, dw, dw);
                using (var br = new SolidBrush(Color.FromArgb(110, 255, 255, 255))) g.FillEllipse(br, cx + 6, dy + 5, 10, 8);
            }
            bmp.Save(file, ImageFormat.Png);
        }
    }
}
"@

$out = Resolve-Path $OutDir
[TitleArt]::Background((Join-Path $out "Title_Background.png"))
[TitleArt]::Logo((Join-Path $out "Title_Logo.png"))
"done"
