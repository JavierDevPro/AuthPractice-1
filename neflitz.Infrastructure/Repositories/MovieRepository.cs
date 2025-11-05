using Microsoft.EntityFrameworkCore;
using neflitz.Domain.Entities;
using neflitz.Domain.Interfaces;
using neflitz.Infrastructure.Data;

namespace neflitz.Infrastructure.Repositories;

public class MovieRepository : IMovieRepository
{
    public AppDbContext _context;
    
    public MovieRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<Movie>> GetMovies()
    {
        return await _context.Movies.ToListAsync();
    }

    public async Task<Movie> CreateMovie(Movie movie)
    {
        _context.Add(movie);
        await _context.SaveChangesAsync();
        return movie;
    }
}