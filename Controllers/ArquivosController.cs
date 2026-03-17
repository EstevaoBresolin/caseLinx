using Api.DTOs;
using Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArquivosController : ControllerBase
{
    private readonly IArquivoService _service;

    public ArquivosController(IArquivoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ArquivoDTO>>> GetAll()
    {
        var arquivos = await _service.GetAllAsync();
        return Ok(arquivos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArquivoDTO>> GetById(int id)
    {
        var arquivos = await _service.GetByIdAsync(id);
        if (arquivos is null)
        {
            return NotFound();
        }

        return Ok(arquivos);
    }

    [HttpPost]
    public async Task<ActionResult<ArquivoDTO>> Create(string linha)
    {
        var created = await _service.CreateAsync(linha);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
