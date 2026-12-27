using Microsoft.EntityFrameworkCore;
using MovieStudio.Domain.Entities;
namespace MovieStudio.Infrastructure.Data;
public class MovieStudioDbContext : DbContext
{
    public MovieStudioDbContext(
        DbContextOptions<MovieStudioDbContext> options)
        : base(options)
    {
    }

    public DbSet<MovieProject> MovieProjects =>
        Set<MovieProject>();

}