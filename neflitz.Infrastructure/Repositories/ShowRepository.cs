using Microsoft.EntityFrameworkCore;
using neflitz.Domain.Entities;
using neflitz.Domain.Interfaces;
using neflitz.Infrastructure.Data;

namespace neflitz.Infrastructure.Repositories;

public class ShowRepository : IShowRepository
{
    private readonly AppDbContext _context;

    public ShowRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<Show>> GetShows()
    {
        return await _context.Shows.ToListAsync();
    }

    public async Task<Show> CreateShow(Show show)
    {
        _context.Shows.Add(show);
        await _context.SaveChangesAsync();
        return show;
    }
}