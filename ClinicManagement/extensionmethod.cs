using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement
{
    public static class extensionmethod
    {
       
        public static string IsMobileNumber(this string mobileNumber,string defultValu="0")
        {
        
            if (mobileNumber.All(char.IsDigit) 
                &&mobileNumber.StartsWith("09")
                && mobileNumber.Length==11
                && !string.IsNullOrEmpty(mobileNumber))
                return mobileNumber;
            else
                return defultValu;

        }
    }
}
