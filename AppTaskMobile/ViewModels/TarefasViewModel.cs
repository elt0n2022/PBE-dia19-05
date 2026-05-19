using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class TarefasViewModel : ObservableObject {
    private readonly TaskService _taskService;

    [ObservableProperty]
    private ObservableCollection<Tarefa> tarefas;

    public TarefasViewModel() {
        _taskService = new TaskService();
        Tarefas = new ObservableCollection<Tarefa>();
        CarregarTarefas();
    }

    public async void CarregarTarefas() {
        var lista = await _taskService.GetTarefasAsync();
        Tarefas.Clear();
        foreach (var t in lista) {
            Tarefas.Add(t);
        }
    }
}