using Chapter.WebApi.Models;
using System.Collections.Generic;

namespace Chapter.WebApi.Interfaces
{
    public interface ILivroRepository
    {
        List<Livro> Listar();
        Livro BuscarPorId(int id);
        void Cadastrar(Livro livro);
        bool Atualizar(int id, Livro livro);
        bool Deletar(int id);
    }
}