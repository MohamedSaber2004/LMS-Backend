param(
    [string]$RepoRoot = (Split-Path $PSScriptRoot -Parent),
    [string]$ConnectionString,
    [switch]$Apply
)

$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrWhiteSpace($ConnectionString)) {
    $settingsPath = Join-Path $RepoRoot 'LMS.API/appsettings.Development.json'
    $settings = Get-Content $settingsPath -Raw | ConvertFrom-Json
    $ConnectionString = $settings.ConnectionStrings.LMSConnectionString
    if ([string]::IsNullOrWhiteSpace($ConnectionString)) {
        $ConnectionString = $settings.ConnectionStrings.DefaultConnection
    }
}

$seederPath = Join-Path $RepoRoot 'LMS.Persistence/Seeding/CountrySeeder.cs'
$seeder = Get-Content $seederPath -Raw
$pairs = [regex]::Matches(
    $seeder,
    'CountryEnName = "(?<name>[^"]+)", Code = "(?<code>[^"]+)", TimezoneId = "(?<tz>[^"]+)"')

if ($pairs.Count -eq 0) {
    throw "No CountryEnName/TimezoneId pairs found in $seederPath."
}

$connection = New-Object System.Data.SqlClient.SqlConnection $ConnectionString
$connection.Open()

try {
    $countCommand = $connection.CreateCommand()
    $countCommand.CommandText = "SELECT COUNT(*) FROM Countries WHERE TimezoneId IS NULL OR LTRIM(RTRIM(TimezoneId)) = ''"
    $missingBefore = [int]$countCommand.ExecuteScalar()

    Write-Host ("Countries missing TimezoneId before: {0}" -f $missingBefore)
    Write-Host ("Seeder pairs loaded: {0}" -f $pairs.Count)

    $affected = 0

    foreach ($pair in $pairs) {
        $name = $pair.Groups['name'].Value
        $tz = $pair.Groups['tz'].Value
        $filter = "CountryEnName = @name AND (TimezoneId IS NULL OR LTRIM(RTRIM(TimezoneId)) = '')"

        $command = $connection.CreateCommand()
        if ($Apply) {
            $command.CommandText = "UPDATE Countries SET TimezoneId = @tz WHERE $filter"
            [void]$command.Parameters.AddWithValue('@tz', $tz)
        }
        else {
            $command.CommandText = "SELECT COUNT(*) FROM Countries WHERE $filter"
        }
        [void]$command.Parameters.AddWithValue('@name', $name)

        if ($Apply) {
            $rows = $command.ExecuteNonQuery()
        }
        else {
            $rows = [int]$command.ExecuteScalar()
        }

        if ($rows -gt 0) {
            $affected += $rows
            Write-Host ("{0} -> {1} ({2} row(s))" -f $name, $tz, $rows)
        }
    }

    $countCommand = $connection.CreateCommand()
    $countCommand.CommandText = "SELECT COUNT(*) FROM Countries WHERE TimezoneId IS NULL OR LTRIM(RTRIM(TimezoneId)) = ''"
    $missingAfter = [int]$countCommand.ExecuteScalar()

    if ($Apply) {
        Write-Host ("Rows updated: {0}. Countries missing TimezoneId after: {1}" -f $affected, $missingAfter)
    }
    else {
        Write-Host ("Dry run: {0} row(s) would be filled. Re-run with -Apply to write. Still missing afterwards: {1}" -f $affected, ($missingBefore - $affected))
    }
}
finally {
    $connection.Close()
}
