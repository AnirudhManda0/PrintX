# test-ping.ps1 — Quick PING smoke test for the pipe server
$ErrorActionPreference = 'Stop'

$pipe = New-Object System.IO.Pipes.NamedPipeClientStream('.', 'PrintXServicePipe', [System.IO.Pipes.PipeDirection]::InOut)
Write-Host "Connecting to pipe..."
$pipe.Connect(5000)
Write-Host "Connected."

$writer = New-Object System.IO.StreamWriter($pipe)
$writer.AutoFlush = $true
$reader = New-Object System.IO.StreamReader($pipe)

$json = '{"CommandType":"PING","Payload":""}'
Write-Host "Sending: $json"
$writer.WriteLine($json)
Write-Host "Sent. Reading response..."

$response = $reader.ReadLine()
Write-Host "PING response: $response"

$pipe.Dispose()
Write-Host "Done."
