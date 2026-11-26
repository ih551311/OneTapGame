# 게임 아이콘을 그린다 (2026-11-27). 사용: powershell -File docs\claude\make_icon.ps1
#  - Assets\UI\AppIcon.png (256x256)  : 유니티 PlayerSettings의 기본 아이콘
#  - docs\stove\ReChroma.ico          : 스토브 "윈도우 바탕화면 아이콘 (ICO)" (256,128,64,48,32,16px)
#  - docs\stove\1x1_500x500.png       : 스토브 상품 페이지 1:1 이미지
# 모양: 숯색 둥근 사각형 + 회색에서 물감 색으로 바뀌는 고리 (색이 돌아온다는 뜻). 글자 없이 단순하게.
# 이 파일은 BOM 있는 UTF-8이어야 한글 주석이 안 깨진다.
param([string]$Root = ".")

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class IconArt
{
    // size x size 아이콘을 그려서 돌려준다 (큰 그림을 줄이지 않고 크기별로 직접 그려서 작은 크기도 또렷하다)
    public static Bitmap Draw(int size)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            float s = size;
            float r = s * 0.22f;
            using (var path = RoundRect(0, 0, s, s, r))
            {
                using (var br = new LinearGradientBrush(new RectangleF(0, 0, s, s), Color.FromArgb(34, 36, 44), Color.FromArgb(18, 19, 24), 90f))
                    g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(70, 120, 90, 60), Math.Max(1f, s * 0.02f)))
                    g.DrawPath(pen, path);
            }
            // 색이 돌아오는 고리: 한쪽 끝은 회색, 돌면서 물감 색(빨강 → 주황 → 노랑 → 초록 → 파랑 → 보라 → 핑크)이 된다
            Color[] stops = {
                Color.FromArgb(150, 152, 160), Color.FromArgb(239, 68, 68), Color.FromArgb(249, 115, 22), Color.FromArgb(250, 204, 21),
                Color.FromArgb(34, 197, 94), Color.FromArgb(59, 130, 246), Color.FromArgb(168, 85, 247), Color.FromArgb(247, 85, 166)
            };
            float cx = s / 2f, cy = s / 2f, rad = s * 0.28f, th = s * 0.15f;
            float start = 150f, sweep = 290f; // 왼쪽 아래에서 시작해 시계 방향으로 돈다
            int n = 180;
            for (int i = 0; i <= n; i++)
            {
                float u = (float)i / n;
                float pos = u * (stops.Length - 1);
                int k = Math.Min((int)pos, stops.Length - 2);
                float f = pos - k;
                Color c = Color.FromArgb(
                    (int)(stops[k].R + (stops[k + 1].R - stops[k].R) * f),
                    (int)(stops[k].G + (stops[k + 1].G - stops[k].G) * f),
                    (int)(stops[k].B + (stops[k + 1].B - stops[k].B) * f));
                double ang = (start + sweep * u) * Math.PI / 180.0;
                float x = cx + (float)Math.Cos(ang) * rad, y = cy + (float)Math.Sin(ang) * rad;
                using (var br = new SolidBrush(c))
                    g.FillEllipse(br, x - th / 2f, y - th / 2f, th, th);
            }
            // 가운데 작은 점 (고리의 중심)
            using (var br = new SolidBrush(Color.FromArgb(235, 236, 240)))
                g.FillEllipse(br, cx - s * 0.045f, cy - s * 0.045f, s * 0.09f, s * 0.09f);
        }        return bmp;
    }

    static GraphicsPath RoundRect(float x, float y, float w, float h, float r)
    {
        var p = new GraphicsPath();
        p.AddArc(x, y, r * 2, r * 2, 180, 90);
        p.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
        p.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
        p.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void WriteIco(string path, int[] sizes)
    {
        var pngs = new byte[sizes.Length][];
        for (int i = 0; i < sizes.Length; i++)
        {
            using (var bmp = Draw(sizes[i]))
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                pngs[i] = ms.ToArray();
            }
        }
        using (var fs = new FileStream(path, FileMode.Create))
        using (var w = new BinaryWriter(fs))
        {
            w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i])); w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                w.Write((byte)0); w.Write((byte)0); w.Write((short)1); w.Write((short)32);
                w.Write(pngs[i].Length); w.Write(offset);
                offset += pngs[i].Length;
            }
            for (int i = 0; i < sizes.Length; i++) w.Write(pngs[i]);
        }
    }
}
"@

$root = Resolve-Path $Root
New-Item -ItemType Directory -Force (Join-Path $root "docs\stove") | Out-Null
$bmp = [IconArt]::Draw(256); $bmp.Save((Join-Path $root "Assets\UI\AppIcon.png"), [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
$bmp = [IconArt]::Draw(500); $bmp.Save((Join-Path $root "docs\stove\1x1_500x500.png"), [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
[IconArt]::WriteIco((Join-Path $root "docs\stove\ReChroma.ico"), @(256, 128, 64, 48, 32, 16))
"done"
