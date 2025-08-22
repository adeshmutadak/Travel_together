using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLayer.CommonResponse
{
    public class GeneralResponse<T>
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public int Status { get; set; }
        public T Data { get; set; }

        public GeneralResponse() { }

        public GeneralResponse(T data, string message = "Success", bool success = true, int status = 200)
        {
            Data = data;
            Message = message;
            Success = success;
            Status = status;
        }
    }

}
