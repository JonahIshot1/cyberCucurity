using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace transpoSitionEncryption
{
    public class KeyChar
    {
        public string original;
        public char Key;
        public int Pos;
        public KeyChar(char key, int pos, string original)
        {
            this.Key = key;
            this.Pos = pos;
            this.original = original;
        }
    }
}
