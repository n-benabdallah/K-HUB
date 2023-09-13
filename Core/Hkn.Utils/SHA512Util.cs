using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Utils;

public static class SHA512Util
{
    public static string GetSHA512Hash(this Stream stream)
    {
        var hasher = SHA512.Create();
        var hash = hasher.ComputeHash(stream);
        return Convert.ToBase64String(hash);
    }
}
