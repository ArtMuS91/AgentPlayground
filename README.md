# AgentPlayground

A console-based AI agent playground that combines a Groq LLM, an MCP (Model Context Protocol) filesystem tool, and a basic keyword-based RAG system.

## Architecture

```
Program.cs  ──►  Agent
                  ├── GroqClient      – calls Groq API (llama-3.3-70b-versatile)
                  ├── FileSystemMcp   – reads files via MCP filesystem server
                  └── RagService      – searches local Markdown docs
```

### Components

| File | Responsibility |
|---|---|
| `Agent.cs` | Routes each user question: if it mentions `.cs`, fetches `Program.cs` via MCP and sends it as context to Groq; otherwise performs a RAG search over `docs/` and sends the best match as context. |
| `GroqClient.cs` | Thin wrapper around the OpenAI SDK pointed at Groq's OpenAI-compatible endpoint (`https://api.groq.com/openai/v1`). Model: `llama-3.3-70b-versatile`. |
| `FileSystemMcp.cs` | Spawns the `@modelcontextprotocol/server-filesystem` npm package via `npx` (stdio transport) and exposes a `ReadFileAsync` helper. |
| `RagService.cs` | Loads all `*.md` files from the `docs/` folder at startup and ranks them by case-insensitive keyword overlap with the query. |
| `Program.cs` | Interactive REPL — type a question and press Enter, type `exit` to quit. |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (for `npx` — used by the MCP filesystem server)

## Configuration

The app reads settings from `appsettings.json` in the project root. This file is excluded from version control (`.gitignore`) because it contains sensitive credentials.

Create `appsettings.json` by copying the template below:

```json
{
  "Groq": {
    "ApiKey": "your-api-key-here"
  }
}
```

Replace `your-api-key-here` with your actual [Groq API key](https://console.groq.com/keys).

## RAG Knowledge Base

Markdown files placed in the `docs/` folder are automatically loaded as the RAG knowledge base on startup. The current docs are:

- `architecture.md`
- `mcp.md`
- `rag.md`
- `roadmap.md`
- `troubleshooting.md`

Add or edit `.md` files in `docs/` to extend what the agent knows about.

## Running

```bash
dotnet run
```

The working directory is set to the project root, so `appsettings.json` and the `docs/` folder are resolved correctly without needing to copy anything to the build output.

## Usage

```
> What is MCP?
(agent searches docs/ for the best matching document and answers via Groq)

> Explain Program.cs
(agent reads Program.cs via the MCP filesystem tool and answers via Groq)

> exit
```
