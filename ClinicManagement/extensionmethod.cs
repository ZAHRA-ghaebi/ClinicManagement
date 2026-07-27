using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        public static void ClearAllTextBox(this Control control)
        {
            foreach (Control item in control.Controls)
            {
                if (item is TextBox)
                {
                     ((TextBox)item).Text = "";

                }
                if(item.HasChildren)
                {
                    ClearAllTextBox(item);
                }
            }
        }
    }
}
