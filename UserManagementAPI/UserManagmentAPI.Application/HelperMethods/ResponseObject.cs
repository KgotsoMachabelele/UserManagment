using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentAPI.Application.HelperMethods
{
    public class ResponseObject<T>
    {
        public bool isSuccess {  get; set; }
        public string Message {  get; set; }

        public T Data { get; set; }

        public ResponseObject(bool success, string message, T data = default)
        { 
            isSuccess = success;
            Message = message;
            Data = data;
        
        }
    }
}
