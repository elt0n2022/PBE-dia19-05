using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

public partial class TarefasViewModel : ObservableObject
{
    private readonly TaskService _taskService;

    [ObservableProperty]
    ObservableCollection<Tarefa> tarefas;

    public TarefasViewModel()
    {
        _taskService = new TaskService();
        Tarefas = new ObservableCollection<Tarefa>();
        CarregarTarefas();
    }

    public async void CarregarTarefas()
    {
        var lista = await _taskService.GetTarefasAsync();
        foreach (var t in lista)
        {
            Tarefas.Add(t);
        }
    }
}