using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories;

public class ArquivosRepository : IArquivosRepository
{
    private readonly AppDbContext _context;

    public ArquivosRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Arquivo>> GetAllAsync()
    {
        return await _context.Arquivos
            .AsNoTracking()
            .OrderByDescending(p => p.DataProcessamento)
            .ToListAsync();
    }

    public async Task<Arquivo?> GetByIdAsync(int id)
    {
        return await _context.Arquivos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Arquivo> AddAsync(Arquivo arquivo)
    {
        _context.Arquivos.Add(arquivo);
        await _context.SaveChangesAsync();
        return arquivo;
    }
}
