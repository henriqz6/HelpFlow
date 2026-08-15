@echo off
title HelpFlow
cd /d "%~dp0"
where docker >nul 2>nul
if errorlevel 1 (
  echo Docker Desktop nao foi encontrado. Instale e abra o programa.
  pause
  exit /b 1
)
docker info >nul 2>nul
if errorlevel 1 (
  echo Abra o Docker Desktop e aguarde ele ficar pronto.
  pause
  exit /b 1
)
echo Iniciando o HelpFlow. O primeiro inicio pode demorar alguns minutos...
docker compose up --build
if errorlevel 1 echo Ocorreu um erro. Copie a mensagem acima para solicitar ajuda.
pause
