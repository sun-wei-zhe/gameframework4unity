using System.Security.Cryptography;
using System.Text;
using System;
using System.IO;

public class HashUtil
{
    public static bool IsMd5Match(string filePath, string expectedMd5)
    {
        if (!File.Exists(filePath) || string.IsNullOrEmpty(expectedMd5))
        {
            return false;
        }

        string localMd5 = ComputeFileMd5(filePath);
        return string.Equals(localMd5, expectedMd5, StringComparison.OrdinalIgnoreCase);
    }

    public static string ComputeFileMd5(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return string.Empty;
        }

        using var md5 = MD5.Create();
        using var stream = File.OpenRead(filePath);
        var builder = new StringBuilder();
        foreach (byte b in md5.ComputeHash(stream))
        {
            builder.Append(b.ToString("x2"));
        }

        return builder.ToString();
    }
}