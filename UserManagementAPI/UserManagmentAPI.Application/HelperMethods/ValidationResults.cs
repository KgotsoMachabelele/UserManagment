using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentAPI.Application.HelperMethods
{
    public class ValidationResults
    {
        public bool isValid {  get; set; }
        public string Message { get; set; }


        public ValidationResults(bool isValid, string message)
        {
            this.isValid = isValid;
            this.Message = message;
        
        }
    }
}
