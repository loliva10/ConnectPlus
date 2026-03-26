using ConnectPlus.DTO;
using ConnectPlus.Interfaces;
using ConnectPlus.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConnectPlus.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContatoController : ControllerBase
{
    private readonly IContatoRepositorty _contatoRepository;

    public ContatoController(IContatoRepositorty contatoRepository)
    {
        _contatoRepository = contatoRepository;
    }

    /// <summary>
    /// EndPoint da API que faz a chamada do métedo para listar os contatos
    /// </summary>
    /// <returns>Status code 200 e uma lista dos contatos </returns>
    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_contatoRepository.Listar());
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }

    }

    /// <summary>
    /// EndPoint da API que faz a chamada do método para cadastrar um novo contato
    /// </summary>
    /// <param name="contato">dados do novo contato a ser cadastrado</param>
    /// <returns>Status code 200 e os dados do contato cadastrado</returns> 
    [HttpPost]
    public IActionResult Cadastrar([FromForm] ContatoDTO contato)
    {
        if (String.IsNullOrEmpty(contato.Nome) || String.IsNullOrEmpty(contato.FormaDeContato))
        {
            return BadRequest("O nome e a forma de contato são obrigatórios");
        }

        Contato novoContato = new Contato();

        if (contato.Imagem != null && contato.Imagem.Length > 0)
        {
            var extensao = Path.GetExtension(contato.Imagem.FileName);
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";


            var pastaRelativa = "wwwroot/imagens";
            var caminhoPasta = Path.Combine(Directory.GetCurrentDirectory(), pastaRelativa);

            if (!Directory.Exists(caminhoPasta))
            {
                Directory.CreateDirectory(caminhoPasta);
            }

            var caminhoCompleto = Path.Combine(caminhoPasta, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                contato.Imagem.CopyToAsync(stream);
            }

            novoContato.Imagem = nomeArquivo;
        }


        novoContato.Nome = contato.Nome;
        novoContato.FormaDeContato = contato.FormaDeContato;
        novoContato.IdTipoContato = contato.IdTipoContato;

        try
        {
            _contatoRepository.Cadastrar(novoContato);

            return Ok(novoContato);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    /// <summary>
    /// EndPoint da API que faz a chamada do método para deletar um contato com o id
    /// </summary>
    /// <param name="id">id do contato a ser deletado</param>
    /// <returns>Status code 204 e o contato deletado</returns> 
    [HttpDelete("{id}")]
    public IActionResult Deletar(Guid id)
    {
        var contatoBuscado = _contatoRepository.BuscarPorId(id);

        if (contatoBuscado == null)
        {
            return NotFound("Contato não encontrado");
        }

        var PastaRelativa = "wwwroot/imagens";
        var caminhoPasta = Path.Combine(Directory.GetCurrentDirectory(), PastaRelativa);

        if (!string.IsNullOrEmpty(contatoBuscado.Imagem))
        {
            var caminho = Path.Combine(caminhoPasta, contatoBuscado.Imagem);

            if (System.IO.File.Exists(caminho))
            {
                System.IO.File.Delete(caminho);
            }
        }

        try
        {
            _contatoRepository.Deletar(id);

            return NoContent();
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    /// <summary>
    /// EndPoint da API que faz a chamada do método para atualizar um contato com o id
    /// </summary>
    /// <param name="id">id do contato a ser atualizado</param> 
    /// <param name="contato">dados do contato a ser atualizado</param>
    /// <returns>Status Code 200 e o contato atualizado</returns> 
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, [FromForm] ContatoDTO contato)
    {
        var contatoBuscado = _contatoRepository.BuscarPorId(id);

        if (contatoBuscado == null)
        {
            return NotFound("Contato não encontrado");
        }

        if (contato.Imagem != null && contato.Imagem.Length > 0)
        {
            var pastaRlativa = "wwwroot/imagens";
            var caminhoPastaa = Path.Combine(Directory.GetCurrentDirectory(), pastaRlativa);

            if (!String.IsNullOrEmpty(contatoBuscado.Imagem))
            {
                var caminhoAntigo = Path.Combine(caminhoPastaa, contatoBuscado.Imagem);

                if (System.IO.File.Exists(caminhoAntigo))
                {
                    System.IO.File.Delete(caminhoAntigo);
                }
            }

            var extensao = Path.GetExtension(contato.Imagem.FileName);
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";


            if (!Directory.Exists(caminhoPastaa))
            {
                Directory.CreateDirectory(caminhoPastaa);
            }

            var caminhoCompleto = Path.Combine(caminhoPastaa, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await contato.Imagem.CopyToAsync(stream);
            }

            contatoBuscado.Imagem = nomeArquivo;
        }
        try
        {
            _contatoRepository.Atualizar(id, contatoBuscado);

            return Ok(contatoBuscado);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    /// <summary>
    /// EndPoint da API que faz a chamada do método para buscar um contato pelo id
    /// </summary>
    /// <param name="id">id do contato a ser buscado</param>
    /// <returns>Status Code 200 e contato buscado</returns> 
    [HttpGet("{id}")]
    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            return Ok(_contatoRepository.BuscarPorId(id));
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}