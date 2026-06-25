# Agent Playground Architecture

The application demonstrates a simple agentic architecture.

Components:

1. Console UI
    - Receives user input.

2. Agent
    - Decides whether to:
        - answer directly
        - retrieve documentation (RAG)
        - call MCP tools

3. MCP Client
    - Connects to external MCP servers.
    - Uses filesystem tools.

4. Retrieval (RAG)
    - Searches local markdown documents.

5. LLM (Groq)
    - Generates final responses.

Execution flow:

User
↓
Agent
↓
Tool selection
├── RAG
└── MCP
↓
LLM
↓
Answer

Current limitations:
- No conversation memory
- No embeddings
- Single MCP server
- Simple routing