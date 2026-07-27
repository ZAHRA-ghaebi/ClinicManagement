using System;

namespace ClinicManagement
{
    public class Patient:person
    {
        public Patient(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }
        private string nationalCode;

        public string NationalCode
        {
            get { return nationalCode; }
            set { nationalCode = value; }
        }

        public string MobileNumber { get; set; }

        public override Result ValiDate()
        {
            var valiDate = base.ValiDate();
            if (!valiDate.Success)
                return valiDate;
            if (NationalCode.Length != 10)
            {
                return Result.Failed("کدملی باید 10 رقمی باشد");
            }
            if (string.IsNullOrEmpty(nationalCode))
            {
                return Result.Failed(" لطفا کدملی را وارد کنید");
            }
            string isMobil=MobileNumber.IsMobileNumber();
            if (isMobil=="0")
            {
                return Result.Failed("شماره موبایل رادرست وارد کنید");
            }

            return Result.Ok();
        }

    }
}
