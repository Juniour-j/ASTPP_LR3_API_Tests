@echo off
rem Запуск тестів із записом повного журналу у файл testrun.txt
rem та машинного звіту testrun.trx — матеріали для звіту з ЛР3.
chcp 65001 > nul
cd /d "%~dp0"
dotnet test --logger "console;verbosity=detailed" --logger "trx;LogFileName=testrun.trx" > testrun.txt 2>&1
echo Журнал збережено у testrun.txt
pause
