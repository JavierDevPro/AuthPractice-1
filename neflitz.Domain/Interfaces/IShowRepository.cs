using neflitz.Domain.Entities;

namespace neflitz.Domain.Interfaces;

public interface IShowRepository
{
    Task<IEnumerable<Show>> GetShows();
    Task<Show> CreateShow(Show show);
}