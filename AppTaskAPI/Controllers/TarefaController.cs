using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using Dapper;

namespace AppTask.API.Controllers // Certifique-se de usar o namespace correto do seu projeto
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TarefaController : ControllerBase 
    {
        private readonly string _connectionString;

        public TarefaController(IConfiguration config) 
        {
            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("String de conexão 'DefaultConnection' não configurada.");
        }

        // Método auxiliar seguro para extrair o ID do usuário através das Claims do Token JWT
        private int ObterUsuarioIdLogado() 
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null)
            {
                throw new UnauthorizedAccessException("Usuário não identificado no token de autenticação.");
            }
            return int.Parse(claim.Value);
        }

        [HttpGet]
        public IActionResult Get() 
        {
            try 
            {
                using var db = new SqlConnection(_connectionString);
                int usuarioId = ObterUsuarioIdLogado();
                
                var tarefas = db.Query<Tarefa>(
                    "SELECT * FROM Tarefas WHERE UsuarioId = @usuarioId ORDER BY DataCriacao DESC", 
                    new { usuarioId }
                );
                
                return Ok(tarefas);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, new { Mensagem = "Erro ao buscar tarefas.", Detalhe = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] Tarefa tarefa) 
        {
            if (tarefa == null || string.IsNullOrWhiteSpace(tarefa.Titulo))
                return BadRequest("O título da tarefa é obrigatório.");

            try 
            {
                using var db = new SqlConnection(_connectionString);
                tarefa.UsuarioId = ObterUsuarioIdLogado();
                
                string sql = "INSERT INTO Tarefas (Titulo, Descricao, Prazo, Status, UsuarioId) " +
                             "VALUES (@Titulo, @Descricao, @Prazo, 'Pendente', @UsuarioId)";
                
                db.Execute(sql, tarefa);
                return Ok(new { Mensagem = "Tarefa criada com sucesso!" });
            }
            catch (Exception ex) 
            {
                return StatusCode(500, new { Mensagem = "Erro ao salvar a tarefa.", Detalhe = ex.Message });
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] Tarefa tarefa) 
        {
            if (tarefa == null || tarefa.Id <= 0 || string.IsNullOrWhiteSpace(tarefa.Titulo))
                return BadRequest("Dados da tarefa inválidos para atualização.");

            try 
            {
                using var db = new SqlConnection(_connectionString);
                
                // Força a validação de segurança: o usuário logado só altera as próprias tarefas
                tarefa.UsuarioId = ObterUsuarioIdLogado();
                
                string sql = "UPDATE Tarefas SET Titulo = @Titulo, Descricao = @Descricao, Prazo = @Prazo, Status = @Status " +
                             "WHERE Id = @Id AND UsuarioId = @UsuarioId";
                
                int linhasAfetadas = db.Execute(sql, tarefa);
                
                if (linhasAfetadas == 0) 
                    return NotFound(new { Mensagem = "Tarefa não encontrada ou você não tem permissão para editá-la." });
                
                return Ok(new { Mensagem = "Tarefa atualizada com sucesso!" });
            }
            catch (Exception ex) 
            {
                return StatusCode(500, new { Mensagem = "Erro ao atualizar a tarefa.", Detalhe = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) 
        {
            if (id <= 0)
                return BadRequest("ID de tarefa inválido.");

            try 
            {
                using var db = new SqlConnection(_connectionString);
                int usuarioId = ObterUsuarioIdLogado();
                
                string sql = "DELETE FROM Tarefas WHERE Id = @id AND UsuarioId = @usuarioId";
                int linhasAfetadas = db.Execute(sql, new { id, usuarioId });
                
                if (linhasAfetadas == 0)
                    return NotFound(new { Mensagem = "Tarefa não encontrada ou você não tem permissão para excluí-la." });

                return Ok(new { Mensagem = "Tarefa excluída com sucesso!" });
            }
            catch (Exception ex) 
            {
                return StatusCode(500, new { Mensagem = "Erro ao excluir a tarefa.", Detalhe = ex.Message });
            }
        }
    }
}