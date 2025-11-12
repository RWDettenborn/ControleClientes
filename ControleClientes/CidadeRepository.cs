using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleClientes
{
    public class CidadeRepository
    {
        private readonly AppDbContext _context;
        public CidadeRepository()
        {
            _context = new AppDbContext();
        }
        public void Adicionar(Cidade cidade)
        {
            _context.Cidades.Add(cidade);
            _context.SaveChanges();
        }
        public List<Cidade> ListarTodos()
        {
            return _context.Cidades.ToList();
        }
        public IEnumerable<Cidade> ObterPorNome(string nome)
        {
            return _context.Cidades
                .Where(c => c.Nome.ToLower().Contains(nome.ToLower()))
                .ToList();
        }
        public Cidade ObterPorId(int id)
        {
            return _context.Cidades.Find(id);
        }
        public void Atualizar(Cidade cidade)
        {
            _context.Cidades.Update(cidade);
            _context.SaveChanges();
        }
        public void Remover(int id)
        {
            var cidade = ObterPorId(id);
            if (cidade != null)
            {
                _context.Cidades.Remove(cidade);
                _context.SaveChanges();
            }
        }
    }
}
