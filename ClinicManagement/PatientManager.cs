using System.Collections.Generic;
using System.Security.Policy;
using System.Windows.Forms.VisualStyles;

namespace ClinicManagement
{
    internal class PatientManager
    {
        private static List<Patient> patients = new List<Patient>();

        public List<Patient> GetPatients()
        {
            return new List<Patient>(patients);
        }


        public Result AddPatient(Patient patient)
        {
            var validate = patient.ValiDate();

            if (!validate.Success)
                return validate;

            patients.Add(patient);
            return Result.Ok();
        }
        public int NewID()
        {
            if (patients.Count == 0)
                return 1;
            else
                return patients[patients.Count - 1].ID + 1;
        }
        public void RemoveByID(int ID)
        {
            for (int i = 0; i < patients.Count; i++)
            {
                if (patients[i].ID == ID)
                {
                    patients.RemoveAt(i);
                    break;
                }
            }

        }
    }
}
