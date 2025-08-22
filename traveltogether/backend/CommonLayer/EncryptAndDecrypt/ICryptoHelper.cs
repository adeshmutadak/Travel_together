using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLayer.EncryptAndDecrypt
{
    public interface ICryptoHelper
    {
        string Encrypt(string plainText);
        string Decrypt(string plainText);


    }
}
