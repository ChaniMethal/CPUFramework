using System;
using System.Collections.Generic;
using System.Text;

namespace CPUFramework
{
    internal class CPUDevException : Exception
    {
        public CPUDevException(string? message, Exception? innerexception) : base(message, innerexception)
        {

        }
    }
}