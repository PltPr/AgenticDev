namespace AgenticDev.API.Dtos.Tasks;

public class CreateAiTaskRequestDto
{
    public string Description { get; set; } = string.Empty;

    public string ProjectPath { get; set; } = string.Empty;
}
