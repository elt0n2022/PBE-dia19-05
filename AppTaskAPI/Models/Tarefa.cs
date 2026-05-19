public class Tarefa {
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public DateTime? Prazo { get; set; }
    public string Status { get; set; } // Pendente, Em Andamento, Concluído
    public int UsuarioId { get; set; }
}