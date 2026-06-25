# MCP Notes

Model Context Protocol (MCP) standardizes communication
between AI applications and external tools.

Concepts:

Server
- Exposes capabilities.

Client
- Consumes tools.

Tool
- Executable function.

Resource
- Readable content.

Prompt
- Reusable interaction.

Example:

Agent
↓
MCP Client
↓
Filesystem Server
↓
read_file()

Available tools:

read_file
write_file
list_directory

Goal:
Allow the model to access external context
without embedding everything into prompts.