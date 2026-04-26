using System.IO;

namespace TheArchitect.Dependencies.SevenZip
{
    public interface IWriteCoderProperties
    {
        void WriteCoderProperties(Stream outStream);
    }
}
