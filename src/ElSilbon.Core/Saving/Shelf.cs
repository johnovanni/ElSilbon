using System.Text.Json;
using System.Text.Json.Serialization;

namespace ElSilbon.Core;

/// <summary>
/// Keeps things from one evening to the next, each in a small file. A file is written beside the old one first and then takes its place, so a power cut
/// never leaves half of one. A damaged file is set aside, and nothing ever stops the game.
/// </summary>
/// <param name="folder">Null: nothing is written, and everything is kept only while the game runs.</param>
public sealed class Shelf(string? folder)
{
    private static readonly JsonSerializerOptions How = new()
    {
        IgnoreReadOnlyProperties = true, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip, Converters = { new JsonStringEnumConverter() },
    };

    private readonly Dictionary<string, string> _kept = [];

    // What is newer in memory than on the disk, though it may be that it was removed.
    private readonly HashSet<string> _unsaved = [];

    // Files that are there and couldn't be read. Nothing is written over them.
    private readonly HashSet<string> _unread = [];
    private readonly List<string> _damaged = [];

    /// <summary>What the disk refuses, in words for the player. Null if all is well.</summary>
    public string? Problem => _unread.Count > 0 ? "A file of this game can't be read now. It is left alone, and what is new is kept only until you quit."
        : _unsaved.Count > 0 ? "This couldn't be saved on the disk, so it is kept only until you quit." : null;

    /// <summary>What has been set aside because it was damaged, since somebody last asked.</summary>
    public IReadOnlyList<string> TakeDamaged()
    {
        string[] names = [.. _damaged];
        _damaged.Clear();
        return names;
    }

    public void Put<T>(string name, T what)
    {
        string text = _kept[name] = JsonSerializer.Serialize(what, How);
        Try(name, () =>
        {
            Directory.CreateDirectory(folder!);
            string next = FileOf(name) + ".new";
            using (var file = new FileStream(next, FileMode.Create, FileAccess.Write))
            {
                file.Write(System.Text.Encoding.UTF8.GetBytes(text));
                file.Flush(true);
            }

            File.Move(next, FileOf(name), true);
        });
    }

    /// <returns>Null if there is none, or if it can't be read. If it is damaged, it has been set aside.</returns>
    public T? Get<T>(string name) where T : class
    {
        string? text = _kept.GetValueOrDefault(name);
        if (folder is not null && !_unsaved.Contains(name))
        {
            try
            {
                text = File.Exists(FileOf(name)) ? File.ReadAllText(FileOf(name)) : null;
                _unread.Remove(name);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // What is in memory will do, if there is anything.
                _unread.Add(name);
            }
        }

        if (text is null)
            return null;
        try
        {
            if (JsonSerializer.Deserialize<T>(text, How) is { } what)
                return what;
        }
        catch (Exception e) when (e is JsonException or NotSupportedException or ArgumentException)
        {
            // Nonsense, like an empty file.
        }

        SetAside(name);
        return null;
    }

    public void Remove(string name)
    {
        _kept.Remove(name);
        Try(name, () =>
        {
            if (File.Exists(FileOf(name)))
                File.Delete(FileOf(name));
        });
    }

    /// <summary>Out of the way, but not deleted: somebody may want to look at it.</summary>
    public void SetAside(string name)
    {
        _kept.Remove(name);
        Try(name, () =>
        {
            int number = 1;
            while (File.Exists(Path.Combine(folder!, $"{name}.damaged-{number}.json")))
                number++;
            File.Move(FileOf(name), Path.Combine(folder!, $"{name}.damaged-{number}.json"));
            _damaged.Add(name);
        });
        // Still in the way: then at least nothing is written over it.
        if (_unsaved.Contains(name))
            _unread.Add(name);
    }

    private string FileOf(string name) => Path.Combine(folder!, name + ".json");

    private void Try(string name, Action write)
    {
        if (folder is null)
            return;
        _unsaved.Add(name);
        if (_unread.Contains(name))
            return;
        try
        {
            write();
            _unsaved.Remove(name);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            // Problem says so.
        }
    }
}
