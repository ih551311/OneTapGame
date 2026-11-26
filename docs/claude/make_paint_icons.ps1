param([string]$OutDir = "C:\Users\ih551\OneTapGame\Assets\UI")
Add-Type -AssemblyName System.Drawing
$names  = "Red","Orange","Yellow","Green","Blue","Purple","Pink","White","Black"
$rgb = @(
  @(0xEF,0x44,0x44), @(0xF9,0x73,0x16), @(0xFA,0xCC,0x15),
  @(0x22,0xC5,0x5E), @(0x3B,0x82,0xF6), @(0xA8,0x55,0xF7),
  @(0xF7,0x55,0xA6), @(0xFF,0xFF,0xFF), @(0x17,0x17,0x17))
$S = 512; $OUT = 128
$ink = [System.Drawing.Color]::FromArgb(255, 58, 38, 26)   # 짙은 갈색 테두리 (검정 대신)

function Shade($c, [double]$f) {
  if ($f -ge 0) { $r = $c[0] + (255 - $c[0]) * $f; $g = $c[1] + (255 - $c[1]) * $f; $b = $c[2] + (255 - $c[2]) * $f }
  else { $r = $c[0] * (1 + $f); $g = $c[1] * (1 + $f); $b = $c[2] * (1 + $f) }
  return [System.Drawing.Color]::FromArgb(255, [int][Math]::Min(255,[Math]::Max(0,$r)), [int][Math]::Min(255,[Math]::Max(0,$g)), [int][Math]::Min(255,[Math]::Max(0,$b)))
}
function NewCanvas {
  $bmp = New-Object System.Drawing.Bitmap $S, $S, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = 'AntiAlias'; $g.PixelOffsetMode = 'HighQuality'; $g.InterpolationMode = 'HighQualityBicubic'
  $g.Clear([System.Drawing.Color]::Transparent)
  return @($bmp, $g)
}
function Save($bmp, $path) {
  $small = New-Object System.Drawing.Bitmap $OUT, $OUT, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g2 = [System.Drawing.Graphics]::FromImage($small)
  $g2.InterpolationMode = 'HighQualityBicubic'; $g2.SmoothingMode = 'HighQuality'; $g2.PixelOffsetMode = 'HighQuality'
  $g2.Clear([System.Drawing.Color]::Transparent)
  $g2.DrawImage($bmp, 0, 0, $OUT, $OUT)
  $small.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
  $g2.Dispose(); $small.Dispose(); $bmp.Dispose()
}
function RoundRect([double]$x, [double]$y, [double]$w, [double]$h, [double]$r) {
  $p = New-Object System.Drawing.Drawing2D.GraphicsPath
  $d = $r * 2
  $p.AddArc($x, $y, $d, $d, 180, 90); $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
  $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90); $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
  $p.CloseFigure(); return $p
}
function GradFill($g, $path, $c1, $c2, [double]$angle) {
  $rect = $path.GetBounds()
  $rect.Inflate(2, 2)
  $br = New-Object System.Drawing.Drawing2D.LinearGradientBrush $rect, $c1, $c2, $angle
  $g.FillPath($br, $path); $br.Dispose()
}
function Outline($g, $path, [double]$w) {
  $pen = New-Object System.Drawing.Pen $ink, $w
  $pen.LineJoin = 'Round'
  $g.DrawPath($pen, $path); $pen.Dispose()
}
function Gloss($g, [double]$x, [double]$y, [double]$w, [double]$h, [int]$alpha, [double]$rot) {
  $st = $g.Save()
  $g.TranslateTransform($x + $w / 2, $y + $h / 2); $g.RotateTransform($rot)
  $br = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb($alpha, 255, 255, 255))
  $g.FillEllipse($br, -$w / 2, -$h / 2, $w, $h); $br.Dispose()
  $g.Restore($st)
}

# ── 1) 물감 튜브 (Icon_Paint_*): 인벤토리·로딩 화면·그림판 ──
function DrawTube($c, $path) {
  $cv = NewCanvas; $bmp = $cv[0]; $g = $cv[1]
  # 살짝 기울인다
  $g.TranslateTransform(256, 262); $g.RotateTransform(-14); $g.ScaleTransform(1.32, 1.0); $g.TranslateTransform(-256, -262)

  # 그림자
  $sh = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(55, 40, 25, 10))
  $g.FillEllipse($sh, 150, 448, 230, 38); $sh.Dispose()

  # 몸통 (위가 좁고 아래가 넓은 튜브)
  $body = New-Object System.Drawing.Drawing2D.GraphicsPath
  $body.AddLine(184, 168, 328, 168)
  $body.AddBezier(328, 168, 342, 250, 346, 340, 346, 424)
  $body.AddLine(346, 424, 166, 424)
  $body.AddBezier(166, 424, 166, 340, 170, 250, 184, 168)
  $body.CloseFigure()
  GradFill $g $body (Shade $c 0.30) (Shade $c -0.20) 0
  # 아랫면 그늘
  $clip = $g.Save(); $g.SetClip($body)
  $shadeBr = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(40, 30, 15, 5))
  $g.FillRectangle($shadeBr, 150, 370, 220, 70); $shadeBr.Dispose()
  # 라벨 띠 (크림색)
  $lb = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(205, 244, 232, 200))
  $g.FillRectangle($lb, 150, 262, 220, 70); $lb.Dispose()
  $g.Restore($clip)
  # 라벨 위 작은 물감 점
  $dot = [System.Drawing.SolidBrush]::new((Shade $c 0.0))
  $g.FillEllipse($dot, 232, 276, 44, 44); $dot.Dispose()
  $dotPen = New-Object System.Drawing.Pen $ink, 6
  $g.DrawEllipse($dotPen, 232, 276, 44, 44); $dotPen.Dispose()
  Outline $g $body 15

  # 아래 접힌 끝
  $crimp = RoundRect 158 420 196 44 8
  GradFill $g $crimp (Shade $c -0.05) (Shade $c -0.38) 90
  Outline $g $crimp 15
  $rp = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(110, 40, 22, 10)), 5
  foreach ($yy in 432, 442, 452) { $g.DrawLine($rp, 176, $yy, 336, $yy) }; $rp.Dispose()

  # 어깨 (금속)
  $sho = New-Object System.Drawing.Drawing2D.GraphicsPath
  $sho.AddPolygon(@(
    (New-Object System.Drawing.PointF 224, 98), (New-Object System.Drawing.PointF 288, 98),
    (New-Object System.Drawing.PointF 332, 172), (New-Object System.Drawing.PointF 180, 172)))
  GradFill $g $sho ([System.Drawing.Color]::FromArgb(255, 236, 222, 190)) ([System.Drawing.Color]::FromArgb(255, 170, 150, 118)) 0
  Outline $g $sho 15

  # 뚜껑
  $cap = RoundRect 224 36 64 70 10
  GradFill $g $cap ([System.Drawing.Color]::FromArgb(255, 176, 124, 80)) ([System.Drawing.Color]::FromArgb(255, 108, 70, 42)) 0
  Outline $g $cap 15
  $cp = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(120, 60, 36, 20)), 5
  foreach ($xx in 240, 256, 272) { $g.DrawLine($cp, $xx, 52, $xx, 92) }; $cp.Dispose()

  # 반짝임
  Gloss $g 196 186 22 200 125 0
  Gloss $g 196 160 22 22 170 0

  $g.Dispose(); Save $bmp $path
}

