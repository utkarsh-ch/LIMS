# Typical Vibe Coding Session Flow

## Overview
This document outlines the approach for vibe coding new UI pages in the LIMS 6000 Client when specifications are pre-defined by users but backend APIs don't yet exist.

## Session Flow

### 1. **Requirements Gathering**
- You describe the page's purpose, user workflow, and key functionality
- Share any wireframes, mockups, or detailed descriptions
- Identify the data entities and relationships involved
- Clarify user interactions and validation requirements

### 2. **Mock Data Strategy**
- Create realistic mock data that represents the actual data structure
- Use TypeScript interfaces to define the expected API contracts
- Structure mock data to support all UI states (loading, empty, populated, error)
- Include edge cases in mock data (long names, special characters, etc.)

### 3. **Iterative Development**
- Start with basic layout and navigation
- Add core functionality with mock data
- Refine UI based on your feedback
- Handle edge cases and error states

### 4. **API Contract Definition**
- Document the expected API endpoints and data structures
- Create TypeScript interfaces that match backend expectations
- Prepare for easy transition from mock to real API

## What's Needed From You

For each new page:
- **Page purpose**: What business problem does it solve?
- **User workflow**: Step-by-step process users will follow
- **Data requirements**: What entities/relationships are involved?
- **UI specifications**: Layout preferences, required components
- **Validation rules**: What makes data valid/invalid?

## Benefits of This Approach
- Establishes clear UI requirements before backend development
- Creates realistic prototypes for user validation
- Defines API contracts early in the development process
- Enables parallel frontend/backend development
- Reduces integration issues later