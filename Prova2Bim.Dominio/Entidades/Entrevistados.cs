using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova2Bim.Dominio.Entidades
{
    public class Entrevistados
    {
        public Entrevistados (int IdEntrevistado, string Nome, int Idade, string CPF, bool Empregado, string DescricaoEmprego,
            bool Aluguel, decimal ValorAluguel, string Telefone)
        {
            this.IdEntrevistado = IdEntrevistado;
            this.Nome = Nome;
            this.Idade = Idade;
            this.CPF = CPF;
            this.Empregado = Empregado;
            this.DescricaoEmprego = DescricaoEmprego;
            this.Aluguel = Aluguel;
            this.ValorAluguel = ValorAluguel;
            this.Telefone = Telefone;
        }
        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public int IdEntrevistado { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public string Nome { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public int Idade { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public string CPF { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public bool Empregado { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public string DescricaoEmprego { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public bool Aluguel { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public decimal ValorAluguel { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        public string Telefone { get; private set; }

        public static class EntrevistadosFactory
        {
            public static Entrevistados NovoEntrevistado(int pIdEntrevistado, string pNome, int pIdade, string pCPF, bool pEmpregado, string pDescricaoEmprego,
                bool pAluguel, decimal pValorAluguel, string pTelefone)
            {
                return new Entrevistados(0, pNome, pIdade, pCPF, pEmpregado, pDescricaoEmprego, pAluguel, pValorAluguel, pTelefone);
            }

            public static Entrevistados EntrevistadoExistente(int pIdEntrevistado, string pNome, int pIdade, string pCPF, bool pEmpregado, string pDescricaoEmprego,
                 bool pAluguel, decimal pValorAluguel, string pTelefone)
            {
                return new Entrevistados(0, pNome, pIdade, pCPF, pEmpregado, pDescricaoEmprego, pAluguel, pValorAluguel, pTelefone);
            }
        }
    }
}
