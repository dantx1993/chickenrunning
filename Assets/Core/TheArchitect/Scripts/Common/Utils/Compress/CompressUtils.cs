using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

using TheArchitect.Extensions;
using TheArchitect.Dependencies.SevenZip;

namespace TheArchitect.Utils
{
    public static class CompressUtils
    {
        public static byte[] CompressJsonModel<T>(T dataModel, CompressType type = CompressType.Gzip, int compressLevel = 0) => CompressString(dataModel.ToJson(), type, compressLevel);

        public static T DecompressJsonModel<T>(byte[] sourceData, CompressType type = CompressType.Gzip) => DecompressString(sourceData, type).ToObject<T>();

        public static byte[] CompressString(string text, CompressType type = CompressType.Gzip, int compressLevel = 0) => CompressByteArray(Encoding.UTF8.GetBytes(text), type, compressLevel);

        public static string DecompressString(byte[] sourceData, CompressType type = CompressType.Gzip)
        {
            byte[] bytes = DecompressByteArray(sourceData, type);
            return bytes != null ? Encoding.UTF8.GetString(bytes) : string.Empty;
        }

        public static byte[] CompressObject(object obj, CompressType type = CompressType.Gzip, int compressLevel = 0)
        {
            if (obj == null)
                return null;
            byte[] targetData = null;
            using (MemoryStream serializationStream = new MemoryStream())
            {
                new BinaryFormatter().Serialize(serializationStream, obj);
                targetData = serializationStream.ToArray();
            }
            return CompressByteArray(targetData, type, compressLevel);
        }

        public static T DecompressObject<T>(byte[] sourceData, CompressType type = CompressType.Gzip)
        {
            byte[] buffer = DecompressByteArray(sourceData, type);
            if (buffer == null)
                return default;
            using MemoryStream serializationStream = new MemoryStream();
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            serializationStream.Write(buffer, 0, buffer.Length);
            serializationStream.Seek(0L, SeekOrigin.Begin);
            return (T)binaryFormatter.Deserialize(serializationStream);
        }

        public static object DecompressObject(byte[] sourceData, CompressType type = CompressType.Gzip)
        {
            byte[] buffer = DecompressByteArray(sourceData, type);
            MemoryStream serializationStream = new MemoryStream();
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            serializationStream.Write(buffer, 0, buffer.Length);
            serializationStream.Seek(0L, SeekOrigin.Begin);
            return binaryFormatter.Deserialize(serializationStream);
        }

        public static byte[] CompressByteArray(byte[] targetData, CompressType type = CompressType.Gzip, int compressLevel = 0)
        {
            byte[] numArray = type switch
            {
                CompressType.Gzip => CompressGzip(targetData, compressLevel),
                CompressType.SevenZip => Compress7Zip(targetData, compressLevel),
                _ => targetData,
            };
            return numArray;
        }

        public static byte[] DecompressByteArray(byte[] sourceData, CompressType type = CompressType.Gzip)
        {
            byte[] numArray = null;
            switch (type)
            {
                case CompressType.Gzip:
                    try
                    {
                        numArray = DecompressGzip(sourceData);
                        break;
                    }
                    catch (Exception ex)
                    {
                        Log.Error("Use another compresion: \"Error with decompressed:" + ex.Message + "\"");
                        break;
                    }
                case CompressType.SevenZip:
                    try
                    {
                        numArray = Decompress7Zip(sourceData);
                        break;
                    }
                    catch (Exception ex)
                    {
                        Log.Error("Use another compresion: \"Error with decompressed:" + ex.Message + "\"");
                        break;
                    }
                default:
                    numArray = sourceData;
                    break;
            }
            return numArray;
        }

        private static byte[] DecompressGzip(byte[] gzip)
        {
            using (GZipStream gzipStream = new GZipStream(new MemoryStream(gzip), CompressionMode.Decompress))
            {
                byte[] buffer = new byte[4096];
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    int count;
                    do
                    {
                        count = gzipStream.Read(buffer, 0, 4096);
                        if (count > 0)
                            memoryStream.Write(buffer, 0, count);
                    }
                    while (count > 0);
                    return memoryStream.ToArray();
                }
            }
        }

        private static byte[] CompressGzip(byte[] raw, int compressLevel = 0)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
                    gzipStream.Write(raw, 0, raw.Length);
                return memoryStream.ToArray();
            }
        }

        private static byte[] Compress7Zip(byte[] inBytes, int compressLevel = 0)
        {
            MemoryStream inStream = new MemoryStream(inBytes);
            MemoryStream outStream = new MemoryStream();
            UI.CompressMemoryStream(ref inStream, ref outStream, compressLevel);
            byte[] array = outStream.ToArray();
            outStream.Flush();
            outStream.Close();
            return array;
        }

        private static byte[] Decompress7Zip(byte[] inBytes)
        {
            MemoryStream inStream = new MemoryStream(inBytes);
            MemoryStream outStream = new MemoryStream();
            UI.DecompressMemoryStream(ref inStream, ref outStream);
            byte[] array = outStream.ToArray();
            outStream.Flush();
            outStream.Close();
            return array;
        }

        public static string ZipString(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            MemoryStream memoryStream = new MemoryStream();
            using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
                gzipStream.Write(bytes, 0, bytes.Length);
            memoryStream.Position = 0L;
            byte[] numArray1 = new byte[memoryStream.Length];
            memoryStream.Read(numArray1, 0, numArray1.Length);
            byte[] numArray2 = new byte[numArray1.Length + 4];
            Buffer.BlockCopy(numArray1, 0, numArray2, 4, numArray1.Length);
            Buffer.BlockCopy(BitConverter.GetBytes(bytes.Length), 0, numArray2, 0, 4);
            return Convert.ToBase64String(numArray2);
        }

        public static string UnzipString(string compressedText)
        {
            byte[] buffer = Convert.FromBase64String(compressedText);
            using (MemoryStream memoryStream = new MemoryStream())
            {
                int int32 = BitConverter.ToInt32(buffer, 0);
                memoryStream.Write(buffer, 4, buffer.Length - 4);
                byte[] numArray = new byte[int32];
                memoryStream.Position = 0L;
                using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
                    gzipStream.Read(numArray, 0, numArray.Length);
                return Encoding.UTF8.GetString(numArray);
            }
        }
    }
}