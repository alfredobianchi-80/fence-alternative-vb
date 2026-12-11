@echo off
rem Compila Fence Alternative VB e mette il risultato nella cartella "release".
rem Richiede .NET 8 SDK (https://dotnet.microsoft.com/download/dotnet/8.0).
rem
rem   build.cmd            -> exe piccolo, richiede ".NET 8 Desktop Runtime" installato
rem   build.cmd autonomo   -> exe unico che funziona anche senza .NET installato (circa 50-60 MB)

setlocal
cd /d "%~dp0"

if /i "%~1"=="autonomo" (
    dotnet publish src\FenceAlternativeVB\FenceAlternativeVB.vbproj -c Release -r win-x64 --self-contained true ^
        -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
        -o release
) else (
    dotnet publish src\FenceAlternativeVB\FenceAlternativeVB.vbproj -c Release -r win-x64 --self-contained false ^
        -p:PublishSingleFile=true -o release
)
if errorlevel 1 (
    echo.
    echo Compilazione non riuscita.
    exit /b 1
)
echo.
echo Fatto: release\FenceAlternativeVB.exe
pause