using System;
using System.IO;

public class PathConverter
{
    /// <summary>
    /// Converts an absolute path to a relative path based on a given base directory.
    /// </summary>
    /// <param name="absolutePath">The absolute path to convert.</param>
    /// <param name="baseDirectory">The base directory to calculate the relative path from.</param>
    /// <returns>The relative path.</returns>
    public static string ConvertToRelativePath(string absolutePath, string baseDirectory)
    {
        if (string.IsNullOrEmpty(absolutePath)) throw new ArgumentNullException(nameof(absolutePath));
        if (string.IsNullOrEmpty(baseDirectory)) throw new ArgumentNullException(nameof(baseDirectory));

        Uri baseUri = new Uri(AppendDirectorySeparator(baseDirectory));
        Uri absoluteUri = new Uri(absolutePath);

        if (!baseUri.IsBaseOf(absoluteUri))
        {
            throw new ArgumentException("The base directory is not a parent of the absolute path.");
        }

        Uri relativeUri = baseUri.MakeRelativeUri(absoluteUri);
        return Uri.UnescapeDataString(relativeUri.ToString().Replace('/', Path.DirectorySeparatorChar));
    }

    /// <summary>
    /// Ensures the directory path has a trailing directory separator.
    /// </summary>
    /// <param name="path">The directory path.</param>
    /// <returns>The path with a trailing directory separator.</returns>
    private static string AppendDirectorySeparator(string path)
    {
        return path.EndsWith(Path.DirectorySeparatorChar.ToString()) ? path : path + Path.DirectorySeparatorChar;
    }
}
