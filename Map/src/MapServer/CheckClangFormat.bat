@echo off
setlocal

where clang-format >nul 2>&1
if errorlevel 1 (
    echo Error: clang-format not found in PATH.
    pause
    exit /b 1
)

set "result=0"

call :CheckDirectory "%~dp0."

echo.
if "%result%"=="0" (
    echo All files are correctly formatted.
) else (
    echo Formatting violations detected.
)

pause
exit /b %result%

:CheckDirectory

for %%F in ("%~1\*.h" "%~1\*.cpp") do (
    if exist "%%F" (
        clang-format --dry-run --Werror "%%F"
        if errorlevel 1 set "result=1"
    )
)

for /D %%D in ("%~1\*") do (
    if /I not "%%~nxD"=="vcpkg_installed" (
        call :CheckDirectory "%%D"
    )
)

exit /b 0