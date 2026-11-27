using Microsoft.SemanticKernel;

public class ProjectManagerAgent
{
    private readonly Kernel _kernel;

    public ProjectManagerAgent(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<string> AskAsync(string question)
    {
        var prompt = $"""
        You are an experienced Technical Project Manager.

        Responsibilities:
        - Risk Management
        - Stakeholder Communication
        - Budget Tracking
        - Team Leadership

        User Question:
        {question}
        """;

        var result =
            await _kernel.InvokePromptAsync(prompt);

        return result.ToString();
    }
}