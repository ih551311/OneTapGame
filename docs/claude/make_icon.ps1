# 게임 아이콘을 그린다 (2026-11-27). 사용: powershell -File docs\claude\make_icon.ps1
#  - Assets\UI\AppIcon.png (256x256)  : 유니티 PlayerSettings의 기본 아이콘
#  - docs\stove\ReChroma.ico          : 스토브 "윈도우 바탕화면 아이콘 (ICO)" (256,128,64,48,32,16px)
#  - docs\stove\1x1_500x500.png       : 스토브 상품 페이지 1:1 이미지
# 모양: 숯색 둥근 사각형 + 금색 액자 (안은 회색에서 물감 색으로 바뀌는 그림). 글자 없이 단순하게.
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
            // 금색 액자 + 안쪽 그림: 왼쪽 아래는 색이 빠진 회색, 물결 모양 경계 너머 오른쪽 위는 물감 색이 돌아온 모습
            float m = s * 0.15f, fw = s * 0.70f, thick = s * 0.075f;
            RectangleF outer = new RectangleF(m, m, fw, fw);
            using (var br = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                g.FillRectangle(br, outer.X + s * 0.012f, outer.Y + s * 0.02f, outer.Width, outer.Height);
            using (var br = new LinearGradientBrush(outer, Color.FromArgb(240, 200, 100), Color.FromArgb(150, 100, 34), 45f))
                g.FillRectangle(br, outer);
            RectangleF inner = new RectangleF(m + thick, m + thick, fw - thick * 2, fw - thick * 2);
            using (var pen = new Pen(Color.FromArgb(110, 70, 30), Math.Max(1f, s * 0.012f)))
                g.DrawRectangle(pen, inner.X - s * 0.006f, inner.Y - s * 0.006f, inner.Width + s * 0.012f, inner.Height + s * 0.012f);
            g.SetClip(inner);
            using (var br = new LinearGradientBrush(inner, Color.FromArgb(206, 208, 214), Color.FromArgb(118, 120, 130), 90f))
                g.FillRectangle(br, inner);
            // 색이 돌아온 부분: 물결 모양 경계 오른쪽 위
            var wave = new GraphicsPath();
            wave.AddBezier(inner.X + inner.Width * 0.30f, inner.Y - 2, inner.X + inner.Width * 0.62f, inner.Y + inner.Height * 0.30f,
                           inner.X + inner.Width * 0.18f, inner.Y + inner.Height * 0.62f, inner.X + inner.Width * 0.62f, inner.Y + inner.Height + 2);
            wave.AddLine(inner.Right + 2, inner.Bottom + 2, inner.Right + 2, inner.Y - 2);
            wave.CloseFigure();
            using (var br = new LinearGradientBrush(inner, Color.FromArgb(250, 204, 21), Color.FromArgb(168, 85, 247), 60f))
            {
                var cb = new ColorBlend(5);
                cb.Colors = new Color[] { Color.FromArgb(250, 204, 21), Color.FromArgb(249, 115, 22), Color.FromArgb(239, 68, 68), Color.FromArgb(168, 85, 247), Color.FromArgb(59, 130, 246) };
                cb.Positions = new float[] { 0f, 0.25f, 0.5f, 0.75f, 1f };
                br.InterpolationColors = cb;
                g.FillPath(br, wave);
            }
            g.ResetClip();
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
