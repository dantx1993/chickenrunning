using System;

namespace TheArchitect.Dependencies.SevenZip
{
    internal class InvalidParamException : ApplicationException
    {
        public InvalidParamException() : base("Invalid Parameter")
        {
        }
    }
}
