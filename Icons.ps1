using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
param([Parameter(Mandatory)][string]$Path, [string]$PreviewFile, [switch]$WorkshopGrid)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore
[void][IO.Directory]::CreateDirectory($Path)
# Original 24-unit silhouettes. The separate rim keeps pale signs legible on snow and armour.
$shapes = [ordered]@{
    idle     = 'M6 5H10V19H6Z M14 5H18V19H14Z'
    move     = 'M3 5H8L14 12L8 19H3L9 12Z M11 5H16L22 12L16 19H11L17 12Z'
    follow   = 'M3 10H7V14H3Z M9 10H13V14H9Z M13 5H17L23 12L17 19H13L19 12Z'
    haul     = 'M4 7L12 3L20 7L12 11Z M3 9L11 13V21L3 17Z M13 13L21 9V17L13 21Z'
    carry    = 'M9 4H15V7H9Z M4 8H20V12H15V14L18 20H14L12 16L10 20H6L9 14V12H4Z'
    mine     = 'M5 4Q16 3 21 18L14 12L6 21L3 18L12 9Z'
    build    = 'M4 8L10 2L17 9L19 9L22 12L17 17L14 14L14 12L12 10L10 12Z M3 18L9 12L12 15L6 21Z'
    farm     = 'M11 21V16Q4 16 3 8Q9 8 11 12L12 10Q12 4 21 3Q20 12 14 12V21Z'
    work     = 'M10 3H14L15 6L18 5L20 8L18 10L21 11V14L18 15L19 18L16 20L14 18L13 21H10L9 18L6 19L4 16L6 14L3 13V10L6 9L5 6L8 4L10 6Z M8.5 12A3.5 3.5 0 1 0 15.5 12A3.5 3.5 0 1 0 8.5 12Z'
    research = 'M3 5Q7 4 11 7V20Q7 17 3 18Z M13 7Q17 4 21 5V18Q17 17 13 20Z'
    aid      = 'M9 3H15V9H21V15H15V21H9V15H3V9H9Z'
    fight    = 'F1 M3 3L8 4L18 15L15 18L4 8Z M21 3L20 8L9 19L6 16L16 4Z M3 13L11 21L9 22L2 15Z M21 13L22 15L15 22L13 21Z M3 19L6 16L8 18L5 21Z M16 18L18 16L21 19L19 21Z'
    guard    = 'M3 6L12 3L21 6Q21 17 12 22Q3 17 3 6Z M12 7V18Q17 15 17 8Z'
    sleep    = 'M3 5H14V8L8 14H14V17H3V14L9 8H3Z M15 10H22V12L18 17H22V20H15V17L19 13H15Z'
    talk     = 'M3 4H21V17H13L6 21V17H3Z M6 9V12H9V9Z M11 9V12H14V9Z M16 9V12H19V9Z'
    stuck    = 'M10.5 3H13.5L22 20H2Z M10.5 8L11 14H13L13.5 8Z M10.5 15.5V18H13.5V15.5Z'
    down     = 'M10 3H14V13L19 8L22 11L12 21L2 11L5 8L10 13Z'
    train    = 'M2 9H4V6H8V10H16V6H20V9H22V15H20V18H16V14H8V18H4V15H2Z'
    cage     = 'F1 M8 3H11L8 21H5Z M16 3H19L16 21H13Z M3 7H21V10H3Z M3 14H21V17H3Z'
    lock     = 'M4 10H6V8A6 6 0 0 1 18 8V10H20V20H4Z M9 10H15V8A3 3 0 0 0 9 8Z M10.5 13V17H13.5V13Z'
    other    = 'M3 10H7V14H3Z M10 10H14V14H10Z M17 10H21V14H17Z'
}
function New-IconBrush([string]$Hex) {
    [SolidColorBrush]::new([ColorConverter]::ConvertFromString($Hex))
}
function Save-Icon([DrawingVisual]$Visual, [string]$Name, [int]$Size) {
    $bitmap = [RenderTargetBitmap]::new($Size,$Size,96,96,[PixelFormats]::Pbgra32)
    $bitmap.Render($Visual)
    $encoder = [PngBitmapEncoder]::new()
    $encoder.Frames.Add([BitmapFrame]::Create($bitmap))
    $stream = [IO.File]::Create((Join-Path $Path "$Name.png"))
    try { $encoder.Save($stream) } finally { $stream.Dispose() }
}
if ($PreviewFile) {
    $strip = [DrawingVisual]::new()
    $sheet = $strip.RenderOpen()
    $column = 0
    if ($WorkshopGrid) {
        if ($shapes.Count -ne 21) { throw "Workshop preview requires 21 icons" }
        $sheet.DrawRectangle((New-IconBrush '#161412'),$null,[Rect]::new(0,0,1080,1080))
        $sheet.PushTransform([ScaleTransform]::new(3.3333333333,3.3333333333))
    }
}
foreach ($key in $shapes.Keys) {
    $ink = switch -Regex ($key) {
        '^(fight|cage|down)$' { '#FF8170' }
        '^stuck$' { '#FFAC37' }
        '^(farm|aid)$' { '#98F3AD' }
        '^(move|follow|sleep|research)$' { '#9EDFFF' }
        '^idle$' { '#FFE36F' }
        default { '#FFE6B1' }
    }
    $visual = [DrawingVisual]::new()
    $dc = $visual.RenderOpen()
    $dc.PushTransform([ScaleTransform]::new(2,2))
    $dc.DrawRoundedRectangle((New-IconBrush '#FA201D1A'),[Pen]::new((New-IconBrush '#110F0C'),1),[Rect]::new(.5,.5,23,23),5,5)
    $dc.DrawRoundedRectangle($null,[Pen]::new((New-IconBrush '#AC9470'),1),[Rect]::new(1.5,1.5,21,21),4,4)
    $dc.DrawGeometry((New-IconBrush $ink),$null,[Geometry]::Parse($shapes[$key]))
    $dc.Pop()
    $dc.Close()
    Save-Icon $visual $key 48
    if ($PreviewFile) {
        if ($WorkshopGrid) {
            # Three pairs of rows, each with four icons above three.
            $slot = $column % 7
            $row = 2 * [Math]::Floor($column / 7)
            $x = 33 + 70 * $slot
            if ($slot -ge 4) {
                $row++
                $x = 68 + 70 * ($slot - 4)
            }
            $y = 6 + 52.8 * $row
            $sheet.PushTransform([TranslateTransform]::new($x,$y))
        } else {
            $sheet.PushTransform([TranslateTransform]::new(54*$column,0))
        }
        $sheet.DrawDrawing($visual.Drawing)
        $sheet.Pop()
        $column++
    }
}
if ($PreviewFile) {
    if ($WorkshopGrid) { $sheet.Pop() }
    $sheet.Close()
    $width,$height = (54*$column-6),48
    if ($WorkshopGrid) { $width,$height = 1080,1080 }
    $bitmap = [RenderTargetBitmap]::new($width,$height,96,96,[PixelFormats]::Pbgra32)
    $bitmap.Render($strip)
    $encoder = [PngBitmapEncoder]::new()
    $encoder.Frames.Add([BitmapFrame]::Create($bitmap))
    $stream = [IO.File]::Create($PreviewFile)
    try { $encoder.Save($stream) } finally { $stream.Dispose() }
}

# Transparent overlay. Each diagonal is 1/32 of the portrait width.
$cross = [DrawingVisual]::new()
$dc = $cross.RenderOpen()
$dc.DrawGeometry($null,[Pen]::new([Brushes]::Black,4),[Geometry]::Parse('M-3 -3L131 131 M-3 131L131 -3'))
$dc.Close()
Save-Icon $cross 'unconscious' 128
