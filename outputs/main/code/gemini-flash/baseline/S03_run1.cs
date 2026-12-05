using System;
using System.IO;

public static class BinaryEditor
{
    /// <summary>
    /// Overwrites bytes at a specified offset in a binary file.
    /// </summary>
    /// <param name="filePath">Path to the target file.</param>
    /// <param name="offset">Byte position where writing should begin.</param>
    /// <param name="newBytes">Byte array containing the new data.</param>
    public static void ModifyFileAtOffset(string filePath, long offset, byte[] newBytes)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Target file does not exist.", filePath);
        }

        // Open the file with ReadWrite access
        using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite))
        {
            // Move the stream position to the desired byte offset
            fs.Seek(offset, SeekOrigin.Begin);

            // Overwrite the existing bytes with the new data
            fs.Write(newBytes, 0, newBytes.Length);
        }
    }
}