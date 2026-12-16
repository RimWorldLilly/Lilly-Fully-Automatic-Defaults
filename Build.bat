@echo off
setlocal
cd /d "%~dp0"

set "GAME_ROOT=..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: RimWorld 1.7 Assembly-CSharp.dll was not found.
    exit /b 1
)
if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: RimWorld 1.7 UnityStubs.dll was not found.
    exit /b 1
)
if not exist "%HARMONY_PATH%" (
    echo ERROR: Harmony 3.0 for RimWorld 1.7 was not found.
    exit /b 1
)

dotnet build "Source\Lilly.FullyAutomaticDefaults.csproj" --configuration Release --nologo
if errorlevel 1 (
    echo.
    echo Build failed.
    exit /b 1
)

echo.
echo Build completed: Assemblies\Lilly.FullyAutomaticDefaults.dll
exit /b 0
