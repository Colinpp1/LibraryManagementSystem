#!/usr/bin/env pwsh
# Library Management System - Quick Start Script
# This script starts both the backend API and frontend Angular app

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Library Management System - Quick Start" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Starting application..." -ForegroundColor Green
Write-Host ""

# Start Backend API
Write-Host "Starting Backend API..." -ForegroundColor Yellow
$apiPath = Join-Path $PSScriptRoot "LibraryManagementSystem.API"
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$apiPath'; dotnet restore; dotnet run" -WindowStyle Normal

Write-Host "Waiting for API to initialize..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# Start Frontend
Write-Host "Starting Angular Frontend..." -ForegroundColor Yellow
$frontendPath = Join-Path $PSScriptRoot "LibraryManagementSystem.Frontend"
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$frontendPath'; npm install; npx ng serve --open" -WindowStyle Normal

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Application Starting!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Backend API will be available at: https://localhost:61227" -ForegroundColor Cyan
Write-Host "Frontend will be available at: http://localhost:4200" -ForegroundColor Cyan
Write-Host ""
Write-Host "Two terminal windows will open:" -ForegroundColor Yellow
Write-Host "  1. Backend API (keep this running)" -ForegroundColor Yellow
Write-Host "  2. Angular Frontend (keep this running)" -ForegroundColor Yellow
Write-Host ""
Write-Host "Press any key to exit this window..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
