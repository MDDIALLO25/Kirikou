using System.Text.Json;
using Kirikou.Models;
using Microsoft.JSInterop;

namespace Kirikou.Services;

public class ScoreService
{
    private const string StorageKey = "kirikou.scores";

    public const int TopCount = 5;

    private readonly IJSRuntime _js;
    private List<ScoreEntry> _entries = new List<ScoreEntry>();
    private bool _loaded;

    public ScoreService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task LoadAsync()
    {
        string? json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);

        _entries = new List<ScoreEntry>();
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                List<ScoreEntry>? read = JsonSerializer.Deserialize<List<ScoreEntry>>(json);
                if (read != null)
                {
                    _entries = read;
                }
            }
            catch (JsonException)
            {
                // JSON invalide : on l'ignore, il sera remplacé à la prochaine sauvegarde.
                _entries = new List<ScoreEntry>();
            }
        }

        _loaded = true;
    }

    public List<ScoreEntry> GetTop5(string difficulty)
    {
        // 1. On garde seulement les scores de cette difficulté.
        var sameDifficulty = new List<ScoreEntry>();
        foreach (ScoreEntry entry in _entries)
        {
            if (entry.Difficulty == difficulty)
            {
                sameDifficulty.Add(entry);
            }
        }

        sameDifficulty.Sort(CompareEntries);

        var top = new List<ScoreEntry>();
        for (int i = 0; i < sameDifficulty.Count && i < TopCount; i++)
        {
            top.Add(sameDifficulty[i]);
        }
        return top;
    }

    public async Task SaveAsync(ScoreEntry entry)
    {
        // On charge d'abord, pour ne pas écraser les scores déjà enregistrés.
        if (!_loaded)
        {
            await LoadAsync();
        }

        _entries.Add(entry);

        var kept = new List<ScoreEntry>();
        foreach (string difficulty in Level.Difficulties)
        {
            kept.AddRange(GetTop5(difficulty));
        }
        _entries = kept;

        string json = JsonSerializer.Serialize(_entries);
        await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
    }

    public bool IsVillageSaved()
    {
        foreach (string difficulty in Level.Difficulties)
        {
            if (GetTop5(difficulty).Count == 0)
            {
                return false; // aucune victoire dans cette difficulté
            }
        }
        return true;
    }

    private static int CompareEntries(ScoreEntry a, ScoreEntry b)
    {
        if (a.Score != b.Score)
        {
            return b.Score - a.Score;
        }
        return a.TimeUsed - b.TimeUsed;
    }
}
