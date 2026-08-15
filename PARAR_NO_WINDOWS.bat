@echo off
title Parar HelpFlow
cd /d "%~dp0"
docker compose down
echo HelpFlow encerrado.
pause
