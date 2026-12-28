# Pravi docs/ucenje/Dremka-lekcije.pdf (sve lekcije, katalog koda i intervju) i docs/Dremka-intervju.pdf (samo intervju).
# Pokretanje: powershell -ExecutionPolicy Bypass -File tools/lessons-pdf.ps1
# Fajl mora ostati UTF-8 sa BOM-om, inače PowerShell 5.1 pogrešno čita naša slova.
param(
    # Napravi PDF-ove, ali ih ne otvaraj.
    [switch]$NoOpen
)

$ErrorActionPreference = 'Stop'

$toolPackage = 'md-to-pdf@5.2.5'
$root = Split-Path -Parent $PSScriptRoot
$lessonsDir = Join-Path $root 'docs\ucenje'
$tempDir = Join-Path $PSScriptRoot '.tmp'
$outputs = [ordered]@{
    'lekcije.pdf'  = Join-Path $lessonsDir 'Dremka-lekcije.pdf'
    'intervju.pdf' = Join-Path $root 'docs\Dremka-intervju.pdf'
}
$utf8 = New-Object System.Text.UTF8Encoding($false)

$css = @'
body { font-family: "Segoe UI", Nunito, sans-serif; font-size: 11pt; line-height: 1.5; color: #222; }
h1, h2, h3, h4 { page-break-after: avoid; }
h1 { font-size: 20pt; }
h2 { font-size: 15pt; }
h3 { font-size: 12.5pt; }
code, pre, pre code { font-family: Consolas, monospace; }
:not(pre) > code { font-size: 9.5pt !important; background: #f1f3f7; padding: 1px 4px !important; border-radius: 3px; overflow-wrap: anywhere; }
pre { background: #f1f3f7; border: 1px solid #d9dee8; border-radius: 4px; padding: 10px; }
pre, pre code { white-space: pre-wrap; overflow-wrap: anywhere; }
pre code, pre code.hljs { font-size: 8.5pt; line-height: 1.35; background: transparent; padding: 0; }
table { border-collapse: collapse; width: 100%; font-size: 10pt; }
th, td { border: 1px solid #b8c0cf; padding: 5px 8px; text-align: left; vertical-align: top; }
th { background: #e8ecf4; }
tr { page-break-inside: avoid; }
blockquote { border-left: 4px solid #8c9bc0; margin-left: 0; padding: 2px 12px; color: #444; }
details { border-left: 3px solid #c5cde0; padding-left: 12px; margin: 12px 0; }
summary { font-weight: 600; page-break-after: avoid; }
.section { page-break-before: always; }
.cover { padding-top: 5cm; text-align: center; }
.cover h1 { font-size: 30pt; border: 0; }
'@

function Find-Browser {
    $candidates = @(
        "$env:ProgramFiles\Google\Chrome\Application\chrome.exe",
        "${env:ProgramFiles(x86)}\Google\Chrome\Application\chrome.exe",
        "$env:LOCALAPPDATA\Google\Chrome\Application\chrome.exe",
        "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
        "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe"
    )
    return $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}

function Get-Anchor([string]$fileName) {
    return 'dok-' + [IO.Path]::GetFileNameWithoutExtension($fileName).ToLowerInvariant()
}

# Spaja dokumente u jedan markdown. Sa -WithCover dodaje naslovnu stranu i sadržaj.
function Join-Document([string[]]$files, [string]$documentTitle, [switch]$WithCover) {
    $included = $files | ForEach-Object { Split-Path -Leaf $_ }

    # Link ka drugom dokumentu postaje link unutar PDF-a; ako dokument nije uključen, ostaje samo tekst.
    $linkPattern = '\[([^\]]+)\]\((?!https?:)(?:[^)\s]*/)?([^/)\s#]+\.md)(?:#[^)\s]*)?\)'
    $linkEvaluator = {
        param($match)
        $target = $match.Groups[2].Value
        if ($included -contains $target) { "[$($match.Groups[1].Value)](#$(Get-Anchor $target))" }
        else { $match.Groups[1].Value }
    }

    $toc = New-Object System.Text.StringBuilder
    $body = New-Object System.Text.StringBuilder

    foreach ($file in $files) {
        $name = Split-Path -Leaf $file
        $anchor = Get-Anchor $name
        $text = [IO.File]::ReadAllText($file, $utf8) -replace "`r`n", "`n"

        $title = $name
        if ($text -match '(?m)^# (.+)$') { $title = $Matches[1].Trim() }

        # U PDF-u nema klika, pa odgovori moraju biti otvoreni unapred.
        $text = $text -replace '(?m)^(\s*)<details>', '$1<details open>'
        $text = [regex]::Replace($text, $linkPattern, [System.Text.RegularExpressions.MatchEvaluator]$linkEvaluator)

        [void]$toc.Append("- [$title](#$anchor)`n")
        if ($WithCover) { [void]$body.Append("`n`n<div class=""section"" id=""$anchor""></div>`n`n") }
        [void]$body.Append("$text`n")
    }

    $result = "---`ndocument_title: '$documentTitle'`n---`n`n"
    if ($WithCover) {
        $date = (Get-Date).ToString('dd.MM.yyyy.', [Globalization.CultureInfo]::InvariantCulture)
        $result += "<div class=""cover""><h1>$documentTitle</h1><p>$date</p></div>`n`n## Sadržaj`n`n$toc"
    }
    return $result + $body
}

$exitCode = 0
$oldSkipDownload = $env:PUPPETEER_SKIP_DOWNLOAD

try {
    if (-not (Get-Command node -ErrorAction SilentlyContinue) -or -not (Get-Command npx.cmd -ErrorAction SilentlyContinue)) {
        throw 'Nedostaje Node.js (sa alatom npx). Instaliraj LTS verziju sa https://nodejs.org, otvori nov terminal i pokreni skriptu ponovo.'
    }

    # Ordinal: 00 mora biti pre 00a. Sort-Object prati pravila jezika i može da zanemari crticu.
    [string[]]$names = Get-ChildItem -LiteralPath $lessonsDir -Filter '*.md' |
        Where-Object { $_.Name -notin 'README.md', '000-sablon.md', 'KATALOG-KODA.md' } |
        ForEach-Object { $_.Name }
    [Array]::Sort($names, [StringComparer]::Ordinal)

    $files = @(Join-Path $lessonsDir 'README.md')
    $files += $names | ForEach-Object { Join-Path $lessonsDir $_ }
    $catalog = Join-Path $lessonsDir 'KATALOG-KODA.md'
    if (-not (Test-Path -LiteralPath $catalog)) { throw "Nedostaje katalog koda: $catalog" }
    $files += $catalog
    $interview = Join-Path $root 'docs\INTERVJU.md'
    $files += $interview

    if (Test-Path -LiteralPath $tempDir) { Remove-Item -LiteralPath $tempDir -Recurse -Force }
    [void](New-Item -ItemType Directory -Path $tempDir)
    [IO.File]::WriteAllText((Join-Path $tempDir 'lekcije.md'), (Join-Document $files 'Dremka – lekcije' -WithCover), $utf8)
    [IO.File]::WriteAllText((Join-Path $tempDir 'intervju.md'), (Join-Document @($interview) 'Dremka – priprema za intervju'), $utf8)

    $config = @{
        css            = $css
        pdf_options    = @{
            format              = 'A4'
            margin              = @{ top = '2cm'; right = '2cm'; bottom = '2cm'; left = '2cm' }
            printBackground     = $true
            displayHeaderFooter = $true
            headerTemplate      = '<span></span>'
            footerTemplate      = '<div style="width:100%;text-align:center;font-size:8px;color:#777"><span class="pageNumber"></span> / <span class="totalPages"></span></div>'
        }
    }

    # Koristi postojeći pregledač; samo ako ga nema, alat preuzima svoj.
    $browser = Find-Browser
    if ($browser) {
        $config.launch_options = @{ executablePath = $browser }
        $env:PUPPETEER_SKIP_DOWNLOAD = 'true'
    }
    [IO.File]::WriteAllText((Join-Path $tempDir 'config.json'), ($config | ConvertTo-Json -Depth 5), $utf8)

    Write-Host "Pravim dva PDF-a: lekcije ($($files.Count) dokumenata) i intervju..."
    Push-Location $tempDir
    # Alat prvo čita stdin. NUL je zaista prazan; PowerShell pipe ume da pošalje BOM, pa bi alat pretvorio njega umesto fajlova.
    try { & cmd.exe /d /c "npx.cmd --yes $toolPackage lekcije.md intervju.md --config-file config.json < NUL" }
    finally { Pop-Location }

    $missing = $outputs.Keys | Where-Object { -not (Test-Path -LiteralPath (Join-Path $tempDir $_)) }
    if ($LASTEXITCODE -ne 0 -or $missing) {
        throw 'md-to-pdf nije uspeo (greška je iznad). Proveri internet, da li je instaliran Chrome ili Edge i Node.js LTS sa https://nodejs.org, pa pokreni ponovo.'
    }

    foreach ($name in $outputs.Keys) {
        $target = $outputs[$name]
        try { Copy-Item -LiteralPath (Join-Path $tempDir $name) -Destination $target -Force }
        catch { throw "PDF ne može da se zameni. Ako je otvoren, zatvori ga i pokreni ponovo: $target" }
        Write-Host "Gotovo: $target"
    }

    if (-not $NoOpen) { $outputs.Values | ForEach-Object { Start-Process -FilePath $_ } }
}
catch {
    Write-Host "GREŠKA: $($_.Exception.Message)" -ForegroundColor Red
    $exitCode = 1
}
finally {
    $env:PUPPETEER_SKIP_DOWNLOAD = $oldSkipDownload
    if (Test-Path -LiteralPath $tempDir) { Remove-Item -LiteralPath $tempDir -Recurse -Force -ErrorAction SilentlyContinue }
}

exit $exitCode
