using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Travel_Together.Entity.Request
{
    public class RegistedRequest
    {
        public string? full_name { get; set; }
        public string? email { get; set; }
        public string? password { get; set; }
        public string? photoBase64 { get; set; }
    }
}
