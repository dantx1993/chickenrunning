using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheArchitect.Dependencies.SevenZip
{
    public interface ICodeProgress
    {
        void SetProgress(long inSize, long outSize);
    }
}
