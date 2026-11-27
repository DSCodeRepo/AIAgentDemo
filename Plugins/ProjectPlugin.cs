using Microsoft.SemanticKernel;
public class ProjectPlugin
{
    [KernelFunction]
    public string GetProjectStatus()
    {
        return """
        Project Alpha:
        Progress: 75%
        Risk: Medium
        Budget: On Track
        """;
    }
}