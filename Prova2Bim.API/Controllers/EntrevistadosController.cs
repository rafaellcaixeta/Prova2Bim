using Microsoft.AspNetCore.Mvc;
using Prova2Bim.Dominio.Interfaces;
using Prova2Bim.Dominio.Entidades;
using static Prova2Bim.Dominio.Entidades.Entrevistados;
using Prova2Bim.API.DTO.Request;

namespace Prova2Bim.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EntrevistadosController : Controller
    {
        private readonly IEntrevistadosService _entrevistadosService;

        public EntrevistadosController(IEntrevistadosService entrevistadosService)
        {
            _entrevistadosService = entrevistadosService;
        }

        [HttpPost("api/EntrevistadosController/adicionar")]
        public IActionResult Adicionar(NovoEntrevistadoRequest novoEntrevistadoRequest)
        {
            _entrevistadosService.Adicionar(EntrevistadosFactory.NovoEntrevistado(NovoEntrevistadoRequest.Nome, NovoEntrevistadoRequest.Idade,
                NovoEntrevistadoRequest.CPF, NovoEntrevistadoRequest.Empregado, NovoEntrevistadoRequest.DescricaoEmprego,
                NovoEntrevistadoRequest.Aluguel, NovoEntrevistadoRequest.ValorAluguel, NovoEntrevistadoRequest.Telefone));


            return Ok("Entrevistado adicionado com sucesso!");
        }

        [HttpPut("api/EntrevistadosController/atualizar")]
        public IActionResult Atualizar(NovoEntrevistadoRequest atualizarEntrevistadoRequest)
        {
            _entrevistadosService.Atualizar(EntrevistadosFactory.EntrevistadoExistente(NovoEntrevistadoRequest.Nome, NovoEntrevistadoRequest.Idade,
                NovoEntrevistadoRequest.CPF, NovoEntrevistadoRequest.Empregado, NovoEntrevistadoRequest.DescricaoEmprego,
                NovoEntrevistadoRequest.Aluguel, NovoEntrevistadoRequest.ValorAluguel, NovoEntrevistadoRequest.Telefone));

            return Ok("Entrevistado atualizado com sucesso!");
        }

        [HttpGet("api/EntrevistadosController/obter_todos")]
        public IActionResult ObterTodos()
        {
            var ListaEntrevistados = _entrevistadosService.ObterTodos();

            if (ListaEntrevistados is null) return NotFound("Nenhuma Cartinha foi encontrada.");
            return Ok(ListaEntrevistados);
        }

        [HttpGet("api/Entrevistados/obter-por-cpf/{cpf}")]

        public IActionResult ObterPorCPF(int cpf)
        {
            var entrevistados = _entrevistadosService.ObterPorCPF(cpf);

            if (entrevistados is null) return NotFound("Entrevistado não encontrado.");
            return Ok(entrevistados);
        }
    }
}
