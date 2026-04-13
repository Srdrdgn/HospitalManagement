using LogicLayer.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interfaces
{
    public interface IPatientDAL
    {
        public bool addPatient(Patient patient);
        public bool removePatient(int patientID);
        public bool updatePatient(Patient patient);
        public List<Patient> GetAllPatients();
        public Patient GetPatient(int patientID);
    }
}
