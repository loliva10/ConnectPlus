using ConnectPlus.BdContextEvent;
using ConnectPlus.Interfaces;
using ConnectPlus.Models;

namespace ConnectPlus.Repositories;

public class ContatoRepository : IContatoRepositorty
{
    private readonly ConnectContext _context;

    public ContatoRepository(ConnectContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Atualiza um contato existente pelo id
    /// </summary>
    /// <param name="id">id do contato a ser atualizado</param>
    /// <param name="contato">contato com o dados atualizados</param>
    public void Atualizar(Guid id, Contato contato)
    {
        var contatoBuscado = _context.Contatos.Find(id);

        if (contatoBuscado != null)
        {
            contatoBuscado.Nome = String.IsNullOrWhiteSpace(contato.Nome) ? contatoBuscado.Nome : contato.Nome;
            contatoBuscado.FormaDeContato = String.IsNullOrWhiteSpace(contato.FormaDeContato) ?
            contatoBuscado.FormaDeContato : contato.FormaDeContato;
            contatoBuscado.Imagem = String.IsNullOrWhiteSpace(contato.Imagem) ? contatoBuscado.Imagem : contato.Imagem;

            _context.Contatos.Update(contatoBuscado);
            _context.SaveChanges();
        }
    }

    /// <summary>
    /// Busca um contato existente pelo id
    /// </summary>
    /// <param name="id">id do contato buscado</param>
    /// <returns>Contato que foi buscado</returns>
    public Contato BuscarPorId(Guid id)
    {
        return _context.Contatos.Find(id)!;
    }

    /// <summary>
    /// Cadastra um novo contato
    /// </summary>
    /// <param name="novoContato">novo contato cadastrado</param>
    public void Cadastrar(Contato novoContato)
    {
        _context.Contatos.Add(novoContato);
        _context.SaveChanges();
    }

    /// <summary>
    /// Deleta um contato existente pelo id
    /// </summary>
    /// <param name="id">id do contato a ser deletado</param>
    public void Deletar(Guid id)
    {
        var contatoBuscado = _context.Contatos.Find(id);

        if (contatoBuscado != null)
        {
            _context.Contatos.Remove(contatoBuscado);
            _context.SaveChanges();
        }
    }

    /// <summary>
    /// Lista dos contatos cadastrados
    /// </summary>
    /// <returns>Lista dos contatos cadastrados</returns>
    public List<Contato> Listar()
    {
        return _context.Contatos.ToList();
    }
}