@echo off
setlocal enabledelayedexpansion

echo Foster Shader Compiler
echo =====================

:: Create Compiled directory if it doesn't exist
if not exist "Compiled" mkdir "Compiled"

:: Check if any .hlsl files exist
set found_files=0

for %%f in ("*.hlsl") do (
    set found_files=1
    set filename=%%~nf
    
    echo.
    echo Processing: %%f
    
    :: Compile vertex stage
    echo   Compiling vertex stage...
    shadercross "%%f" -s HLSL -d SPIRV -t vertex -e vertex_main -o "Compiled\!filename!.vertex.spv"
    if not errorlevel 1 (
        shadercross "Compiled\!filename!.vertex.spv" -s SPIRV -d MSL -t vertex -e vertex_main -o "Compiled\!filename!.vertex.msl"
        shadercross "Compiled\!filename!.vertex.spv" -s SPIRV -d DXIL -t vertex -e vertex_main -o "Compiled\!filename!.vertex.dxil"
    )
    
    :: Compile fragment stage
    echo   Compiling fragment stage...
    shadercross "%%f" -s HLSL -d SPIRV -t fragment -e fragment_main -o "Compiled\!filename!.fragment.spv"
    if not errorlevel 1 (
        shadercross "Compiled\!filename!.fragment.spv" -s SPIRV -d MSL -t fragment -e fragment_main -o "Compiled\!filename!.fragment.msl"
        shadercross "Compiled\!filename!.fragment.spv" -s SPIRV -d DXIL -t fragment -e fragment_main -o "Compiled\!filename!.fragment.dxil"
    )
)

if !found_files! == 0 (
    echo No .hlsl files found in current directory
) else (
    echo.
    echo =====================
    echo Shader compilation completed!
    echo Check the 'Compiled' directory for output files.
)

pause