using System;

namespace TheArchitect.Dependencies.SevenZip
{
    internal class DataErrorException : ApplicationException
    {
        public DataErrorException() : base("Data Error")
        {
        }
    }
}
