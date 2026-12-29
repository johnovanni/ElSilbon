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
        IgnoreReadOnlyProperties = true, RespectNullableAnnotations = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip, Converters = { new JsonStringEnumConverter() },
    };

    private readonly Dictionary<string, string> _kept = [];

    /// <summary>Why the last thing couldn't be written, in words for the player. Null if all is well.</summary>
    public string? Problem { get; private set; }

    public void Put<T>(string name, T what)
    {
        string text = _kept[name] = JsonSerializer.Serialize(what, How);
        Try(() =>
        {
            Directory.CreateDirectory(folder!);
            string next = FileOf(name) + ".new";
            File.WriteAllText(next, text);
            File.Move(next, FileOf(name), true);
        });
    }

    /// <returns>Null if there is none, or if it can't be read. Then it has been set aside.</returns>
    public T? Get<T>(string name) where T : class
    {
        string? text = _kept.GetValueOrDefault(name);
        if (folder is not null)
        {
            try
            {
                if (File.Exists(FileOf(name)))
                    text = File.ReadAllText(FileOf(name));
                else if (Problem is null)
                    return null;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // What is in memory will do.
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
        Try(() => File.Delete(FileOf(name)));
    }

    /// <summary>Out of the way, but not deleted: somebody may want to look at it.</summary>
    public void SetAside(string name)
    {
        _kept.Remove(name);
        Try(() =>
        {
            int number = 1;
            while (File.Exists(Path.Combine(folder!, $"{name}.damaged-{number}.json")))
                number++;
            File.Move(FileOf(name), Path.Combine(folder!, $"{name}.damaged-{number}.json"));
        });
    }

    private string FileOf(string name) => Path.Combine(folder!, name + ".json");

    private void Try(Action write)
    {
        if (folder is null)
            return;
        try
        {
            write();
            Problem = null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            Problem = $"This couldn't be saved on the disk, so it is kept only until you quit. ({e.GetType().Name})";
        }
    }
}
