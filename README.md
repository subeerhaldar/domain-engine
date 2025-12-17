# Config-Driven Domain Provisioning

## Overview
This project is a **Config-Driven Domain Provisioning Engine** designed to automate the creation of database schemas, rules, and workflows based on generic JSON/YAML configurations. It is domain-agnostic, capable of generating systems for Banking, E-commerce, Healthcare, etc.

## Current Status
**Phase 1: Foundation (Completed)**
- [x] **Config Parser**: Reads JSON domain definitions.
- [x] **DB Scaffolding**: Generates SQL for Tables and Constraints.
- [x] **SP Generation**: Creates basic CRUD Stored Procedures.
- [x] **CLI Tool**: `DomainEngine.CLI` to execute the generation.

## Usage
Running the generator with a sample configuration:
```powershell
dotnet run --project DomainEngine/src/DomainEngine.CLI/DomainEngine.CLI.csproj -- sample-banking.json
```

## Roadmap
- **Phase 1**: Config & Provisioning (Done)
- **Phase 2**: Tenant Onboarding & Rule Engine (Next)
- **Phase 3**: Orchestration & Workflows
- **Phase 4**: Expansion (Plugins, Testing)
- **Phase 5**: UX & Operations

## Project Structure
- `src/DomainEngine.Core`: Configuration models.
- `src/DomainEngine.Generator`: SQL generation logic.
- `src/DomainEngine.CLI`: Command-line interface.
