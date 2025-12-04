using Prova2Bim.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova2Bim.Dominio.Interfaces
{
    public interface IEntrevistadosRepository
    {
        public void Adicionar(Entrevistados entrevistados);

        public void Atualizar(Entrevistados entrevistados);

        public Entrevistados ObterPorCPF(int CPF);

        public List<Entrevistados> ObterTodos();
    }
}
