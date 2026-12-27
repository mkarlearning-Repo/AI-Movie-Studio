    using MovieStudio.Domain.Entities;
namespace MovieStudio.Application.interfaces;
public interface IMovieProjectRepository
{
    Task AddAsync(MovieProject movieProject,CancellationToken cancellationToken);
    Task<MovieProject> GetByIdAsync(Guid id,CancellationToken cancellationToken);
    Task<List<MovieProject>> GetAllAsync(CancellationToken cancellationToken);
}

