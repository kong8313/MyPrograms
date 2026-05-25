if exist "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Enterprise\Common7\Tools\VsDevCmd.bat" (
call "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Enterprise\Common7\Tools\VsDevCmd.bat"
) else if exist "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\BuildTools\Common7\Tools\VsDevCmd.bat" (
call "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\BuildTools\Common7\Tools\VsDevCmd.bat" 
) else call "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Professional\Common7\Tools\VsDevCmd.bat"

if "%1"=="" goto end
powershell -Command "(gc %CD%\Invoicing_Transactions\Properties\AssemblyInfo.cs) -replace 'AssemblyVersion\(\"".*?\""', 'AssemblyVersion(\""%1\""' | Out-File %CD%\Invoicing_Transactions\Properties\AssemblyInfo.cs"
powershell -Command "(gc %CD%\Invoicing_Transactions\Properties\AssemblyInfo.cs) -replace 'AssemblyFileVersion\(\"".*?\""', 'AssemblyFileVersion(\""%1\""' | Out-File %CD%\Invoicing_Transactions\Properties\AssemblyInfo.cs"
:end

msbuild.exe "%CD%\Invoicing_Transactions.sln" /p:Platform=x86

del %CD%\Invoicing_Transactions\x86\bin\Debug\Invoicing_Transactions.zip
call %CD%\_3rdpart\7z\7z.exe a -tzip %CD%\Invoicing_Transactions\bin\x86\Debug\Invoicing_Transactions.zip %CD%\Invoicing_Transactions\bin\x86\Debug\*.*

