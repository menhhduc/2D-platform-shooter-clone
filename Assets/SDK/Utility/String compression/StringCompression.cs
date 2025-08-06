using System;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using System.IO;

public static class StringCompression
{
    // Nodejs server use: https://www.npmjs.com/package/pako
    // Client use: http://icsharpcode.github.io/SharpZipLib/
    // http://www.sebaslab.com/how-to-compress-and-decompress-binary-stream-in-unity/
    // https://gist.github.com/bma73/110205f1f7fc1fa3a0d1

    public static byte[] Compress(string input)
    {
        if (string.IsNullOrEmpty(input))
            return null;

        using (Stream memOutput = new MemoryStream())
        {
            using (DeflaterOutputStream deflateOutput = new DeflaterOutputStream(memOutput))
            {
                using (StreamWriter writer = new StreamWriter(deflateOutput))
                {
                    writer.Write(input);

                    writer.Flush();
                    deflateOutput.Finish();

                    byte[] bytes = new byte[memOutput.Length];
                    memOutput.Seek(0, SeekOrigin.Begin);
                    memOutput.Read(bytes, 0, bytes.Length);

                    return bytes;
                }
            }
        }
    }

    public static string DeCompress(byte[] compressedData)
    {
        if (compressedData == null || compressedData.Length == 0)
            return string.Empty;

        using (Stream memInput = new MemoryStream(compressedData))
        {
            using (InflaterInputStream inflateInput = new InflaterInputStream(memInput))
            {
                using (StreamReader reader = new StreamReader(inflateInput))
                {
                    string text = string.Empty;

                    try
                    {
                        text = reader.ReadToEnd();
                    }
                    catch
                    {
                    }

                    return text;
                }
            }
        }
    }

    public static string CompressToString(string input)
    {
        byte[] compress = Compress(input);
        return Convert.ToBase64String(compress);
    }
}