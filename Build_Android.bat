@echo off
setlocal EnableDelayedExpansion
title DigiTox MVP - Android Build

echo ================================================
echo   DigiTox MVP Android APK Builder
echo ================================================
echo.

:: Unity Hub 설치 경로에서 Unity 6 자동 탐색
set UNITY_EXE=
for /d %%v in ("C:\Program Files\Unity\Hub\Editor\6*") do (
    if exist "%%v\Editor\Unity.exe" (
        set UNITY_EXE=%%v\Editor\Unity.exe
    )
)

if "%UNITY_EXE%"=="" (
    echo [오류] Unity 6 에디터를 찾을 수 없습니다.
    echo C:\Program Files\Unity\Hub\Editor\6x.x.x 폴더를 확인하세요.
    pause
    exit /b 1
)

echo [Unity] %UNITY_EXE%
echo.

:: 현재 스크립트 위치 = 프로젝트 루트
set PROJECT_PATH=%~dp0
:: 끝 슬래시 제거
if "%PROJECT_PATH:~-1%"=="\" set PROJECT_PATH=%PROJECT_PATH:~0,-1%

set OUTPUT_DIR=%PROJECT_PATH%\Builds\Android
if not exist "%OUTPUT_DIR%" mkdir "%OUTPUT_DIR%"

set APK_PATH=%OUTPUT_DIR%\DigiTox.apk

echo [프로젝트] %PROJECT_PATH%
echo [출력] %APK_PATH%
echo.
echo Android APK 빌드 시작... (수 분 소요될 수 있습니다)
echo.

"%UNITY_EXE%" ^
  -batchmode ^
  -quit ^
  -projectPath "%PROJECT_PATH%" ^
  -buildTarget Android ^
  -executeMethod BuildScript.BuildAndroid ^
  -customBuildPath "%APK_PATH%" ^
  -logFile "%OUTPUT_DIR%\build.log"

if %ERRORLEVEL%==0 (
    echo.
    echo ================================================
    echo   빌드 성공! APK 위치:
    echo   %APK_PATH%
    echo ================================================
) else (
    echo.
    echo ================================================
    echo   빌드 실패. 로그 확인:
    echo   %OUTPUT_DIR%\build.log
    echo ================================================
)

pause
