#!/bin/bash
# LIMS Development Aliases and Functions
# Save this as: ~/.lims-dev-aliases.sh
# Add to your ~/.bashrc: source ~/.lims-dev-aliases.sh

# Color definitions
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
PURPLE='\033[0;35m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# Project paths
export LIMS_SOLUTION_PATH="/mnt/c/aatfs/LIMS5000/Feature"
export LIMS_REACT_PATH="/mnt/c/aatfs/LIMS5000/Feature/Lims6000.ClientUIApp"

# Navigation aliases
alias cdlims='cd $LIMS_SOLUTION_PATH'
alias cdreact='cd $LIMS_REACT_PATH'
alias cdsrc='cd $LIMS_REACT_PATH/src'
alias cdapi='cd $LIMS_REACT_PATH/src/api'
alias cdcomponents='cd $LIMS_REACT_PATH/src/features/shared/components'
alias cdfeatures='cd $LIMS_REACT_PATH/src/features'

# React development aliases
alias rstart='cd $LIMS_REACT_PATH && npm start'
alias rbuild='cd $LIMS_REACT_PATH && npm run build'
alias rtest='cd $LIMS_REACT_PATH && npm test'
alias rlint='cd $LIMS_REACT_PATH && npm run lint'
alias rlintfix='cd $LIMS_REACT_PATH && npm run lint:fix'
alias rinstall='cd $LIMS_REACT_PATH && npm install'
alias rclean='cd $LIMS_REACT_PATH && rm -rf node_modules package-lock.json && npm install'

# Claude Code shortcuts
alias claudereact='cd $LIMS_REACT_PATH && claude'
alias claudesolution='cd $LIMS_SOLUTION_PATH && claude'

# Solution/Backend aliases
alias dotbuild='cd $LIMS_SOLUTION_PATH && dotnet build'
alias dotrun='cd $LIMS_SOLUTION_PATH && dotnet run'
alias dottest='cd $LIMS_SOLUTION_PATH && dotnet test'
alias dotclean='cd $LIMS_SOLUTION_PATH && dotnet clean'
alias dotrestore='cd $LIMS_SOLUTION_PATH && dotnet restore'

# Git aliases for LIMS development
alias gs='git status'
alias ga='git add'
alias gc='git commit'
alias gp='git push'
alias gl='git log --oneline -10'
alias gb='git branch'
alias gco='git checkout'
alias gd='git diff'
alias gds='git diff --staged'

# LIMS-specific functions

# Function to check LIMS development environment
lims_status() {
    echo -e "${CYAN}🔍 LIMS Development Environment Status${NC}"
    echo -e "${YELLOW}===========================================${NC}"
    
    # Check Node.js
    if command -v node &> /dev/null; then
        echo -e "${GREEN}✅ Node.js:${NC} $(node --version)"
    else
        echo -e "${RED}❌ Node.js: Not installed${NC}"
    fi
    
    # Check npm
    if command -v npm &> /dev/null; then
        echo -e "${GREEN}✅ npm:${NC} $(npm --version)"
    else
        echo -e "${RED}❌ npm: Not installed${NC}"
    fi
    
    # Check .NET
    if command -v dotnet &> /dev/null; then
        echo -e "${GREEN}✅ .NET:${NC} $(dotnet --version)"
    else
        echo -e "${RED}❌ .NET: Not installed${NC}"
    fi
    
    # Check git
    if command -v git &> /dev/null; then
        echo -e "${GREEN}✅ Git:${NC} $(git --version | cut -d' ' -f3)"
    else
        echo -e "${RED}❌ Git: Not installed${NC}"
    fi
    
    # Check VS Code
    if command -v code &> /dev/null; then
        echo -e "${GREEN}✅ VS Code:${NC} Available"
    else
        echo -e "${RED}❌ VS Code: Not available${NC}"
    fi
    
    # Check Claude Code
    if command -v claude &> /dev/null; then
        echo -e "${GREEN}✅ Claude Code:${NC} Available"
    else
        echo -e "${RED}❌ Claude Code:${NC} Not installed"
    fi
    
    # Check project directories
    if [ -d "$LIMS_SOLUTION_PATH" ]; then
        echo -e "${GREEN}✅ Solution Path:${NC} $LIMS_SOLUTION_PATH"
    else
        echo -e "${RED}❌ Solution Path:${NC} Not found"
    fi
    
    if [ -d "$LIMS_REACT_PATH" ]; then
        echo -e "${GREEN}✅ React Path:${NC} $LIMS_REACT_PATH"
    else
        echo -e "${RED}❌ React Path:${NC} Not found"
    fi
    
    # Check if React project is set up
    if [ -f "$LIMS_REACT_PATH/package.json" ]; then
        echo -e "${GREEN}✅ React Project:${NC} package.json found"
    else
        echo -e "${RED}❌ React Project:${NC} package.json not found"
    fi
    
    # Check if node_modules exists
    if [ -d "$LIMS_REACT_PATH/node_modules" ]; then
        echo -e "${GREEN}✅ Dependencies:${NC} node_modules installed"
    else
        echo -e "${RED}❌ Dependencies:${NC} Run 'npm install' in React project"
    fi
}

