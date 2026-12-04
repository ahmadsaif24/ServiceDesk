[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$Message,

    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string[]]$Files
)

$ErrorActionPreference = 'Stop'

function Invoke-Git {
    & git @args
    if ($LASTEXITCODE -ne 0) {
        throw "Git command failed (exit $LASTEXITCODE): git $($args -join ' ')"
    }
}

# Run from the repository containing this script.
Push-Location -LiteralPath $PSScriptRoot
try {
    $branch = Invoke-Git branch --show-current
    if ($branch -ne 'develop') {
        throw "Expected develop branch, found '$branch'. No changes staged."
    }

    # Do not accidentally include changes staged before this script ran.
    $staged = @(Invoke-Git diff --cached --name-only)
    if ($staged.Count -gt 0) {
        throw 'Existing staged changes detected. Review the index before continuing.'
    }

    if ([string]::IsNullOrWhiteSpace($Message)) {
        throw 'Commit message cannot be blank.'
    }

    foreach ($file in $Files) {
        if ([string]::IsNullOrWhiteSpace($file) -or -not (Test-Path -LiteralPath $file -PathType Leaf)) {
            throw "Expected an existing file: $file"
        }
    }

    Invoke-Git status --short
    Invoke-Git --literal-pathspecs add -- @Files

    $staged = @(Invoke-Git diff --cached --name-only)
    if ($staged.Count -eq 0) {
        Write-Host 'No changes to commit.'
        return
    }

    Invoke-Git diff --cached --stat
    Invoke-Git commit -m $Message
    Invoke-Git push origin develop
    Invoke-Git status --short --branch
    Write-Host 'Commit and push completed.' -ForegroundColor Green
}
finally {
    Pop-Location
}
