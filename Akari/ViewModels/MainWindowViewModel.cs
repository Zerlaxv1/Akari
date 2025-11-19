using ReactiveUI;
using System.Reactive;
using System.IO;
using Avalonia.Platform.Storage;
using System.Threading.Tasks;

namespace Akari.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private string _gamePath = "";
    private string _validationMessage = "";

    public string GamePath
    {
        get => _gamePath;
        set => this.RaiseAndSetIfChanged(ref _gamePath, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        set => this.RaiseAndSetIfChanged(ref _validationMessage, value);
    }

    public ReactiveCommand<Unit, Unit> ValidatePathCommand { get; }

    public ReactiveCommand<IStorageProvider, Unit> SelectFolderCommand { get; }

    public MainWindowViewModel()
    {
        ValidatePathCommand = ReactiveCommand.Create(ValidateFilePath);

        SelectFolderCommand = ReactiveCommand.CreateFromTask<IStorageProvider>(SelectFileAsync);
    }

    private void ValidateFilePath()
    {
        
    }

    private async Task SelectFileAsync(IStorageProvider storageProvider)
    {
        var result = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions()
        {
            Title = "Sélectionner le fichier League of Legends.exe",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("League of Legends.exe")
                {
                    Patterns = new[] { "League of Legends.exe" }
                }
            }
        });
        
        if (result.Count > 0)
        {
            GamePath = result[0].Path.LocalPath;
        }
    }
}