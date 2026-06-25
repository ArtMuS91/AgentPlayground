namespace AgentPlayground;

public class RagService
{
    private readonly List<string> _documents = [];

    public void Load(string folder)
    {
        foreach (var file in Directory.GetFiles(folder, "*.md"))
        {
            _documents.Add(File.ReadAllText(file));
        }
    }

    public string Search(string query)
    {
        return _documents
            .OrderByDescending(d => query.Split().Count(w => d.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .FirstOrDefault() ?? string.Empty;
    }
}