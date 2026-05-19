public class Tarefa {
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public DateTime? Prazo { get; set; }
    public string Status { get; set; }
    public int UsuarioId { get; set; }

    public string StatusColor => Status switch {
        "Pendente" => "#FFD700",   // Amarelo
        "Concluído" => "#DEFF9A",  // Verde Task
        "Atrasado" => "#FF6B6B",   // Vermelho
        _ => "#944388"
    };
}