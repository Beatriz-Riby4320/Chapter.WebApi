using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Chapter.WebApi.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _repo;

        public LivrosController(ILivroRepository repo) => _repo = repo;

        /// <summary>Lista todos os livros.</summary>
        [HttpGet]
        public IActionResult Listar()
        {
            try { return Ok(_repo.Listar()); }
            catch (Exception ex) { return StatusCode(500, new { erro = ex.Message }); }
        }

        /// <summary>Busca um livro pelo Id.</summary>
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            try
            {
                var livro = _repo.BuscarPorId(id);
                if (livro == null) return NotFound(new { mensagem = "Livro não encontrado" });
                return Ok(livro);
            }
            catch (Exception ex) { return StatusCode(500, new { erro = ex.Message }); }
        }

        /// <summary>Cadastra um novo livro.</summary>
        [Authorize]
        [HttpPost]
        public IActionResult Cadastrar(Livro livro)
        {
            try
            {
                _repo.Cadastrar(livro);
                return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro);
            }
            catch (Exception ex) { return StatusCode(500, new { erro = ex.Message }); }
        }

        /// <summary>Atualiza um livro existente.</summary>
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Livro livro)
        {
            try
            {
                if (!_repo.Atualizar(id, livro))
                    return NotFound(new { mensagem = "Livro não encontrado" });
                return NoContent();
            }
            catch (Exception ex) { return StatusCode(500, new { erro = ex.Message }); }
        }

        /// <summary>Exclui um livro (somente usuários autenticados).</summary>
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            try
            {
                if (!_repo.Deletar(id))
                    return NotFound(new { mensagem = "Livro não encontrado" });
                return NoContent();
            }
            catch (Exception ex) { return StatusCode(500, new { erro = ex.Message }); }
        }
    }
}