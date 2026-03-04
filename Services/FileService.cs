namespace ImageCaching.Services;

public class FileService
{
    public long GetTimeTicks(string filename)
    {
        string path = $"images/{filename}";

        if (File.Exists(path))
        {
            return File.GetLastWriteTimeUtc(path).Ticks;
        }

        return -1;
    }

    public Stream? GetStream(string filename)
    {
        string path = $"images/{filename}";

        if (File.Exists(path))
        {
            return File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        return null;
    }
}