# ── 2) 색 고르는 물감 방울 (Paint_Color_*): 그림판 색 고르기 ──
function DrawDab($c, $path) {
  $cv = NewCanvas; $bmp = $cv[0]; $g = $cv[1]
  $cx = 256; $cy = 256; $R = 205
  $pts = New-Object 'System.Collections.Generic.List[System.Drawing.PointF]'
  for ($i = 0; $i -lt 180; $i++) {
    $t = $i / 180.0 * 2 * [Math]::PI
    $rad = $R * (1 + 0.050 * [Math]::Sin(3 * $t + 0.8) + 0.032 * [Math]::Sin(5 * $t + 2.1) + 0.018 * [Math]::Sin(8 * $t))
    $pts.Add((New-Object System.Drawing.PointF ($cx + $rad * [Math]::Cos($t)), ($cy + $rad * [Math]::Sin($t))))
  }
  $p = New-Object System.Drawing.Drawing2D.GraphicsPath
  $p.AddClosedCurve($pts.ToArray(), 0.5)
  $sh = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(50, 40, 25, 10))
  $st = $g.Save(); $g.TranslateTransform(8, 12); $g.FillPath($sh, $p); $g.Restore($st); $sh.Dispose()
  GradFill $g $p (Shade $c 0.28) (Shade $c -0.22) 55
  Outline $g $p 16
  # 안쪽 가장자리 그늘 (아래 오른쪽)
  $clip = $g.Save(); $g.SetClip($p)
  $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(55, 30, 15, 5)), 40
  $g.DrawArc($pen, 70, 70, 372, 372, -10, 100); $pen.Dispose()
  $g.Restore($clip)
  Gloss $g 118 108 130 70 170 -35
  Gloss $g 270 98 34 26 130 -35
  $g.Dispose(); Save $bmp $path
}

# ── 3) 날아가는 물감 방울 (PaintDrop_*): 적을 잡으면 가방으로 ──
function DrawDrop($c, $path) {
  $cv = NewCanvas; $bmp = $cv[0]; $g = $cv[1]
  $A = 215; $B = 205; $m = 1.55; $cx = 256; $cy = 280
  $pts = New-Object 'System.Collections.Generic.List[System.Drawing.PointF]'
  for ($i = 0; $i -le 200; $i++) {
    $t = $i / 200.0 * 2 * [Math]::PI
    $x = $A * [Math]::Sin($t) * [Math]::Pow([Math]::Abs([Math]::Sin($t / 2)), $m)
    $y = -$B * [Math]::Cos($t)
    $pts.Add((New-Object System.Drawing.PointF ($cx + $x), ($cy + $y)))
  }
  $p = New-Object System.Drawing.Drawing2D.GraphicsPath
  $p.AddPolygon($pts.ToArray())
  $sh = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(45, 40, 25, 10))
  $st = $g.Save(); $g.TranslateTransform(8, 12); $g.FillPath($sh, $p); $g.Restore($st); $sh.Dispose()
  GradFill $g $p (Shade $c 0.30) (Shade $c -0.22) 40
  Outline $g $p 15
  $clip = $g.Save(); $g.SetClip($p)
  $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(50, 30, 15, 5)), 38
  $g.DrawArc($pen, 96, 150, 330, 330, -20, 105); $pen.Dispose()
  $g.Restore($clip)
  Gloss $g 142 290 46 100 175 12
  Gloss $g 152 262 22 22 150 0
  $g.Dispose(); Save $bmp $path
}

for ($i = 0; $i -lt 9; $i++) {
  $n = $names[$i]; $c = $rgb[$i]
  DrawTube $c (Join-Path $OutDir "Icon_Paint_$n.png")
  DrawDab  $c (Join-Path $OutDir "Paint_Color_$n.png")
  DrawDrop $c (Join-Path $OutDir "PaintDrop_$n.png")
}
"done"



