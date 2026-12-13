$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $here
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $compiler)) { throw "C# compiler not found: $compiler" }

# Generate a small branded, multi-resolution Windows icon from vector drawing.
Add-Type -AssemblyName System.Drawing
$bmp = New-Object System.Drawing.Bitmap 256, 256
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([System.Drawing.Color]::Transparent)
$path = New-Object System.Drawing.Drawing2D.GraphicsPath
$path.AddArc(8,8,56,56,180,90); $path.AddArc(192,8,56,56,270,90)
$path.AddArc(192,192,56,56,0,90); $path.AddArc(8,192,56,56,90,90); $path.CloseFigure()
$bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush([System.Drawing.Rectangle]::new(8,8,240,240),[System.Drawing.Color]::FromArgb(79,132,255),[System.Drawing.Color]::FromArgb(52,208,188),35)
$g.FillPath($bg,$path)
$pen = New-Object System.Drawing.Pen([System.Drawing.Color]::White,25)
$pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round; $pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$g.DrawArc($pen,60,60,138,138,42,278)
$spark = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(232,255,249))
$points = [System.Drawing.PointF[]]@([System.Drawing.PointF]::new(204,32),[System.Drawing.PointF]::new(215,68),[System.Drawing.PointF]::new(252,80),[System.Drawing.PointF]::new(215,92),[System.Drawing.PointF]::new(204,128),[System.Drawing.PointF]::new(193,92),[System.Drawing.PointF]::new(156,80),[System.Drawing.PointF]::new(193,68))
$g.FillPolygon($spark,$points)
$memory = New-Object System.IO.MemoryStream
$bmp.Save($memory,[System.Drawing.Imaging.ImageFormat]::Png)
$png = $memory.ToArray()
$iconPath = Join-Path $here 'KatharsisCleaner.ico'
$stream = [System.IO.File]::Create($iconPath)
$writer = New-Object System.IO.BinaryWriter($stream)
$writer.Write([UInt16]0); $writer.Write([UInt16]1); $writer.Write([UInt16]1)
$writer.Write([Byte]0); $writer.Write([Byte]0); $writer.Write([Byte]0); $writer.Write([Byte]0)
$writer.Write([UInt16]1); $writer.Write([UInt16]32); $writer.Write([UInt32]$png.Length); $writer.Write([UInt32]22); $writer.Write($png)
$writer.Dispose(); $stream.Dispose(); $memory.Dispose(); $spark.Dispose(); $pen.Dispose(); $bg.Dispose(); $path.Dispose(); $g.Dispose(); $bmp.Dispose()

& $compiler /nologo /codepage:65001 /target:winexe /win32icon:$iconPath /out:KatharsisCleaner.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Microsoft.VisualBasic.dll Program.cs AssemblyInfo.cs
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Write-Host 'Built KatharsisCleaner.exe with branded icon and product metadata.'

