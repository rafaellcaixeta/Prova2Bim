using Prova2Bim.Data.Repositorio;
using Prova2Bim.Dominio.Entidades;
using Prova2Bim.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova2Bim.Application.Services
{
    public class EntrevistadosService : IEntrevistadosService
    {
        private readonly EntrevistadosRepository _entrevistadoRepository;

        public void Adicionar(Entrevistados entrevistados)
        {
            _entrevistadoRepository.Adicionar(entrevistados);
        }

        public void Atualizar(Entrevistados entrevistados)
        {
            Entrevistados buscaEntrevistado = _entrevistadoRepository.ObterPorCPF(entrevistados.IdEntrevistado);
        }

        public Entrevistados ObterPorCPF(int CPF)
        {
            return _entrevistadoRepository.ObterPorCPF(CPF);
        }

        public List<Entrevistados> ObterTodos()
        {
            var listaEntrevistado = _entrevistadoRepository.ObterTodos();

            if (listaEntrevistado.Count == 0)
                throw new Exception("Nenhum aluno encontrado.");

            return _entrevistadoRepository.ObterTodos();
        }
    }
}
