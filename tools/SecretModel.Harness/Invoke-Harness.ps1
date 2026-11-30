# Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by
# Edwin West on 2026-11-29 (Task 10). AI-generated. The negative suite added on 2026-11-30 (Task 11, D6b).
#
# The SecretModel harness (README section 11.1). Runs on Windows PowerShell 5.1 and on PowerShell 7.
#   1. Makes the synthetic journal with the harness tool (SM-PS-001).
#   2. Places it in the client's journal folder and waits for the server to ingest it (SM-PS-002).
#   3. Scores the purchases with the client's certificate and checks the verdicts (SM-PS-003).
#   4. Sends the negative suite: requests the server must refuse, and another client's request for
#      the client's card, which must get the cold start (SM-PS-004).
#   5. Prints a pass/fail summary and exits 0 when every check passed, 1 when a check failed, and 2
#      when the harness couldn't run (SM-PS-005).
# The .pfx password, the same for both clients, comes from SECRETMODEL_CERT_PASSWORD, never from a parameter.
#
# Example, against the Home-mode server (README section 3.4):
#   .\tools\SecretModel.Harness\Invoke-Harness.ps1 -ServerUrl https://localhost:7443 -ClientPfx C:\Users\edwes\SecretModelTest\certs\client-a.pfx -OtherClientPfx C:\Users\edwes\SecretModelTest\certs\client-b.pfx -ServerThumbprint <SHA-256> -JournalFolder C:\Users\edwes\SecretModelTest\journal\client-a