# Function to show LIMS help
lims_help() {
    echo -e "${CYAN}🚀 LIMS Development Commands${NC}"
    echo -e "${YELLOW}=============================${NC}"
    echo ""
    echo -e "${PURPLE}Navigation:${NC}"
    echo -e "  ${GREEN}cdlims${NC}        - Go to solution directory"
    echo -e "  ${GREEN}cdreact${NC}       - Go to React project directory"
    echo -e "  ${GREEN}cdsrc${NC}         - Go to React src directory"
    echo -e "  ${GREEN}cdapi${NC}         - Go to React API directory"
    echo -e "  ${GREEN}cdcomponents${NC}  - Go to shared components directory"
    echo -e "  ${GREEN}cdfeatures${NC}    - Go to features directory"
    echo ""
    echo -e "${PURPLE}React Development:${NC}"
    echo -e "  ${GREEN}rstart${NC}        - Start React development server"
    echo -e "  ${GREEN}rbuild${NC}        - Build React for production"
    echo -e "  ${GREEN}rtest${NC}         - Run React tests"
    echo -e "  ${GREEN}rlint${NC}         - Run ESLint"
    echo -e "  ${GREEN}rlintfix${NC}      - Fix ESLint errors automatically"
    echo -e "  ${GREEN}rinstall${NC}      - Install npm dependencies"
    echo -e "  ${GREEN}rclean${NC}        - Clean and reinstall dependencies"
    echo ""
    echo -e "${PURPLE}Backend/.NET:${NC}"
    echo -e "  ${GREEN}dotbuild${NC}      - Build .NET solution"
    echo -e "  ${GREEN}dotrun${NC}        - Run .NET application"
    echo -e "  ${GREEN}dottest${NC}       - Run .NET tests"
    echo -e "  ${GREEN}dotclean${NC}      - Clean .NET solution"
    echo -e "  ${GREEN}dotrestore${NC}    - Restore .NET packages"
    echo ""
    echo -e "${PURPLE}Git Shortcuts:${NC}"
    echo -e "  ${GREEN}gs${NC}            - git status"
    echo -e "  ${GREEN}ga${NC}            - git add"
    echo -e "  ${GREEN}gc${NC}            - git commit"
    echo -e "  ${GREEN}gp${NC}            - git push"
    echo -e "  ${GREEN}gl${NC}            - git log (last 10 commits)"
    echo -e "  ${GREEN}gb${NC}            - git branch"
    echo -e "  ${GREEN}gco${NC}           - git checkout"
    echo -e "  ${GREEN}gd${NC}            - git diff"
    echo -e "  ${GREEN}gds${NC}           - git diff --staged"
    echo ""
    echo -e "${PURPLE}Utility Functions:${NC}"
    echo -e "  ${GREEN}lims_status${NC}   - Check development environment status"
    echo -e "  ${GREEN}lims_help${NC}     - Show this help message"
    echo -e "  ${GREEN}api_test${NC}      - Test API connectivity"
    echo -e "  ${GREEN}react_logs${NC}    - Show React development server logs"
}

# Function to test API connectivity
api_test() {
    echo -e "${CYAN}🧪 Testing LIMS API Connectivity${NC}"
    echo -e "${YELLOW}================================${NC}"
    
    local api_base="http://localhost:50511/api"
    
    echo -e "Testing API base URL: ${BLUE}$api_base${NC}"
    
    if curl -s --connect-timeout 5 "$api_base/health" > /dev/null; then
        echo -e "${GREEN}✅ API is responding${NC}"
    else
        echo -e "${RED}❌ API is not responding${NC}"
        echo -e "   Make sure the .NET server is running with: ${YELLOW}dotrun${NC}"
    fi
}

# Function to show React logs in a more readable format
react_logs() {
    echo -e "${CYAN}📋 React Development Server Logs${NC}"
    echo -e "${YELLOW}==================================${NC}"
    echo -e "Use ${GREEN}Ctrl+C${NC} to stop watching logs"
    echo ""
    
    if [ -d "$LIMS_REACT_PATH" ]; then
        cd "$LIMS_REACT_PATH"
        # This will show npm logs if React dev server is running
        tail -f ~/.npm/_logs/*.log 2>/dev/null || echo "No recent npm logs found. Start React server with 'rstart'"
    else
        echo -e "${RED}❌ React project directory not found${NC}"
    fi
}

# Welcome message when sourcing this file
echo -e "${GREEN}🚀 LIMS Development Environment Loaded!${NC}"
echo -e "Type ${YELLOW}lims_help${NC} for available commands"
echo -e "Type ${YELLOW}lims_status${NC} to check your environment"