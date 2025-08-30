using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApInterfaces.HL7Constants;

namespace APConstants
{
    public  class DialogMeldingCodeDnHelper
    {
        public static Tuple<string, string> GetCodeDnByDialogMeldingType(string messageType)
        {
            Tuple<string, string> output = null;

            switch (messageType)
            {
                case kithMeldingsFunksjon.DialogMelding_1_1.Foresporsel:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.Foresporsel,
                                                     kithMeldingsFunksjon.DialogMelding_1_1.Foresporsel_DisplayName);
                    break;
                
                case kithMeldingsFunksjon.DialogMelding_1_1.TIL_ARKIVERING:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.TIL_ARKIVERING,
                        kithMeldingsFunksjon.DialogMelding_1_1.TIL_ARKIVERING_DisplayName);
                    break;
                case kithMeldingsFunksjon.DialogMelding_1_1.Svar_pa_foresporsel:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.Svar_pa_foresporsel,
                        kithMeldingsFunksjon.DialogMelding_1_1.Svar_pa_foresporsel_DisplayName);
                    break;
                case kithMeldingsFunksjon.DialogMelding_1_1.OVERFORING_JOURNAL:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.OVERFORING_JOURNAL,
                        kithMeldingsFunksjon.DialogMelding_1_1.OVERFORING_JOURNAL_DisplayName);
                    break;
                case kithMeldingsFunksjon.DialogMelding_1_1.Notat:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.Notat,
                        kithMeldingsFunksjon.DialogMelding_1_1.Notat_DisplayName);
                    break;
                case kithMeldingsFunksjon.DialogMelding_1_1.FORSIKRING:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.FORSIKRING,
                        kithMeldingsFunksjon.DialogMelding_1_1.FORSIKRING_DisplayName);
                    break;
                case kithMeldingsFunksjon.DialogMelding_1_1.HELSEFAGLIG:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.HELSEFAGLIG,
                        kithMeldingsFunksjon.DialogMelding_1_1.HELSEFAGLIG_DisplayName);
                    break;
                case kithMeldingsFunksjon.DialogMelding_1_1.DIALOG_STATUS_HENVISNING:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.DIALOG_STATUS_HENVISNING,
                        kithMeldingsFunksjon.DialogMelding_1_1.DIALOG_STATUS_HENVISNING_DisplayName);
                    break;
                case kithMeldingsFunksjon.DialogMelding_1_1.Avviksmelding:
                    output = new Tuple<string, string>(kithMeldingsFunksjon.DialogMelding_1_1.Avviksmelding,
                        kithMeldingsFunksjon.DialogMelding_1_1.Avviksmelding_DisplayName);
                    break;
            }


            return output;
        }
    }
}
