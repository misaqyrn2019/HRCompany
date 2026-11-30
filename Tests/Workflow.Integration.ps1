param([switch]$SkipBuild)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$apiDirectory = Join-Path $root 'API/HRCompany.API'
$apiAssembly = Join-Path $apiDirectory 'bin/Debug/net10.0/HRCompany.API.dll'
$backup = (Resolve-Path (Join-Path $root '../database.bak')).Path.Replace("'", "''")
$fixture = 'HRCompany_WorkflowTest_' + [guid]::NewGuid().ToString('N').Substring(0, 12)
$out = Join-Path $PSScriptRoot "$fixture.out"
$err = Join-Path $PSScriptRoot "$fixture.err"
$password = [guid]::NewGuid().ToString('N')
$fixtureCreated = $false
$apiProcess = $null
$connection = 'ConnectionStrings__HRCompanyConnectionString'
$envNames = $connection, 'ASPNETCORE_ENVIRONMENT', 'ASPNETCORE_HTTPS_PORT', 'DOTNET_ENVIRONMENT', 'Jwt__Key'
$savedEnv = @{}

function Invoke-Sql([string]$Database, [string]$Query) {
    $result = & sqlcmd -S lpc:localhost -E -C -b -h -1 -W -d $Database -Q "SET NOCOUNT ON; $Query"
    if ($LASTEXITCODE -ne 0) { throw "SQL command failed for $Database" }
    $result
}

