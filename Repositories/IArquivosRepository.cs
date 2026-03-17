using Api.Models;

namespace Api.Repositories;

public interface IArquivosRepository
{
    Task<IReadOnlyList<Arquivo>> GetAllAsync();
    Task<Arquivo?> GetByIdAsync(int id);
    Task<Arquivo> AddAsync(Arquivo arquivo);
}
