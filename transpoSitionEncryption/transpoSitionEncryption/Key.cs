using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace transpoSitionEncryption
{
    public class Key
    {
        public string original;
        public KeyChar[] NewKey;
        public int length;

        public Key(string key)
        {
            length = key.Length;
            NewKey = new KeyChar[key.Length];
            char[] newK = new char[key.Length];
            for (int i = 0; i < newK.Length; i++)
            {
                newK[i] = key[i];
                NewKey[i] = new KeyChar(key[i],i,original);
            }
            bool notSwap = false;
            while (!notSwap)
            {
                notSwap = true;
                for (int i = 0; i < NewKey.Length - 1; i++)
                {
                    if (NewKey[i].Key.CompareTo(NewKey[i + 1].Key) > 0)
                    {
                        notSwap = false;
                        KeyChar tempValue = NewKey[i + 1];
                        NewKey[i + 1] = NewKey[i];
                        NewKey[i] = tempValue;
                    }
                }
            }
        }
    }
}
            