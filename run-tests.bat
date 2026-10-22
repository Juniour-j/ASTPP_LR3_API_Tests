@echo off
rem Запуск усіх тестів ЛР3 з виводом у консоль.
chcp 65001 > nul
cd /d "%~dp0"
dotnet test --logger "console;verbosity=normal"
pause
