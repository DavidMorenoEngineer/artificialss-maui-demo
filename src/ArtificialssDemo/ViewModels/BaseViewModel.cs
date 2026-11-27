using CommunityToolkit.Mvvm.ComponentModel;

namespace ArtificialssDemo.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    public bool IsNotBusy => !IsBusy;

    /// <summary>Runs an async load once, guarding against re-entrancy.</summary>
    protected async Task RunBusyAsync(Func<Task> work)
    {
        if (IsBusy) return;
        try { IsBusy = true; await work(); }
        finally { IsBusy = false; }
    }

    protected static Dictionary<string, object> Id(string id) => new() { ["id"] = id };
}