function Start-Api {
    foreach ($name in $envNames) { $savedEnv[$name] = [Environment]::GetEnvironmentVariable($name, 'Process') }
    try {
        [Environment]::SetEnvironmentVariable($connection, "Server=lpc:localhost;Database=$fixture;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;", 'Process')
        $env:ASPNETCORE_ENVIRONMENT = 'Development'
        $env:DOTNET_ENVIRONMENT = 'Development'
        $env:ASPNETCORE_HTTPS_PORT = $null
        $env:Jwt__Key = [guid]::NewGuid().ToString('N') + [guid]::NewGuid().ToString('N')
        Start-Process dotnet -ArgumentList "`"$apiAssembly`" --urls $baseUrl" -WorkingDirectory $apiDirectory -WindowStyle Hidden -RedirectStandardOutput $out -RedirectStandardError $err -PassThru
    } finally {
        foreach ($name in $envNames) { [Environment]::SetEnvironmentVariable($name, $savedEnv[$name], 'Process') }
    }
}

function Invoke-Endpoint {
    param([string]$Method, [string]$Path, [string]$Token, $Body, [int]$Status = 200)
    $options = @{ Uri = "$baseUrl/api/$Path"; Method = $Method; UseBasicParsing = $true; TimeoutSec = 15 }
    if ($Token) { $options.Headers = @{ Authorization = "Bearer $Token" } }
    if ($null -ne $Body) {
        $options.ContentType = 'application/json; charset=utf-8'
        $options.Body = ConvertTo-Json -InputObject $Body -Depth 6 -Compress
    }
    $content = $null
    try {
        $response = Invoke-WebRequest @options
        $actualStatus = [int]$response.StatusCode
        $content = $response.Content
    } catch [Net.WebException] {
        if (-not $_.Exception.Response) { throw }
        $actualStatus = [int]$_.Exception.Response.StatusCode
        $content = $_.ErrorDetails.Message
    }
    if ($actualStatus -ne $Status) { throw "$Method /api/$Path returned $actualStatus, expected $Status. $content" }
    if ($Status -lt 300 -and $content) {
        $decoded = ConvertFrom-Json -InputObject $content
        Write-Output $decoded
    }
}

function Assert-Equal($Expected, $Actual, [string]$Message) {
    if ($Actual -ne $Expected) { throw "$Message (expected $Expected, got $Actual)" }
}

function Get-Token([string]$UserName) {
    $token = (Invoke-Endpoint Post 'LoginServices/AccessToken' -Body @{ userName = $UserName; password = $password }).accessToken
    if (-not $token) { throw "Access token missing for $UserName" }
    $token
}

function Wait-Api {
    for ($attempt = 0; $attempt -lt 35 -and -not $apiProcess.HasExited; $attempt++) {
        try {
            $null = Invoke-WebRequest "$baseUrl/swagger/v1/swagger.json" -UseBasicParsing -TimeoutSec 1
            return
        } catch [Net.WebException] { Start-Sleep -Milliseconds 250 }
    }
    Get-Content -LiteralPath $out, $err -Tail 20
    throw 'Isolated API did not start'
}

function Stop-Api {
    if ($apiProcess -and -not $apiProcess.HasExited) {
        Stop-Process -Id $apiProcess.Id
        $apiProcess.WaitForExit()
    }
}

function New-Request([int]$Kind, [string]$StartAt, [string]$EndAt, [int]$Minutes, [string]$Token = $staff) {
    $body = @{ kind = $Kind; startAt = $StartAt; description = "Integration case $Kind" }
    if ($EndAt) { $body.endAt = $EndAt }
    if ($Minutes) { $body.minutes = $Minutes }
    $result = Invoke-Endpoint Post 'workflow/requests' $Token $body
    Assert-Equal 1 $result.status 'New requests enter the manager queue'
    $result
}

function Invoke-Review([string]$Stage, [int]$Id, [string]$Token, [bool]$Approved, [int]$ExpectedHttp = 200) {
    Invoke-Endpoint Post "workflow/requests/$Id/$Stage-review" $Token @{ approved = $Approved; description = "Integration $Stage decision" } $ExpectedHttp
}

function Complete-Request([int]$Id) {
    Assert-Equal 2 (Invoke-Review manager $Id $manager $true).status 'Manager forwards to HR'
    Assert-Equal 3 (Invoke-Review admin $Id $admin $true).status 'HR grants final approval'
}

function Get-Day([string]$Date, [string]$Token = $staff) {
    $rows = @(Invoke-Endpoint Get "worktime/days?from=$Date&to=$Date" $Token)
    Assert-Equal 1 $rows.Count "Exactly one worktime row for $Date"
    $rows[0]
}

function Add-Punch([string]$Timestamp, [int]$PersonnelId = $staffId) {
    $null = Invoke-Endpoint Post 'InOutTime/admin' $admin @{ idPersonnel = $PersonnelId; dateTime = $Timestamp }
}

if (-not $SkipBuild) {
    & dotnet build (Join-Path $apiDirectory 'HRCompany.API.csproj')
    if ($LASTEXITCODE -ne 0) { throw 'API build failed' }
}

try {
    $dataPath = (Invoke-Sql master "SELECT CONVERT(nvarchar(4000), SERVERPROPERTY('InstanceDefaultDataPath'));").Trim()
    $logPath = (Invoke-Sql master "SELECT CONVERT(nvarchar(4000), SERVERPROPERTY('InstanceDefaultLogPath'));").Trim()
    $mdf = (Join-Path $dataPath "$fixture.mdf").Replace("'", "''")
    $ldf = (Join-Path $logPath "${fixture}_log.ldf").Replace("'", "''")
    Invoke-Sql master "IF DB_ID(N'$fixture') IS NOT NULL THROW 51000, 'Fixture already exists', 1;"
    $fixtureCreated = $true
    Invoke-Sql master @"
RESTORE DATABASE [$fixture] FROM DISK = N'$backup'
WITH MOVE N'HRCompany' TO N'$mdf', MOVE N'HRCompany_log' TO N'$ldf', RECOVERY;
"@

    $listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
    $listener.Start()
    try { $baseUrl = "http://127.0.0.1:$($listener.LocalEndpoint.Port)" } finally { $listener.Stop() }
    $apiProcess = Start-Api
    Wait-Api

    $ruleId = [int](Invoke-Sql $fixture @"
INSERT dbo.UserRule (RuleName, TimeStart, TimeEnd, OverTime, AttendanceonThursday, AttendanceonFriday)
VALUES (N'Workflow test', '08:00', '16:00', 1, 0, 0);
DECLARE @RuleId int = SCOPE_IDENTITY();
INSERT dbo.Personnel ([Name], Family, UserName, [Password], Enable, IsAdmin, IdUserRule, CreatedAt)
VALUES (N'Test', N'Administrator', N'workflow-test-admin', N'$password', 1, 1, @RuleId, '20261024'),
       (N'Test', N'Manager', N'workflow-test-manager', N'$password', 1, 0, @RuleId, '20261024'),
       (N'Test', N'Unrelated', N'workflow-test-unrelated', N'$password', 1, 0, NULL, '20260321');
SELECT @RuleId;
"@)
    $admin = Get-Token 'workflow-test-admin'
    $null = Invoke-Endpoint Get 'workflow/mine' -Status 401
    $manager = Get-Token 'workflow-test-manager'
    $outsider = Get-Token 'workflow-test-unrelated'
    $managerId = (Invoke-Endpoint Get 'InOutTime/me' $manager).id
    $personnelBody = @{ name = 'Test'; family = 'Employee'; userName = 'workflow-test-employee'; password = $password; managerId = $managerId; idUserRule = $ruleId }
    $null = Invoke-Endpoint Post 'workflow/personnel' $manager $personnelBody 403
    $null = Invoke-Endpoint Post 'workflow/personnel' $admin $personnelBody
    $staff = Get-Token 'workflow-test-employee'
    $staffId = [int](Invoke-Endpoint Get 'InOutTime/me' $staff).id
    Assert-Equal $true (Invoke-Endpoint Get 'InOutTime/me' $manager).isManager 'Direct-report assignment activates manager profile'
    Invoke-Sql $fixture "UPDATE dbo.Personnel SET CreatedAt = '20261024' WHERE Id = $staffId AND UserName = N'workflow-test-employee';"
    $defaultDays = @(Invoke-Endpoint Get 'worktime/days?from=2026-11-24&to=2026-11-25' $outsider)
    Assert-Equal 2 $defaultDays.Count 'Default schedule returns both days'
    Assert-Equal 540 $defaultDays[0].requiredMinutes 'Default Tuesday shift requires nine hours'
    Assert-Equal 480 $defaultDays[1].requiredMinutes 'Default Wednesday shift requires eight hours'
    Write-Output 'PASS login, anonymous rejection, and admin-only personnel creation'

    $month = '2026-10-31'
    $balancePath = "worktime/balance?date=$month"
    $policyPath = "worktime/policy?date=$month"
    $policy = @{ monthlyLeaveMinutes = 60; overtimeLimitMinutes = 30; flexMinutes = 60; dailyWorkMinutes = 540; wednesdayWorkMinutes = 480; monthlyRegularMinutes = 10560 }
    $null = Invoke-Endpoint Put $policyPath $staff $policy 403
    $null = Invoke-Endpoint Put $policyPath $admin $policy
    Assert-Equal 60 (Invoke-Endpoint Get 'worktime/policy?date=2026-10-24' $staff).monthlyLeaveMinutes 'Policy applies to the whole Persian month'
    $initial = Invoke-Endpoint Get $balancePath $staff
    Assert-Equal 60 $initial.monthBalanceMinutes 'Positive initial monthly balance'
    Assert-Equal 60 $initial.availableLeaveMinutes 'Positive initial available leave'
    $null = Invoke-Endpoint Post 'workflow/requests' $staff @{ kind = 2; startAt = '2026-10-24T00:00:00'; description = 'Exceeds accrued quota' } 409

    $extra = New-Request 6 '2026-10-31T00:00:00' -Minutes 480
    $null = Invoke-Review admin $extra.id $admin $true 409
    $null = Invoke-Review manager $extra.id $outsider $true 403
    $null = Invoke-Review manager $extra.id $staff $true 403
    Assert-Equal 1 @((Invoke-Endpoint Get 'workflow/inbox' $manager) | Where-Object id -eq $extra.id).Count 'Assigned manager can see request'
    Assert-Equal 0 @((Invoke-Endpoint Get 'workflow/inbox' $outsider) | Where-Object id -eq $extra.id).Count 'Unrelated account cannot see request'
    Assert-Equal 0 @((Invoke-Endpoint Get 'workflow/mine' $outsider) | Where-Object id -eq $extra.id).Count 'Unrelated account cannot read request as its own'
    Assert-Equal 2 (Invoke-Review manager $extra.id $manager $true).status 'Manager forwards allowance to HR'
    Assert-Equal 60 (Invoke-Endpoint Get $balancePath $staff).availableLeaveMinutes 'Partial approval has no effect on leave availability'
    $null = Invoke-Review admin $extra.id $manager $true 403
    Assert-Equal 3 (Invoke-Review admin $extra.id $admin $true).status 'HR grants allowance'
    $null = Invoke-Review admin $extra.id $admin $true 409
    Assert-Equal 540 (Invoke-Endpoint Get $balancePath $staff).availableLeaveMinutes 'Granted allowance raises only available leave'
    Assert-Equal 60 (Invoke-Endpoint Get $balancePath $staff).monthBalanceMinutes 'Allowance does not mint leave credit'
    Write-Output 'PASS two-stage approval, authorization, inbox isolation, allowance, and replay rejection'

    Add-Punch '2026-10-25T08:00:00'
    Add-Punch '2026-10-25T15:00:00'
    Add-Punch '2026-10-27T08:00:00'
    Add-Punch '2026-10-27T15:00:00'
    Add-Punch '2026-10-28T08:00:00'
    Add-Punch '2026-10-31T08:00:00'
    Add-Punch '2026-10-31T18:00:00'
    Add-Punch '2026-11-03T09:00:00'
    Add-Punch '2026-11-03T18:00:00'
    Add-Punch '2026-11-04T09:00:00'
    Add-Punch '2026-11-04T17:00:00'
    Assert-Equal $false (Get-Day '2026-10-28').complete 'Unpaired attendance is incomplete'

    $dailyLeave = New-Request 2 '2026-10-24T00:00:00'
    Complete-Request $dailyLeave.id
    $hourlyLeave = New-Request 3 '2026-10-25T15:00:00' '2026-10-25T16:00:00'
    $null = Invoke-Endpoint Post 'workflow/requests' $staff @{ kind = 5; startAt = '2026-10-25T15:30:00'; endAt = '2026-10-25T16:00:00'; description = 'Overlapping mission' } 409
    Complete-Request $hourlyLeave.id
    $dailyMission = New-Request 4 '2026-10-26T00:00:00'
    Complete-Request $dailyMission.id
    $hourlyMission = New-Request 5 '2026-10-27T15:00:00' '2026-10-27T16:00:00'
    Complete-Request $hourlyMission.id
    $correction = New-Request 1 '2026-10-28T16:00:00'
    Assert-Equal 2 (Invoke-Review manager $correction.id $manager $true).status 'Manager forwards correction'
    Assert-Equal $false (Get-Day '2026-10-28').complete 'Manager approval has no immediate attendance effect'
    Assert-Equal 3 (Invoke-Review admin $correction.id $admin $true).status 'HR applies correction'

    foreach ($date in '2026-10-24', '2026-10-25', '2026-10-26', '2026-10-27', '2026-10-28') {
        $day = Get-Day $date
        Assert-Equal 480 $day.creditedMinutes "Daily required time covered on $date"
        Assert-Equal 0 $day.missingMinutes "No remaining shortfall on $date"
    }
    $fixed = Get-Day '2026-10-28'
    Assert-Equal $true $fixed.complete 'Final correction completes attendance'
    Assert-Equal 480 $fixed.workedMinutes 'Final correction produces an eight-hour attendance pair'
    Assert-Equal 2 @($fixed.punches).Count 'Final correction adds one punch'
    Write-Output 'PASS daily and hourly leave, daily and hourly mission, and final attendance correction'

    $balance = Invoke-Endpoint Get $balancePath $staff
    Assert-Equal -480 $balance.monthBalanceMinutes 'Used allowance results in negative monthly balance'
    Assert-Equal ($initial.yearBalanceMinutes - 540) $balance.yearBalanceMinutes 'Approved leave lowers annual balance by exact minutes'
    Assert-Equal 0 $balance.availableLeaveMinutes 'Approved leave exhausts allowance and balance'
    Assert-Equal 180 $balance.earnedOvertimeMinutes 'Overtime earns time beyond the scheduled shift'
    Assert-Equal 30 $balance.creditedOvertimeMinutes 'Monthly overtime cap is applied'
    Assert-Equal 30 (Get-Day '2026-10-31').creditedOvertimeMinutes 'Single-day traffic view uses the same cap'
    Assert-Equal 0 (Get-Day '2026-11-03').creditedOvertimeMinutes 'Later single-day traffic cannot reuse the monthly cap'
    Assert-Equal 0 (Get-Day '2026-11-04').missingMinutes 'A full shift starting within flex time has no shortfall'
    $following = Invoke-Endpoint Get 'worktime/balance?date=2026-11-25' $staff
    $followingPolicy = Invoke-Endpoint Get 'worktime/policy?date=2026-11-25' $staff
    Assert-Equal ($followingPolicy.monthlyLeaveMinutes - 480) $following.monthBalanceMinutes 'Negative balance carries into the following Persian month'
    Write-Output 'PASS positive and negative monthly balance, annual usage, carry, and overtime cap'

    $managerRejected = New-Request 4 '2026-11-01T00:00:00'
    Assert-Equal 4 (Invoke-Review manager $managerRejected.id $manager $false).status 'Manager rejection is terminal'
    $null = Invoke-Review admin $managerRejected.id $admin $true 409
    $hrRejected = New-Request 4 '2026-11-02T00:00:00'
    Assert-Equal 2 (Invoke-Review manager $hrRejected.id $manager $true).status 'Manager forwards second request'
    Assert-Equal 5 (Invoke-Review admin $hrRejected.id $admin $false).status 'HR rejection is terminal'
    Assert-Equal 480 (Get-Day '2026-11-01').missingMinutes 'Manager-rejected mission grants no credit'
    Assert-Equal 480 (Get-Day '2026-11-02').missingMinutes 'HR-rejected mission grants no credit'
    Write-Output 'PASS manager and HR rejection leave attendance unchanged'

    $outsiderId = [int](Invoke-Endpoint Get 'InOutTime/me' $outsider).id
    $assignmentPath = "workflow/personnel/$outsiderId/manager"
    $null = Invoke-Endpoint Put $assignmentPath $manager @{ managerId = $managerId } 403
    $null = Invoke-Endpoint Put $assignmentPath $admin @{ managerId = $outsiderId } 400
    Assert-Equal $managerId (Invoke-Endpoint Put $assignmentPath $admin @{ managerId = $managerId }).managerId 'Admin can assign manager to existing employee'
    $defaultShiftLeave = New-Request 2 '2026-11-22T00:00:00' -Token $outsider
    Assert-Equal 480 $defaultShiftLeave.minutes 'Nine-hour shift debits an eight-hour leave day'
    Assert-Equal 480 $dailyLeave.minutes 'Eight-hour shift debits the same amount'
    Complete-Request $defaultShiftLeave.id
    Assert-Equal 540 (Get-Day '2026-11-22' $outsider).creditedMinutes 'Approved daily leave covers the entire nine-hour shift'
    Assert-Equal 0 $followingPolicy.overtimeLimitMinutes 'Overtime defaults to zero without a monthly policy'

    $regularCapPolicy = @{ monthlyLeaveMinutes = $followingPolicy.monthlyLeaveMinutes; overtimeLimitMinutes = 0; flexMinutes = 60; dailyWorkMinutes = 540; wednesdayWorkMinutes = 480; monthlyRegularMinutes = 600 }
    $null = Invoke-Endpoint Put 'worktime/policy?date=2026-11-25' $admin $regularCapPolicy
    Add-Punch '2026-11-23T08:00:00' $outsiderId
    Add-Punch '2026-11-23T17:00:00' $outsiderId
    $overflow = Get-Day '2026-11-23' $outsider
    Assert-Equal 540 $overflow.workedMinutes 'Actual work stays intact after reaching the monthly regular cap'
    Assert-Equal 60 $overflow.creditedMinutes 'Only the remaining sixty minutes count as regular time'
    Assert-Equal 480 $overflow.earnedOvertimeMinutes 'Time beyond the monthly regular cap becomes earned overtime'
    Assert-Equal 0 $overflow.creditedOvertimeMinutes 'Overtime credit follows the configured zero cap'
    Write-Output 'PASS manager assignment, default schedule, fixed daily leave debit, and monthly regular cap overflow'

    $persianCalendar = [Globalization.PersianCalendar]::new()
    $zeroLeavePolicy = @{ monthlyLeaveMinutes = 0; overtimeLimitMinutes = 0; flexMinutes = 60; dailyWorkMinutes = 540; wednesdayWorkMinutes = 480; monthlyRegularMinutes = 10560 }
    foreach ($persianMonth in 9..12) {
        $date = $persianCalendar.ToDateTime(1405, $persianMonth, 1, 0, 0, 0, 0).ToString('yyyy-MM-dd')
        $null = Invoke-Endpoint Put "worktime/policy?date=$date" $admin $zeroLeavePolicy
    }
    $yearEndDate = $persianCalendar.ToDateTime(1405, 12, 1, 0, 0, 0, 0).ToString('yyyy-MM-dd')
    $nextYearDate = $persianCalendar.ToDateTime(1406, 1, 1, 0, 0, 0, 0).ToString('yyyy-MM-dd')
    $yearEndPath = "worktime/balance?date=$yearEndDate"
    $nextYearPath = "worktime/balance?date=$nextYearDate"
    $negativeEnding = Invoke-Endpoint Get $yearEndPath $staff
    $negativeOpening = Invoke-Endpoint Get $nextYearPath $staff
    Assert-Equal -480 $negativeEnding.monthBalanceMinutes 'Old Persian year ends with eight hours of debt'
    Assert-Equal -480 ($negativeOpening.monthBalanceMinutes - $negativeOpening.monthlyLeaveMinutes) 'Entire negative balance carries into next Persian year'
    $positiveEnding = Invoke-Endpoint Get $yearEndPath $outsider
    $positiveOpening = Invoke-Endpoint Get $nextYearPath $outsider
    Assert-Equal $true ($positiveEnding.monthBalanceMinutes -gt (9 * 480)) 'Old Persian year has over nine unused leave days'
    Assert-Equal (9 * 480) ($positiveOpening.monthBalanceMinutes - $positiveOpening.monthlyLeaveMinutes) 'Positive carry is capped at nine leave days'
    Write-Output 'PASS Persian year rollover carries all debt and caps positive carry at nine days'

    Stop-Api
    $apiProcess = Start-Api
    Wait-Api
    $staff = Get-Token 'workflow-test-employee'
    Assert-Equal -480 (Invoke-Endpoint Get $balancePath $staff).monthBalanceMinutes 'Balance persists across app restart'
    Assert-Equal 480 (Get-Day '2026-10-28').workedMinutes 'Corrected punch persists across app restart'
    $history = @(Invoke-Endpoint Get 'workflow/mine' $staff)
    Assert-Equal 8 $history.Count 'All requests persist across app restart'
    Assert-Equal 3 ($history | Where-Object id -eq $correction.id).status 'Final approval persists across app restart'
    Assert-Equal 5 ($history | Where-Object id -eq $hrRejected.id).status 'HR rejection persists across app restart'
    Write-Output 'PASS workflow decisions, approved correction, and calculated balance persist across app restart'
} finally {
    try { Stop-Api } finally {
        if ($fixtureCreated) {
            Invoke-Sql master "IF DB_ID(N'$fixture') IS NOT NULL BEGIN ALTER DATABASE [$fixture] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$fixture]; END;"
        }
        foreach ($log in $out, $err) {
            if (Test-Path -LiteralPath $log) { Remove-Item -LiteralPath $log }
        }
    }
}
