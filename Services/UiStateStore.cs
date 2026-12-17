using System.IO;
using System.Text.Json;

namespace CrtSharp.Services;

public sealed class UiState
{
    public double SidebarWidth { get; set; } = 260;
}

public sealed class UiStateStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _filePath;

    public UiStateStore()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "CrtSharp");
        Directory.CreateDirectory(directory);
        _filePath = Path.Combine(directory, "ui-state.json");
    }

    public UiState Load()
    {
        if (!File.Exists(_filePath))
        {
            return new UiState();
        }

        try
        {
            var state = JsonSerializer.Deserialize<UiState>(
                File.ReadAllText(_filePath), JsonOptions) ?? new UiState();
            if (!double.IsFinite(state.SidebarWidth) || state.SidebarWidth < 170 || state.SidebarWidth > 2000)
            {
                state.SidebarWidth = 260;
            }
            return state;
        }
        catch (JsonException)
        {
            return new UiState();
        }
    }

    public void Save(UiState state)
    {
        var temporaryPath = _filePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(state, JsonOptions));
        File.Move(temporaryPath, _filePath, overwrite: true);
    }
}
