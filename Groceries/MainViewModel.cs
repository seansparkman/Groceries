using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Groceries;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    public partial string NewItem { get; set; } = string.Empty;

    public ObservableCollection<string> Items { get; } = [];

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void Add()
    {
        Items.Add(NewItem.Trim());
        NewItem = string.Empty;
    }

    private bool CanAdd() => !string.IsNullOrWhiteSpace(NewItem);
}
