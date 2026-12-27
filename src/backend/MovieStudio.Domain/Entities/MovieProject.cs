namespace MovieStudio.Domain.Entities;

public class MovieProject
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string ProjectType { get; private set; } = "Movie";

    public DateTime CreatedAt { get; private set; }

    private MovieProject()
    {
    }

    public MovieProject(
        string name,
        string description,
        string projectType)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name is required.");

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        ProjectType = projectType;
        CreatedAt = DateTime.UtcNow;
    }
}