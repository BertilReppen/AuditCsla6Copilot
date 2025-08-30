using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class KonsDiagnoseData
    {
        public string PatientEncounterExternalIdExtension = string.Empty;
        public string PatientSwitchExternalIdExtension =  string.Empty;
        public string UserExternalIdExtension = string.Empty;

        public long fpasientnr1;
        public string fkonsultdato = string.Empty;
        public long fepisode;
        //public string ikonsdiagnosenummer;

        public string fdiagnosenr0 = string.Empty;
        public string fdiagnosenr1 = string.Empty;
        public string fdiagnosenr2 = string.Empty;

        public string fKonsultasjonsDiagnose0 = string.Empty;
        public string fKonsultasjonsDiagnose1 = string.Empty;
        public string fKonsultasjonsDiagnose2 = string.Empty;

        public string fCODESYSTEM0 = string.Empty;
        public string fCODESYSTEM1 = string.Empty;
        public string fCODESYSTEM2 = string.Empty;

        public string fCODESYSTEMVERSION0 = string.Empty;
        public string fCODESYSTEMVERSION1 = string.Empty;
        public string fCODESYSTEMVERSION2 = string.Empty;


        public string fCODESYSTEMNAME0 = string.Empty;
        public string fCODESYSTEMNAME1 = string.Empty;
        public string fCODESYSTEMNAME2 = string.Empty;

        public short fdiagnoseorgan0;
        public short fdiagnoseorgan1;
        public short fdiagnoseorgan2;
    }
}
