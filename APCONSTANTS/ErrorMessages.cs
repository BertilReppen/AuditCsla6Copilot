using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants
{
    public static class ErrorMessages
    {
        public static string ServerProviderIsNotFound = "Informasjon om mottaker inneholder feil data. Vi kan ikke sende en melding til ham";
        public static string InstutionIsNotFound = "Organisasjonen eksisterer, men den inneholder ingen data. Sjekk organisasjons registrering";
        public static string DepartmentIsNotFound = "Avdeling for tjenesteleverandør er påkrevd. Melding kan ikke sendes. Sjekk organisasjons registrering";
        public static string ThereIsErrorCheckFeilTabForDetails = "Det fins feil. Sjekk kategorien 'Feil' for detaljer";
        public static string OnsketSvarPrioritetIsRequired = "Du må velge en 'Ønsket svar prioritet'";
        public static string ProblemstillingIsRequired = "'Problemstilling' er påkrevd";
        public static string UsKodeIsRequired = "Us. Kode er påkrevd";
        public static string ReceiverIsRequired = "Mottaker er påkrevd";
    }
}
