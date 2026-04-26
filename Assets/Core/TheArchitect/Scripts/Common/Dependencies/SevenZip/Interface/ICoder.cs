using System.IO;

namespace TheArchitect.Dependencies.SevenZip
{
    public interface ICoder
    {
        void Code(Stream inStream, Stream outStream, long inSize, long outSize, ICodeProgress progress);
    }   
}
