# LIMS Development Environment Launcher
# Save this as: Start-LimsDev.ps1

param(
    [switch]$Full,      # Launch all terminals
    [switch]$React,     # Launch only React development tools
    [switch]$Backend,   # Launch only backend/solution tools
    [switch]$Help       # Show help
)

# Force the window to stay open no matter what
$ErrorActionPreference = "Continue"
$Host.UI.RawUI.WindowTitle = "LIMS Development Launcher"

# Add pause at the very beginning to ensure we can see output
Write-Host "LIMS Development Launcher Starting..." -ForegroundColor Green

# Help text
$HelpText = @"
LIMS Development Environment Launcher

Usage:
    .\Start-LimsDev.ps1 [-Full] [-React] [-Backend] [-Help]

Options:
    -Full       Launch all development terminals and tools
    -React      Launch only React development environment (VS Code + Claude Code + Terminal)
    -Backend    Launch only backend development environment (Solution Claude Code + Terminal)
    -Help       Show this help message

Examples:
    .\Start-LimsDev.ps1 -Full     # Launch everything
    .\Start-LimsDev.ps1 -React    # Launch React dev environment only
    .\Start-LimsDev.ps1 -Backend  # Launch backend tools only

"@

try {
    # Check if Windows Terminal is available
    if (-not (Get-Command "wt" -ErrorAction SilentlyContinue)) {
        Write-Host "ERROR: Windows Terminal (wt) command not found!" -ForegroundColor Red
        Write-Host "Please install Windows Terminal from the Microsoft Store" -ForegroundColor Yellow
        Read-Host "Press Enter to exit"
        exit 1
    }

    # Handle Help parameter
    if ($Help) {
        Write-Host $HelpText -ForegroundColor Cyan
        Read-Host "Press Enter to exit"
        exit 0
    }

    # Handle Full parameter
    if ($Full) {
        Write-Host "Starting Full LIMS Development Environment..." -ForegroundColor Green
        
        # React Environment
        Write-Host "Opening VS Code for React project..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - VS Code React"
        Start-Sleep 2
        
        Write-Host "Opening Claude Code for React project..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - Claude Code React"
        Start-Sleep 1
        
        Write-Host "Opening React terminal..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - React Terminal"
        Start-Sleep 1
        
        Write-Host "Opening API testing terminal..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - API Testing"
        Start-Sleep 1
        
        # Backend Environment
        Write-Host "Opening Claude Code for Solution..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - Claude Code Solution"
        Start-Sleep 1
        
        Write-Host "Opening Solution terminal..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - Solution Terminal"
        
        Write-Host @"

SUCCESS: Full development environment launched!

Terminals opened:
- VS Code (React project - native Windows)
- Claude Code (React project - WSL) 
- Claude Code (Solution - WSL)
- React Terminal (native Windows PowerShell - for npm/yarn commands)
- Solution Terminal (native Windows PowerShell - for dotnet commands)
- API Testing Terminal (native Windows PowerShell)

Quick commands for React terminal (PowerShell):
  npm start           # Start development server
  npm run build       # Build for production
  npm test            # Run tests
  npm run lint        # Run ESLint
  npm run lint:fix    # Fix ESLint errors

Quick commands for Solution terminal (PowerShell):
  dotnet build        # Build solution
  dotnet run          # Run API server
  dotnet test         # Run tests

"@ -ForegroundColor Cyan

        Read-Host "Press Enter to exit"
        exit 0
    }

    # Handle React parameter
    if ($React) {
        Write-Host "Starting React Development Environment..." -ForegroundColor Green
        
        Write-Host "Opening VS Code for React project..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - VS Code React"
        Start-Sleep 2
        
        Write-Host "Opening Claude Code for React project..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - Claude Code React"
        Start-Sleep 1
        
        Write-Host "Opening React terminal..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - React Terminal"
        Start-Sleep 1
        
        Write-Host "Opening API testing terminal..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - API Testing"
        
        Write-Host "SUCCESS: React development environment launched!" -ForegroundColor Green
        Read-Host "Press Enter to exit"
        exit 0
    }

    # Handle Backend parameter
    if ($Backend) {
        Write-Host "Starting Backend Development Environment..." -ForegroundColor Green
        
        Write-Host "Opening Claude Code for Solution..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - Claude Code Solution"
        Start-Sleep 1
        
        Write-Host "Opening Solution terminal..." -ForegroundColor Yellow
        wt new-tab --profile "LIMS Dev - Solution Terminal"
        
        Write-Host "SUCCESS: Backend development environment launched!" -ForegroundColor Green
        Read-Host "Press Enter to exit"
        exit 0
    }

    # No parameters - show interactive menu
    Write-Host $HelpText -ForegroundColor Cyan
    Write-Host ""
    Write-Host "What would you like to launch?" -ForegroundColor Yellow
    Write-Host "1. Full environment (recommended)" -ForegroundColor White
    Write-Host "2. React development only" -ForegroundColor White
    Write-Host "3. Backend development only" -ForegroundColor White
    Write-Host "4. Exit" -ForegroundColor White
    
    $choice = Read-Host "`nEnter choice (1-4)"
    
    switch ($choice) {
        "1" { 
            # Full Environment
            Write-Host "Starting Full LIMS Development Environment..." -ForegroundColor Green
            
            Write-Host "Opening VS Code for React project..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - VS Code React"
            Start-Sleep 2
            
            Write-Host "Opening Claude Code for React project..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - Claude Code React"
            Start-Sleep 1
            
            Write-Host "Opening React terminal..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - React Terminal"
            Start-Sleep 1
            
            Write-Host "Opening API testing terminal..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - API Testing"
            Start-Sleep 1
            
            Write-Host "Opening Claude Code for Solution..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - Claude Code Solution"
            Start-Sleep 1
            
            Write-Host "Opening Solution terminal..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - Solution Terminal"
            
            Write-Host "SUCCESS: Full development environment launched!" -ForegroundColor Green
        }
        "2" { 
            # React Environment
            Write-Host "Starting React Development Environment..." -ForegroundColor Green
            
            Write-Host "Opening VS Code for React project..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - VS Code React"
            Start-Sleep 2
            
            Write-Host "Opening Claude Code for React project..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - Claude Code React"
            Start-Sleep 1
            
            Write-Host "Opening React terminal..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - React Terminal"
            Start-Sleep 1
            
            Write-Host "Opening API testing terminal..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - API Testing"
            
            Write-Host "SUCCESS: React development environment launched!" -ForegroundColor Green
        }
        "3" { 
            # Backend Environment
            Write-Host "Starting Backend Development Environment..." -ForegroundColor Green
            
            Write-Host "Opening Claude Code for Solution..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - Claude Code Solution"
            Start-Sleep 1
            
            Write-Host "Opening Solution terminal..." -ForegroundColor Yellow
            wt new-tab --profile "LIMS Dev - Solution Terminal"
            
            Write-Host "SUCCESS: Backend development environment launched!" -ForegroundColor Green
        }
        "4" { 
            Write-Host "Goodbye!" -ForegroundColor Green
            Read-Host "Press Enter to exit"
            exit 0
        }
        default { 
            Write-Host "Invalid choice." -ForegroundColor Red
            Read-Host "Press Enter to exit"
            exit 1
        }
    }
    
    Read-Host "Press Enter to exit"

} catch {
    Write-Host "ERROR: An error occurred: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Details: $($_.Exception.ToString())" -ForegroundColor Yellow
    Write-Host "Press any key to exit..." -ForegroundColor Yellow
    $host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown") | Out-Null
    exit 1
}

# Final safety net - always pause before exit
Write-Host "Script finished. Press any key to exit..." -ForegroundColor Yellow
$host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown") | Out-Null