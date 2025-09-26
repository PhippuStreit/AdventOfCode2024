namespace LoadFile;

public class FileLoader
{
    public string[] LoadLines(string filePath)
    {
        return System.IO.File.ReadAllLines(filePath);
    }
}
