using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
using LojaVirtual.API.Models;
using Microsoft.EntityFrameworkCore;
namespace LojaVirtual.API.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProdutoService(IProdutoRepository produtoRepository, ICategoriaRepository categoriaRepository)
    {
        _produtoRepository = produtoRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<List<ProdutoResponseDto>> GetAllProdutosAsync()
    {
        var listaProdutos = await _produtoRepository.GetAllProdutosAsync();

        return listaProdutos.Select(produto => new ProdutoResponseDto
        {
            IdProduto = produto.IdProduto,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Categoria = new CategoriaResponseDto
            {
                IdCategoria = produto.IdCategoriaNavigation.IdCategoria,
                Nome = produto.IdCategoriaNavigation.Nome,
                Descricao = produto.IdCategoriaNavigation.Descricao
            }
        }).ToList();
    }
    public async Task<ProdutoResponseDto?> GetProdutoByIdAsync(int id)
    {
        var produto = await _produtoRepository.GetProdutoByIdAsync(id);
        if (produto == null) return null;

        return new ProdutoResponseDto
        {
            IdProduto = produto.IdProduto,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Categoria = new CategoriaResponseDto
            {
                IdCategoria = produto.IdCategoriaNavigation.IdCategoria,
                Nome = produto.IdCategoriaNavigation.Nome,
                Descricao = produto.IdCategoriaNavigation.Descricao
            }
        };
    }
    public async Task<ProdutoResponseDto?> CreateProdutoAsync(ProdutoCreateDto produtoDto)
    {
        var categoria = await _categoriaRepository.GetCategoriaByIdAsync(produtoDto.IdCategoria);
        if (categoria == null) return null;

        var produto = new Produto
        {
            Nome = produtoDto.Nome,
            Descricao = produtoDto.Descricao,
            Preco = produtoDto.Preco,
            Estoque = produtoDto.Estoque,
            IdCategoria = categoria.IdCategoria
        };

        var produtoRegistrado = await _produtoRepository.CreateProdutoAsync(produto);

        return new ProdutoResponseDto
        {
            IdProduto = produto.IdProduto,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Categoria = new CategoriaResponseDto
            {
                IdCategoria = categoria.IdCategoria,
                Nome = categoria.Nome,
                Descricao = categoria.Descricao
            }
        };
        
    }
    public async Task<ProdutoResponseDto?> UpdateProdutoAsync(int id, ProdutoUpdateDto produtoUpdateDto)
    {
        var produtoExistente = await _produtoRepository.GetProdutoByIdAsync(id);
        if (produtoExistente == null) return null;

        var categoria = await _categoriaRepository.GetCategoriaByIdAsync(produtoUpdateDto.IdCategoria);
        if (categoria == null) return null;

        produtoExistente.Nome = produtoUpdateDto.Nome;
        produtoExistente.Descricao = produtoUpdateDto.Descricao;
        produtoExistente.Preco = produtoUpdateDto.Preco;
        produtoExistente.Estoque = produtoUpdateDto.Estoque;
        produtoExistente.IdCategoria = categoria.IdCategoria;
        produtoExistente.IdCategoriaNavigation = categoria;

        await _produtoRepository.UpdateProdutoAsync(produtoExistente);

        return new ProdutoResponseDto
        {
            IdProduto = produtoExistente.IdprodutoExistente,
            Nome = produtoExistente.Nome,
            Descricao = produtoExistente.Descricao,
            Preco = produtoExistente.Preco,
            Estoque = produtoExistente.Estoque,
            Categoria = new CategoriaResponseDto
            {
                IdCategoria = categoria.IdCategoria,
                Nome = categoria.Nome,
                Descricao = categoria.Descricao
            }
        };
        
    }
    public async Task<bool> DeleteProdutoAsync(int id)
    {
        return await _produtoRepository.DeleteProdutoAsync(id);
    }
}