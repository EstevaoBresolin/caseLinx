using Api.DTOs;
using Api.Models;
using Api.Repositories;
using System.Globalization;

namespace Api.Services;

public class ArquivoService : IArquivoService
{
    private readonly IArquivosRepository _repository;

    public ArquivoService(IArquivosRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ArquivoDTO>> GetAllAsync()
    {
        var arquivos = await _repository.GetAllAsync();
        return arquivos.Select(MapearParaDto).ToList();
    }

    public async Task<ArquivoDTO?> GetByIdAsync(int id)
    {
        var arquivo = await _repository.GetByIdAsync(id);
        return arquivo is null ? null : MapearParaDto(arquivo);
    }

    public async Task<ArquivoDTO> CreateAsync(string linha)
    {
        var arquivo = ProcessarArquivo(linha);
        var result = await _repository.AddAsync(arquivo);
        return MapearParaDto(result);
    }

    private static Arquivo ProcessarArquivo(string linha)
    {
        if (string.IsNullOrWhiteSpace(linha))
        {
            throw new ArgumentException("Linha do arquivo nao pode ser vazia.", nameof(linha));
        }

        var valor = linha.Trim().TrimEnd(',');
        var tipoRegistro = valor[0].ToString();

        if(tipoRegistro == "1")
            return MapearTipo1(valor);
        else
            return MapearTipo0(valor);
    }

    // FagammonCard
    private static Arquivo MapearTipo1(string valor)
    {
        const int tamanhoMinimo = 36;
        if (valor.Length < tamanhoMinimo)
        {
            throw new ArgumentException($"Registro tipo 1 deve ter ao menos {tamanhoMinimo} caracteres.");
        }

        var empresa = valor.Substring(17, valor.Length - 24).Trim();
        var sequencia = valor.Substring(valor.Length - 7, 7);

        if (string.IsNullOrWhiteSpace(empresa))
        {
            throw new ArgumentException("Campo Empresa vazio no registro tipo 1.");
        }

        return new Arquivo
        {
            TipoDeRegistro = 1,
            DataProcessamento = ParseData(valor.Substring(1, 8), "DataProcessamento"),
            Estabelecimento = valor.Substring(9, 8),
            Empresa = empresa,
            Sequência = sequencia,
            PeriodoInicial = null,
            PeriodoFinal = null
        };
    }

    // UfCard
    private static Arquivo MapearTipo0(string valor)
    {
        const int tamanhoMinimo = 47;
        if (valor.Length < tamanhoMinimo)
        {
            throw new ArgumentException($"Registro tipo 0 deve ter ao menos {tamanhoMinimo} caracteres.");
        }

        var empresa = valor.Substring(41).Trim();

        if (string.IsNullOrWhiteSpace(empresa))
        {
            throw new ArgumentException("Campo Empresa vazio no registro tipo 0.");
        }

        return new Arquivo
        {
            TipoDeRegistro = 0,
            Estabelecimento = valor.Substring(0, 10),
            DataProcessamento = ParseData(valor.Substring(10, 8), "DataProcessamento"),
            PeriodoInicial = ParseData(valor.Substring(18, 8), "PeriodoInicial"),
            PeriodoFinal = ParseData(valor.Substring(26, 8), "PeriodoFinal"),
            Sequência = valor.Substring(34, 7),
            Empresa = empresa
        };
    }

    private static DateTime ParseData(string valor, string nomeCampo)
    {

        var dataValida = DateTime.TryParseExact(
            valor,
            "yyyyMMdd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var data);

        if (!dataValida)
        {
            throw new ArgumentException($"Campo {nomeCampo} invalido: '{valor}'. Formato esperado: yyyyMMdd.");
        }

        return data;
    }

    private static ArquivoDTO MapearParaDto(Arquivo arquivo)
    {
        return new ArquivoDTO
        {
            Id = arquivo.Id,
            TipoDeRegistro = arquivo.TipoDeRegistro,
            Estabelecimento = arquivo.Estabelecimento,
            Sequência = arquivo.Sequência,
            Empresa = arquivo.Empresa,
            DataProcessamento = arquivo.DataProcessamento,
            PeriodoInicial = arquivo.PeriodoInicial,
            PeriodoFinal = arquivo.PeriodoFinal
        };
    }
}
