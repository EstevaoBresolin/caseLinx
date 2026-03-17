using Api.DTOs;

namespace Api.Services;

public interface IArquivoService
{
    Task<IReadOnlyList<ArquivoDTO>> GetAllAsync();
    Task<ArquivoDTO?> GetByIdAsync(int id);
    Task<ArquivoDTO> CreateAsync(string dto);
}
