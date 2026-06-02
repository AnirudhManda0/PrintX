$outDir = 'D:\PrintX\src\PrintXCore\bin\Debug'
$testDir = 'D:\PrintX\tools\phase3-validation'
$dbPath = Join-Path $testDir 'printx.db'

New-Item -ItemType Directory -Path $testDir -Force | Out-Null
if (Test-Path $dbPath) {
    Remove-Item -LiteralPath $dbPath -Force
}

[System.Reflection.Assembly]::LoadFrom((Join-Path $outDir 'System.Data.SQLite.dll')) | Out-Null
[System.Reflection.Assembly]::LoadFrom((Join-Path $outDir 'PrintXCore.dll')) | Out-Null

$db = New-Object PrintXCore.Database($dbPath)
$db.Initialize()

$job = New-Object PrintXCore.PrintJob
$job.OperatorId = 'ADMIN'
$job.ComputerName = 'CLIENT-PC-01'
$job.PrinterName = 'Epson L355'
$job.DocumentName = 'sample.pdf'
$job.SourceJobKey = 'epson-l355-1001'
$job.Pages = 5
$job.PrintType = 'black_and_white'
$job.PaperSize = 'A4'
$job.PricePerPage = [decimal]2.0
$job.TotalCost = [PrintXCore.BillingEngine]::CalculateCost($job.Pages, [decimal]2.0)
$job.Timestamp = [datetime]::Parse('2026-04-18 11:55:00')

$insertedId = $db.AddPrintJob($job)
$items = $db.ListPrintJobs()

$conn = New-Object System.Data.SQLite.SQLiteConnection("Data Source=$dbPath;Version=3;")
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;"
$reader = $cmd.ExecuteReader()
$tables = New-Object System.Collections.Generic.List[string]
while ($reader.Read()) {
    [void]$tables.Add($reader.GetString(0))
}
$reader.Close()
$conn.Close()

[pscustomobject]@{
    database_exists = (Test-Path $dbPath)
    inserted_id = $insertedId
    rows_returned = $items.Count
    first_printer = $(if ($items.Count -gt 0) { $items[0].PrinterName } else { '' })
    first_pages = $(if ($items.Count -gt 0) { $items[0].Pages } else { 0 })
    first_total_cost = $(if ($items.Count -gt 0) { $items[0].TotalCost } else { 0 })
    billing_result = [PrintXCore.BillingEngine]::CalculateCost(5, [decimal]2.0)
    tables = ($tables -join ', ')
} | Format-List
