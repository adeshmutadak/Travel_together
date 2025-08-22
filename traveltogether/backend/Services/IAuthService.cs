using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Travel_Together.Entity.Request;
using Travel_Together.Models;

namespace Services
{
    public interface IAuthService
    {
        public User Register(RegistedRequest request);
    }
}
