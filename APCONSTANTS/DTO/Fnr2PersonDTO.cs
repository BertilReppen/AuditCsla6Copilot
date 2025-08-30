using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class Fnr2PersonDTO
    {
        public bool WrongCharacters;
        public bool WrongLength;
        public bool WrongDate;
        public bool WrongCheckNumber1;
        public bool WrongCheckNumber2;
        public bool YearLess1900;
        public string Gender;
        public DateTime BirthDate;

        public bool IsValid;
        public string ErrorMessage;

        /// <summary>
        /// True if this is a D-Nummer.
        /// </summary>
        public bool IsFHNR;
        /// <summary>
        /// True if this is a D-Nummer.
        /// </summary>
        public bool IsDNr;
        /// <summary>
        /// True if this is a H-Nummer.
        /// </summary>
        public bool IsHNr;
    }
}
