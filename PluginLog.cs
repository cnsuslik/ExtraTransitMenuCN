using System.Text;

namespace ExtraTransitMenu;

public sealed class PluginLog : IDisposable
{
    private readonly object gate = new();
    private readonly StreamWriter? writer;

    public PluginLog(string filePath)
    {
        this.FilePath = filePath;
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            this.writer = new StreamWriter(
                new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
            {
                AutoFlush = true,
            };
        }
        catch
        {
            this.writer = null;
        }
    }

    public string FilePath { get; }

    public void Write(string message)
    {
        if (this.writer is null)
        {
            return;
        }

        lock (this.gate)
        {
            try
            {
                this.writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {message}");
            }
            catch
            {
                // A broken probe log must not affect the game.
            }
        }
    }

    public void Dispose()
    {
        lock (this.gate)
        {
            this.writer?.Dispose();
        }
    }
}