param(
    [string]$ServerUrl = '',
    [string]$ClientPfx = '',
    [string]$OtherClientPfx = '',
    [string]$ServerThumbprint = '',
    [string]$JournalFolder = '',
    [string]$Cards = '20',
    [string]$Seed = '1',
    [string]$History = '300',
    [string]$WaitSeconds = '420',
    [string]$ToolDll = ''
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$invariant = [System.Globalization.CultureInfo]::InvariantCulture

# What was typed is never repeated in the output: the harness's rule, as the tool's.
$missing = @()
if (-not $ServerUrl) { $missing += '-ServerUrl' }
if (-not $ClientPfx) { $missing += '-ClientPfx' }
if (-not $OtherClientPfx) { $missing += '-OtherClientPfx' }
if (-not $ServerThumbprint) { $missing += '-ServerThumbprint' }
if (-not $JournalFolder) { $missing += '-JournalFolder' }
if ($args.Count -gt 0) {
    Write-Output "Can't run: an argument isn't one of the harness's parameters."
    exit 2
}
if ($missing.Count -gt 0) {
    Write-Output ("Can't run: missing " + ($missing -join ', ') + '.')
    exit 2
}
$wait = 0
if (-not [int]::TryParse($WaitSeconds, [System.Globalization.NumberStyles]::None, $invariant, [ref]$wait) -or $wait -lt 1) {
    Write-Output "Can't run: -WaitSeconds must be a whole number of seconds, 1 or more."
    exit 2
}
if (-not (Test-Path -LiteralPath $ClientPfx -PathType Leaf)) {
    Write-Output "Can't run: -ClientPfx isn't a file."
    exit 2
}
if (-not (Test-Path -LiteralPath $OtherClientPfx -PathType Leaf)) {
    Write-Output "Can't run: -OtherClientPfx isn't a file."
    exit 2
}
if (-not (Test-Path -LiteralPath $JournalFolder -PathType Container)) {
    Write-Output "Can't run: -JournalFolder isn't a folder."
    exit 2
}
# .NET calls resolve a relative path against the process's folder, not PowerShell's location.
$ClientPfx = (Resolve-Path -LiteralPath $ClientPfx).ProviderPath
$OtherClientPfx = (Resolve-Path -LiteralPath $OtherClientPfx).ProviderPath
$JournalFolder = (Resolve-Path -LiteralPath $JournalFolder).ProviderPath
if (-not $env:SECRETMODEL_CERT_PASSWORD) {
    Write-Output "Can't run: set SECRETMODEL_CERT_PASSWORD first. It is the password of the client's .pfx file."
    exit 2
}

# The copies of the journal, by name and SHA-256, in archive/ or quarantine/. The server adds a
# number to a name that's taken: name.jsonl, name.1.jsonl, name.2.jsonl (README section 8.2).
function Get-CopyCount([string]$folder, [string]$stem, [string]$hash) {
    if (-not (Test-Path -LiteralPath $folder -PathType Container)) { return 0 }
    $n = 0
    foreach ($file in @(Get-ChildItem -LiteralPath $folder -File)) {
        if ($file.Name -like ($stem + '*.jsonl') -and (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash -eq $hash) { $n++ }
    }
    return $n
}

function Get-Total($kind) {
    return [long]$kind.legit + [long]$kind.review + [long]$kind.fraud_suspected + [long]$kind.failed
}

# What a negative request got: its status, or 'no answer' (docs/formats/harness-negative-v1.md).
function Get-Got($answer) {
    if ($null -eq $answer.status) { return 'no answer' }
    return [string]::Format($invariant, '{0}', $answer.status)
}

function Get-Share([long]$part, [long]$whole) {
    if ($whole -eq 0) { return '0.0' }
    return [string]::Format($invariant, '{0:0.0}', 100.0 * $part / $whole)
}

$code = 0
$work = Join-Path ([System.IO.Path]::GetTempPath()) ('SecretModel.Harness.' + [guid]::NewGuid().ToString('N'))
try {
    do {
        # The tool: as given (tests), or built from this folder.
        if ($ToolDll) {
            if (-not (Test-Path -LiteralPath $ToolDll -PathType Leaf)) {
                Write-Output "Can't run: -ToolDll isn't a file."
                $code = 2
                break
            }
            $dll = $ToolDll
        }
        else {
            $built = & dotnet build (Join-Path $PSScriptRoot 'SecretModel.Harness.csproj') -c Release -nologo -v q
            if ($LASTEXITCODE -ne 0) {
                $built | ForEach-Object { Write-Output $_ }
                Write-Output "Can't run: the harness tool didn't build."
                $code = 2
                break
            }
            $dll = Join-Path (Join-Path (Join-Path (Join-Path $PSScriptRoot 'bin') 'Release') 'net10.0') 'SecretModel.Harness.dll'
        }

        # 1. The journal (SM-PS-001). The tool checks the numbers and says what's wrong.
        $journal = & dotnet $dll journal --out $work --cards $Cards --seed $Seed --history $History
        if ($LASTEXITCODE -ne 0) {
            Write-Output "Can't run: the harness tool refused the settings."
            $code = 2
            break
        }
        $journal = [string]$journal

        # Only now, with the numbers checked by the tool, are they shown.
        Write-Output ([string]::Format($invariant, 'SecretModel harness: {0} cards from seed {1}, {2} purchases each', $Cards, $Seed, $History))
        $name = [System.IO.Path]::GetFileName($journal)
        $stem = [System.IO.Path]::GetFileNameWithoutExtension($journal)
        $hash = (Get-FileHash -LiteralPath $journal -Algorithm SHA256).Hash

        # 2. Place it and wait (SM-PS-002): copied under a name the server ignores, then renamed.
        $target = Join-Path $JournalFolder $name
        if (Test-Path -LiteralPath $target) {
            Write-Output ("Can't run: " + $name + ' is already waiting in -JournalFolder.')
            $code = 2
            break
        }
        $archive = Join-Path $JournalFolder 'archive'
        $quarantine = Join-Path $JournalFolder 'quarantine'
        $archivedBefore = Get-CopyCount $archive $stem $hash
        $quarantinedBefore = Get-CopyCount $quarantine $stem $hash
        $part = $target + '.part'
        Copy-Item -LiteralPath $journal -Destination $part -Force
        [System.IO.File]::Move($part, $target)
        $started = [DateTime]::UtcNow
        $deadline = $started.AddSeconds($wait)
        $outcome = 'waiting'
        while ($true) {
            if (-not (Test-Path -LiteralPath $target)) {
                if ((Get-CopyCount $quarantine $stem $hash) -gt $quarantinedBefore) { $outcome = 'quarantined'; break }
                if ((Get-CopyCount $archive $stem $hash) -gt $archivedBefore) { $outcome = 'archived'; break }
            }
            $left = ($deadline - [DateTime]::UtcNow).TotalSeconds
            if ($left -le 0) { break }
            Start-Sleep -Milliseconds ([int][Math]::Ceiling([Math]::Min(5.0, $left) * 1000))
        }
        if ($outcome -eq 'archived') {
            $seconds = [int][Math]::Round(([DateTime]::UtcNow - $started).TotalSeconds)
            Write-Output ([string]::Format($invariant, 'PASS  journal ingested: {0} was archived after {1} s', $name, $seconds))
        }
        else {
            if ($outcome -eq 'quarantined') {
                Write-Output ('FAIL  journal ingested: ' + $name + ' was quarantined by the server')
            }
            else {
                Write-Output ([string]::Format($invariant, 'FAIL  journal ingested: {0} was not ingested within {1} s', $name, $wait))
            }
            Write-Output 'RESULT: FAIL (the journal check failed, so nothing was scored)'
            $code = 1
            break
        }

        # 3. Score and check (SM-PS-003). The password reaches the tool through the environment.
        $countsText = & dotnet $dll score --url $ServerUrl --client-pfx $ClientPfx --server-thumbprint $ServerThumbprint --cards $Cards --seed $Seed --history $History
        if ($LASTEXITCODE -ne 0) {
            Write-Output "Can't run: scoring stopped (the harness tool says why, above)."
            $code = 2
            break
        }
        $counts = ([string]$countsText) | ConvertFrom-Json
        $h = $counts.habitual
        $t = $counts.takeover
        $u = $counts.unknown_card
        $all = (Get-Total $h) + (Get-Total $t) + (Get-Total $u)
        $failed = [long]$h.failed + [long]$t.failed + [long]$u.failed
        $checks = @(
            @{ Ok = ($failed -eq 0); Text = [string]::Format($invariant, 'every answer was 200 in the locked format: {0} of {1}', $all - $failed, $all) },
            @{ Ok = ([long]$h.legit * 10 -ge (Get-Total $h) * 9 -and (Get-Total $h) -gt 0); Text = [string]::Format($invariant, 'habitual purchases LEGIT: {0} of {1} ({2} %), at least 90 % needed', $h.legit, (Get-Total $h), (Get-Share $h.legit (Get-Total $h))) },
            @{ Ok = ([long]$t.fraud_suspected * 10 -ge (Get-Total $t) * 9 -and (Get-Total $t) -gt 0); Text = [string]::Format($invariant, 'takeover purchases FRAUD_SUSPECTED: {0} of {1} ({2} %), at least 90 % needed', $t.fraud_suspected, (Get-Total $t), (Get-Share $t.fraud_suspected (Get-Total $t))) },
            @{ Ok = ((Get-Total $u) -eq 1 -and [long]$u.review -eq 1 -and [long]$u.cold_start -eq 1); Text = 'the card in no journal got REVIEW with cold_start_no_history' }
        )

        # 4. The negative suite (SM-PS-004). The tool reports what came back; the checks are here.
        $negativeText = & dotnet $dll negative --url $ServerUrl --client-pfx $ClientPfx --other-client-pfx $OtherClientPfx --server-thumbprint $ServerThumbprint --cards $Cards --seed $Seed --history $History
        if ($LASTEXITCODE -ne 0) {
            Write-Output "Can't run: the negative suite stopped (the harness tool says why, above)."
            $code = 2
            break
        }
        $n = ([string]$negativeText) | ConvertFrom-Json
        $o = $n.other_client
        $otherGot = Get-Got $o
        if ($null -ne $o.verdict) { $otherGot += ' ' + $o.verdict }
        if ($o.cold_start) { $otherGot += ' with cold_start_no_history' }
        $checks += @(
            @{ Ok = ($n.no_certificate.status -eq 401); Text = 'no certificate got 401: ' + (Get-Got $n.no_certificate) },
            @{ Ok = ($n.unlisted_certificate.status -eq 403); Text = 'an unlisted certificate got 403: ' + (Get-Got $n.unlisted_certificate) },
            @{ Ok = ($n.forged_header.status -eq 401); Text = 'a forged X-ARR-ClientCert alone got 401 (Home mode): ' + (Get-Got $n.forged_header) },
            @{ Ok = ($n.card_number.status -eq 400 -and -not $n.card_number.echoed); Text = 'a card number got 400 and was not repeated: ' + (Get-Got $n.card_number) + $(if ($n.card_number.echoed) { ', repeated' } else { '' }) },
            @{ Ok = ($n.token_prefixed_card_number.status -eq 400 -and -not $n.token_prefixed_card_number.echoed); Text = 'a tok_-prefixed card number got 400 and was not repeated: ' + (Get-Got $n.token_prefixed_card_number) + $(if ($n.token_prefixed_card_number.echoed) { ', repeated' } else { '' }) },
            @{ Ok = ($o.status -eq 200 -and $o.verdict -eq 'REVIEW' -and $o.cold_start); Text = "another client's request for this card got REVIEW with cold_start_no_history: " + $otherGot }
        )

        # 5. The summary (SM-PS-005). The journal check above is the first.
        $total = $checks.Count + 1
        $bad = 0
        foreach ($check in $checks) {
            if ($check.Ok) { Write-Output ('PASS  ' + $check.Text) }
            else { Write-Output ('FAIL  ' + $check.Text); $bad++ }
        }
        if ($bad -eq 0) {
            Write-Output ([string]::Format($invariant, 'RESULT: PASS ({0} of {0} checks)', $total))
        }
        else {
            Write-Output ([string]::Format($invariant, 'RESULT: FAIL ({0} of {1} checks failed)', $bad, $total))
            $code = 1
        }
    } while ($false)
}
catch {
    # The error's type, and for a missing command its name (a name in this script, never something typed).
    $what = $_.Exception.GetType().FullName
    if ($_.Exception -is [System.Management.Automation.CommandNotFoundException]) { $what += ': ' + $_.Exception.CommandName }
    Write-Output ("Can't run: the harness stopped on an error it didn't expect (" + $what + ').')
    $code = 2
}
finally {
    if (Test-Path -LiteralPath $work) { Remove-Item -LiteralPath $work -Recurse -Force }
}
exit $code
