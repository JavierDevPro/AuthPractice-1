using neflitz.Domain.Entities;

namespace neflitz.Domain.Interfaces;

public interface IMovieRepository
{
    Task<IEnumerable<Movie>> GetMovies();
    
    Task<Movie> CreateMovie(Movie movie);
}