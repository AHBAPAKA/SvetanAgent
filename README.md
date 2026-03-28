# SvetanAgent — SVETAN Photography MVP

## Overview

**SvetanAgent** is a unified C# .NET plugin consolidating photo organization, creative generation, and quality validation for SVETAN Photography.

**Tech Stack:** C# .NET 10, Ollama (local LLM), ImageSharp, Spectre.Console

## Quick Start

### Prerequisites
- .NET 10 SDK
- Ollama (https://ollama.ai)
- mistral model: `ollama pull mistral`

### Build
```bash
dotnet build
```

### Run Tests
```bash
dotnet test
```

### Run CLI
```bash
cd src/SvetanAgent.CLI
dotnet run -- --help
```

## Architecture

```
SvetanAgent/
├── src/
│   ├── SvetanAgent.Shared         # Models, utilities, interfaces
│   ├── SvetanAgent.Core           # Photo manager, mood classifier, session state
│   ├── SvetanAgent.Creative       # LLM integration, caption & poem generators
│   ├── SvetanAgent.Quality        # Validators, checklists, compliance
│   ├── SvetanAgent.Config         # Style guide, mood palettes, constants
│   └── SvetanAgent.CLI            # CLI entry point
├── tests/
│   ├── SvetanAgent.Tests.Unit     # Unit tests
│   └── SvetanAgent.Tests.Integration # Integration tests
└── docs/                           # Architecture, setup, API docs
```

## Workflow (MVP)

1. **Organize** — Catalog photos, extract metadata
2. **Analyze** — Classify photo mood (Alpine, Tropical, etc.)
3. **Generate** — Create captions + bilingual poems (EN + RU)
4. **Validate** — Check style compliance, flag issues
5. **Output** — Generate markdown files for Threads posting

## Key Features

- ✅ Photo metadata extraction (EXIF, colors, dimensions)
- ✅ Interactive mood classification (SVETAN palette)
- ✅ Local LLM integration (Ollama REST API)
- ✅ Caption generation (4–8 words, mood-driven)
- ✅ English poetry (4 lines, airy/cinematic)
- ✅ Russian poetry (4 lines, lyrical/melodic)
- ✅ Bilingual consistency checking
- ✅ Style guide compliance validation
- ✅ Markdown output (paired with photos)

## Creative Principles (SVETAN)

**Core:** "Geography inspires mood — it never dictates the poem."

All outputs evoke **mood, not description**:
- ✅ "Light breaking through ancient stone" (poetic, mood-driven)
- ❌ "Old building at sunset" (literal, factual)

See `CP_Docs/` in workspace for full creative guidelines.

## Development

### Install Dependencies
```bash
dotnet add [PROJECT] package [PACKAGE]
```

Key NuGet packages:
- `SixLabors.ImageSharp` — Image processing
- `MetadataExtractor` — EXIF extraction
- `Spectre.Console` — Beautiful CLI
- `Serilog` — Structured logging

### Run Tests
```bash
dotnet test
```

### Build for Release
```bash
dotnet build -c Release
```

## Documentation

- **Architecture:** See `ARCHITECTURE.md`
- **Setup Guide:** See `SETUP.md`
- **API Reference:** See `API.md`
- **SVETAN Creative:** See `CP_Docs/` in workspace

## Author

Built by Copilot for Anvar Khodzhaev (SVETAN Photography)

---

**Status:** MVP (Phase 1–3: Infrastructure + Photo Analysis + Creative Generation)  
**License:** Private (SVETAN Photography)
