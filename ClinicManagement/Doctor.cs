using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement
{
    public class Doctor : person
    {
        public string Specialties { get; set; } 
        public string MedicalCouncil {  get; set; }
        public override Result ValiDate()
        {
            var valiDate = base.ValiDate();
            if (!valiDate.Success)
                return valiDate;
            if (string.IsNullOrEmpty(Specialties))
                return Result.Failed("تخصص ها را  وارد کن");
            
            if (string.IsNullOrEmpty(MedicalCouncil))
                return Result.Failed("نظام پزشکی  را  وارد کن");
            if (!MedicalCouncil.All(char.IsDigit))
                return Result.Failed(" نظام پزشکی را به عدد وارد کن");

            return Result.Ok();
        }
    }
}
