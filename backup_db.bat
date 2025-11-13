@echo off
set BACKUP_DIR=C:\xampp\mysql\backups
set DB_USER=root
set DB_PASS=
set DB_NAME=hemms_bookshop

if not exist %BACKUP_DIR% mkdir %BACKUP_DIR%

set DATESTAMP=%DATE:~10,4%-%DATE:~4,2%-%DATE:~7,2%
set FILENAME=%BACKUP_DIR%\%DB_NAME%_%DATESTAMP%.sql

"C:\xampp\mysql\bin\mysqldump.exe" -u %DB_USER% -p%DB_PASS% %DB_NAME% > %FILENAME%
