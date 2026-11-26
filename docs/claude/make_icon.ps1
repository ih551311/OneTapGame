# 게임 아이콘을 그린다 (2026-11-27). 사용: powershell -File docs\claude\make_icon.ps1
#  - Assets\UI\AppIcon.png (256x256)  : 유니티 PlayerSettings의 기본 아이콘
#  - docs\stove\ReChroma.ico          : 스토브 "윈도우 바탕화면 아이콘 (ICO)" (256,128,64,48,32,16px)
#  - docs\stove\1x1_500x500.png       : 스토브 상품 페이지 1:1 이미지
# 모양: 청록 단색 둥근 사각형 + 크림색 물감 팔레트 (엄지 구멍, 물감 자국 네 개). 단색·무광택, 글자 없음.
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
            using (var br = new SolidBrush(Color.FromArgb(43, 74, 79)))
                g.FillPath(br, path);            // 물감 팔레트: 크림색 납작한 모양 + 엄지 구멍 + 물감 자국 네 개. 그라데이션·광택 없이 단색, 가장자리는 살짝 울퉁불퉁하게
            var rnd = new Random(7);
            float cx = s * 0.5f, cy = s * 0.52f;
            int pts = 14;
            var shape = new PointF[pts];
            for (int i = 0; i < pts; i++)
            {
                double ang = i * 2 * Math.PI / pts;
                double wob = 0.93 + rnd.NextDouble() * 0.14;
                shape[i] = new PointF(cx + (float)(Math.Cos(ang) * s * 0.37 * wob), cy + (float)(Math.Sin(ang) * s * 0.30 * wob));
            }
            using (var gp = new GraphicsPath())
            {
                gp.AddClosedCurve(shape, 0.5f);
                using (var br = new SolidBrush(Color.FromArgb(240, 228, 200))) g.FillPath(br, gp);
                g.SetClip(gp);
                // 엄지 구멍
                using (var br = new SolidBrush(Color.FromArgb(43, 74, 79)))
                    g.FillEllipse(br, cx + s * 0.10f, cy + s * 0.07f, s * 0.14f, s * 0.12f);
                g.ResetClip();
            }
            Color[] ps = { Color.FromArgb(214, 70, 58), Color.FromArgb(236, 178, 46), Color.FromArgb(52, 112, 190), Color.FromArgb(120, 122, 130) };
            float[] px = { -0.20f, -0.05f, 0.11f, 0.24f }, py = { 0.00f, -0.12f, -0.14f, -0.03f }, pr = { 0.075f, 0.07f, 0.075f, 0.062f };
            for (int i = 0; i < ps.Length; i++)
                using (var br = new SolidBrush(ps[i]))
                {
                    float rr = s * pr[i];
                    g.FillEllipse(br, cx + s * px[i] - rr, cy + s * py[i] - rr * 0.9f, rr * 2, rr * 1.8f);
                }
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
