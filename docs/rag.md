# Retrieval Augmented Generation

RAG allows the model to retrieve external data.

Process:

Question
↓
Search
↓
Retrieve
↓
Inject Context
↓
Generate Answer

Current implementation:

- Markdown files
- Keyword matching
- Top result only

Advantages:

- Smaller prompts
- Better accuracy
- Lower hallucination risk