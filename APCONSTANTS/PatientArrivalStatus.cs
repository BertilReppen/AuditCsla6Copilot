using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace APConstants
{
    public static class PatientArrivalStatus
    {
        public const string BlankCode = "unknown";
        public const string BlankDisplay = "   ";

        //public const string NotArrivedCode = "not-arrived";
        //public const string NotArrivedDisplay = "Ikke møtt";

        public const string ArrivedCode = "arrived";
        public const string ArrivedDisplay = "Møtt";

        public const string RejectedToArriveCode = "rejected";
        public const string RejectedToArriveDisplay = "Avbestilt";

      
        public const string LaterArrivesCode = "later-arrives";
        public const string LaterArrivesDisplay = "Forsinket";

        public const string SickCode = "sick";
        public const string SickDisplay = "Syk";

        public const string HelperFinished = "helper";
        public const string HelperFinishedDisplay = "Ferdig hjelpepersonell";

        public const string HasPaid = "paid";
        public const string HasPaidDisplay = "Betalt";

    }
}
