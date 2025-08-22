using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLayer
{
    public interface ITokenService
    {
        string GenerateToken(int id, string name, string role);
    }
}
