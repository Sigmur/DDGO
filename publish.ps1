param(
  [string]$Project = "DungeonDefendersGearOptimizer\DDUP.csproj",
  [string]$Source  = "DungeonDefendersGearOptimizer\bin\Release\net8.0\publish\wwwroot",
  [string]$Target  = "docs",
  [string]$Base    = "/DDGO/"
)

dotnet publish $Project -c Release

if (Test-Path $Target) { Remove-Item $Target -Recurse -Force }
New-Item -ItemType Directory -Path $Target | Out-Null
Copy-Item "$Source\*" $Target -Recurse -Force

# Ensure .nojekyll exists in the target directory (GitHub Pages)
$nojekyll = Join-Path $Target ".nojekyll"
New-Item -ItemType File -Path $nojekyll -Force | Out-Null

# Rewrite the base href for GitHub Pages project sites. wwwroot/index.html keeps
# href="/" so `dotnet run` works at localhost:5189; the published copy needs the
# repo subpath (e.g. /DDGO/) or every asset 404s and the app renders blank.
# Skipped when $Base is "/" (custom domain or user page served from the root).
if ($Base -ne "/") {
    $indexPath = Join-Path $Target "index.html"
    $html = Get-Content $indexPath -Raw
    $html = $html -replace '<base href="/"\s*/>', ('<base href="' + $Base + '" />')
    Set-Content -Path $indexPath -Value $html -Encoding utf8 -NoNewline
}

# GitHub Pages SPA routing: copy index.html as 404.html so direct navigation
# to Blazor routes (e.g. /dbsearch) loads the app instead of returning a 404.
# Copied after the rewrite above so 404.html carries the same base href.
Copy-Item (Join-Path $Target "index.html") (Join-Path $Target "404.html") -Force



