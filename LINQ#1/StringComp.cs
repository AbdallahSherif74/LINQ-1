using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_1
{
    internal class StringComp : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y,true);
        }
    }
}
