using Prova2Bim.Dominio.Entidades;
using Prova2Bim.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Prova2Bim.Data.Repositorio
{
    public class EntrevistadosRepository : IEntrevistadosRepository
    {
        private readonly string _connectionString;

        public EntrevistadosRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }



        public void Adicionar(Entrevistados entrevistados)
        {
            var sql = @"INSET INTO Entrevistados (Nome, Idade, CPF, Empregado, DescricaoEmprego, Alugel, ValorAluguel, Telefone)
                      VALUES ( @Nome, @Idade, @CPF, @Empregado, @DescricaoEmprego, @Alugel, @ValorAluguel, @Telefone)";

            using (var connection = new SqlConnetion(_connectionString))
            using (var cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Nome", entrevistados.Nome);
                cmd.Parameters.AddWithValue("@Idade", entrevistados.Idade);
                cmd.Parameters.AddWithValue("@CPF", entrevistados.CPF);
                cmd.Parameters.AddWithValue("@Empregado", entrevistados.Empregado);
                cmd.Parameters.AddWithValue("@DescricaoEmprego", entrevistados.DescricaoEmprego);
                cmd.Parameters.AddWithValue("@Alugel", entrevistados.Aluguel);
                cmd.Parameters.AddWithValue("@ValorAluguel", entrevistados.ValorAluguel);
                cmd.Parameters.AddWithValue("@Telefone", entrevistados.Telefone);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void Atualizar(Entrevistados entrevistado)
        {

            var sql = "UPDATE Entrevistado SET nome = @nome, , idade = @idade, cpf = @cpf, empregado = @empregado, descricaoemprego = @descricaoemprego, aluguel = @aluguel, valoraluguel = @valoraluguel, telefone = @telefone" +

              " WHERE idEntrevistado = @idEntrevistado";



            using (var conn = new SqlConnection(_connectionString))

            using (var cmd = new SqlCommand(sql, conn))

            {

                cmd.Parameters.AddWithValue("@nome", entrevistado.Nome);

                cmd.Parameters.AddWithValue("@idade", entrevistado.Idade);

                cmd.Parameters.AddWithValue("@cpf", entrevistado.CPF);

                cmd.Parameters.AddWithValue("@empregado", entrevistado.Empregado);

                cmd.Parameters.AddWithValue("@descricaoemprego", entrevistado.DescricaoEmprego);

                cmd.Parameters.AddWithValue("@aluguel", entrevistado.Aluguel);

                cmd.Parameters.AddWithValue("@valoraluguel", entrevistado.ValorAluguel);

                cmd.Parameters.AddWithValue("@telefone", entrevistado.Telefone);



                conn.Open();

                cmd.ExecuteNonQuery();

            }
        }


        public Entrevistados ObterPorCPF(int CPF)
        {
            var sql = "SELECT IdEntrevistado, Nome, Idade, CPF, Empregado, DescricaoEmprego, Alugel, ValorAluguel, Telefone";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@cpf", CPF);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Entrevistados
                            (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetInt32(2),
                                reader.GetString(3),
                                reader.GetBoolean(4),
                                reader.GetString(5),
                                reader.GetBoolean(6),
                                reader.GetInt32(7),
                                reader.GetString(8)
                                
                            );
                    }
                    return null;
                }
            }
        }

        public List<Entrevistados> ObterTodos()
        {
            var lista = new List<Entrevistados>();

            var sql = "SELECT IdEntrevistado, Nome, Idade, CPF, Empregado, DescricaoEmprego, Alugel, ValorAluguel, Telefone";

            using (var conn = new SqlConnection(_connectionString))

            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var produto = new Entrevistados
                            (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetInt32(2),
                                reader.GetString(3),
                                reader.GetBoolean(4),
                                reader.GetString(5),
                                reader.GetBoolean(6),
                                reader.GetInt32(7),
                                reader.GetString(8)

                            );
                        lista.Add(produto);
                    }
                }
            }
            return lista;
        }
    }
}
            
        
    
    


