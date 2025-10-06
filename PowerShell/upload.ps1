$file = "C:\path\to\your\bin\Release\CTL4XTENDER.cpz"
$ip = "10.12.50.218"
$slotNumber = 1
$username = "admin"
$password = "password"

Send-CrestronProgram -Device $ip -LocalFile $file -Password $password -ProgramSlot $slotNumber -Secure -Username $username

