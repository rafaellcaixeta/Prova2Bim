namespace Prova2Bim.API.DTO.Request
{
    public class AtualizarEntrevistadoRequest
    {
        public int IdEntrevistado { get; set; }

        public string Nome { get; set; }

        public int Idade { get; set; }

        public string CPF { get; set; }

        public bool Empregado { get; set; }


        public string DescricaoEmprego { get; set; }

        public bool Aluguel { get; set; }

        public decimal ValorAluguel { get; set; }

        public string Telefone { get; set; }
    }
}
