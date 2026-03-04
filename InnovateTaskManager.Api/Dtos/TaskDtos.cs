namespace Api.Dtos
{
    public record CreateTaskRequest(string Title, string? Description);

    public record UpdateTaskRequest(string Title, string? Description, string? Status);

    public record TaskResponse(int Id, string Title, string? Description, string Status);
}