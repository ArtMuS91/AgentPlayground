# Troubleshooting

Problem:
No MCP tools appear

Solution:
Verify server startup.

Command:

npx -y @modelcontextprotocol/server-filesystem .

---

Problem:
Groq returns authentication error

Solution:
Check appsettings.json variable:

GROQ:API_KEY

---

Problem:
Agent ignores documents

Solution:
Verify docs folder is loaded.

---

Problem:
File not found

Solution:
Run application
from repository root.

---

Problem:
Responses are slow

Solution:
Reduce context size.