using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement
{
    internal class DrManager
    {
        private static List<Doctor> doctors=new List<Doctor>();
        public List<Doctor> GetDr()
        {
            return new List<Doctor>(doctors);
        }
        public Result AddDr(Doctor doctor)
        {
            var validate = doctor.ValiDate();

            if (!validate.Success)
                return validate;
            doctors.Add(doctor);
            return Result.Ok();
        }
        public void DeleteDr(int id)
        {
            for (int i = 0; i < doctors.Count; i++)
                if (doctors[i].ID == id)
                {
                    doctors.RemoveAt(i);
                    break;
                }

        }
        public int NewID()
        {
            if(doctors.Count==0) 
                return 1;
            else
                return doctors[doctors.Count-1].ID+1;
        }
    }

}
