using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace Chapter.WebApi.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context) => _context = context;

        public List<Livro> Listar() => _context.Livros.ToList();

        public Livro BuscarPorId(int id) => _context.Livros.Find(id);

        public void Cadastrar(Livro livro)
        {
            _context.Livros.Add(livro);
            _context.SaveChanges();
        }

        public bool Atualizar(int id, Livro livro)
        {
            var existente = _context.Livros.Find(id);
            if (existente == null) return false;

            existente.Titulo = livro.Titulo;
            existente.QuantidadePaginas = livro.QuantidadePaginas;
            existente.Disponivel = livro.Disponivel;

            _context.SaveChanges();
            return true;
        }

        public bool Deletar(int id)
        {
            var livro = _context.Livros.Find(id);
            if (livro == null) return false;

            _context.Livros.Remove(livro);
            _context.SaveChanges();
            return true;
        }
    }
}