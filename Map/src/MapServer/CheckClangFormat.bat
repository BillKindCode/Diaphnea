@echo off
setlocal

where clang-format >nul 2>&1
if errorlevel 1 (
    echo Error: clang-format not found in PATH.
	pause
    exit /b 1
)

set "result=0"

for /R "%~dp0" %%F in (*.h *.cpp) do (
    clang-format --dry-run --Werror "%%F"
    if errorlevel 1 set "result=1"
)

echo.
if "%result%"=="0" (
    echo All files are correctly formatted.
) else (
    echo Formatting violations detected.
)

pause
exit /b %result%