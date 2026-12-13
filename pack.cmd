@echo off
setlocal

rem NOTE: do not name this variable OUTDIR - it is picked up by MSBuild as the
rem OutDir property and would redirect all build output into the package folder.
set "REPO_ROOT=%~dp0"
set "PKG_DIR=%REPO_ROOT%artifacts"

if exist "%PKG_DIR%" rmdir /s /q "%PKG_DIR%"
mkdir "%PKG_DIR%"

echo === Packing StoneToolkit libraries ===
dotnet pack "%REPO_ROOT%StoneToolkit.slnx" -c Release -p:PackageOutputPath="%PKG_DIR%" %*
if errorlevel 1 (
    echo.
    echo Pack failed.
    exit /b 1
)

echo.
echo === Packages ===
dir /b "%PKG_DIR%\*.nupkg"

endlocal
