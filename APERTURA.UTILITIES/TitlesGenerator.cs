using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apertura.Utilities
{
    public class TitlesGenerator
    {

        public static string GenerateSfmPatientPortalTitle(string patientName, string patientFnr, string patientBirthtimeString)
        {
            var title = $"Helsenett SFM Portal pasient {patientName}, fødselsdato {patientBirthtimeString} , fnr {patientFnr}";

            return title;
        }
    }
}
