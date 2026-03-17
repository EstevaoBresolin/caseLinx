namespace Api.Models;

public class Arquivo
{
    public int Id { get; set; }
    public int TipoDeRegistro { get; set; }
    public string Estabelecimento { get; set; }
    public string Sequência { get; set; }
    public string Empresa { get; set; }
    public DateTime DataProcessamento { get; set; }
    public DateTime? PeriodoInicial { get; set; }
    public DateTime? PeriodoFinal { get; set; }
    
}
