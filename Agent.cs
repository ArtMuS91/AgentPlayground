namespace AgentPlayground;

public class Agent(
    GroqClient groqClient,
    FileSystemMcp fileSystemMcp,
    RagService ragService)
{
    public async Task<string> Execute(string question)
    {
        if (question.Contains(".cs"))
        {
            var code = await fileSystemMcp.ReadFileAsync("Program.cs");

            return await groqClient.AskAsync($"""
                                              Context:
                                              {code}

                                              Question:
                                              {question}
                                              """);
        }

        var docs = ragService.Search(question);

        return await groqClient.AskAsync(
            $"""
             Context:
             {docs}

             Question:
             {question}
             """);
    }
}