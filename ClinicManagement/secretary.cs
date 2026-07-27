using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement
{
    internal class secretary:person
    {
        public string PersonnelCode {  get; set; }
        public string Shift {  get; set; }

        public override Result ValiDate()
        {
            var result=base.ValiDate();
            if (result.Success==false)
                return result;

            if (string.IsNullOrEmpty(PersonnelCode) || PersonnelCode.Length < 4)
                return Result.Failed("کد پرسنلی را کامل وارد کن");

            return Result.Ok();
        }
    }
}
