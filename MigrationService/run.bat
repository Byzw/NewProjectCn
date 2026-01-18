@echo off
set wait_sec=5

:: 切到bat檔(自己)所在位置
cd %~dp0

MigrationService.exe 1

:: 等秒
:: ping 127.0.0.1 -n %wait_sec% > nul

:: MigrationService.exe 102
:: ping 127.0.0.1 -n %wait_sec% > nul

:: MigrationService.exe 103