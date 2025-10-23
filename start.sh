#!/bin/bash
# Library Management System - Quick Start Script
# This script starts both the backend API and frontend Angular app

echo "========================================"
echo "Library Management System - Quick Start"
echo "========================================"
echo ""

echo "Starting application..."
echo ""

# Start Backend API
echo "Starting Backend API..."
cd LibraryManagementSystem.API || exit
gnome-terminal -- bash -c "dotnet restore; dotnet run; exec bash" &
cd ..

echo "Waiting for API to initialize..."
sleep 5

# Start Frontend
echo "Starting Angular Frontend..."
cd LibraryManagementSystem.Frontend || exit
gnome-terminal -- bash -c "npm install; npx ng serve --open; exec bash" &
cd ..

echo ""
echo "========================================"
echo "Application Starting!"
echo "========================================"
echo ""
echo "Backend API will be available at: https://localhost:61227"
echo "Frontend will be available at: http://localhost:4200"
echo ""
echo "Two terminal windows will open:"
echo "  1. Backend API (keep this running)"
echo "  2. Angular Frontend (keep this running)"
echo ""
