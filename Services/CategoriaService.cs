using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
using LojaVirtual.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LojaVirtual.API.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<List<CategoriaResponseDto>> GetAllCategoriasAsync()
    {
        var categorias = await _categoriaRepository.GetAllCategoriasAsync();
        return categorias.Select(categorias => new CategoriaResponseDto
        {
            Nome = categorias.Nome,
            Descricao = categorias.Descricao
        }).ToList();
    }

    public async Task<CategoriaResponseDto?> GetCategoriaByIdAsync(int id)
    {
        var categoria = await _categoriaRepository.GetCategoriaByIdAsync(id);
        if (categoria == null) return null;

        return new CategoriaResponseDto
        {
            Nome = categoria.Nome,
            Descricao = categoria.Descricao
        };
    }

    public async Task<CategoriaResponseDto> CreateCategoriaAsync(CategoriaCreateDto categoriaCreateDto)
    {
        var categoria = new Categoria
        {
            Nome = categoriaCreateDto.Nome,
            Descricao = categoriaCreateDto.Descricao
        };

        var categoriaCriada = await _categoriaRepository.CreateCategoriaAsync(categoria);
        return new CategoriaResponseDto
        {
            Nome = categoriaCriada.Nome,
            Descricao = categoriaCriada.Descricao
        };
    }

    public async Task<CategoriaResponseDto?> UpdateCategoriaAsync(int id, CategoriaUpdateDto categoriaUpdateDto)
    {
        var categoriaExistente = await _categoriaRepository.GetCategoriaByIdAsync(id);
        if (categoriaExistente == null) return null;

        categoriaExistente.Nome = categoriaUpdateDto.Nome;
        categoriaExistente.Descricao = categoriaUpdateDto.Descricao;

        await _categoriaRepository.UpdateCategoriaAsync(categoriaExistente);

        return new CategoriaResponseDto
        {
            Nome = categoriaExistente.Nome,
            Descricao = categoriaExistente.Descricao
        };
    }

    public async Task<bool> DeleteCategoriaAsync(int id)
    {
        return await _categoriaRepository.DeleteCategoriaAsync(id);
    }

}