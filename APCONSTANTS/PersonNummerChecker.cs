using System;
using System.Collections.Generic;
using System.Text;

namespace ApInterfaces
{
    public  class PersonNummerChecker
    {
        public enum Gender2 : int
        {
            Female = 0,
            Male = 1
        }

        public static Gender2 Check(string fnr)
        {
            if (fnr.Length != 11)
                throw new InvalidLengthException();

            // Valid date?  D-Number = +4
            string Date = (fnr[0] <= '3') ? fnr.Substring(0, 6) : ((fnr[0] - '4') + fnr.Substring(1, 5));
            DateTime tmp;
            if (DateTime.TryParseExact(Date, "ddMMyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out tmp) == false)
                throw new InvalidDateException();

            int[] n = new int[11];
            int tmp2 = 0;
            for (int i = 0; i < 11; i++)
                if (int.TryParse(fnr[i].ToString(), out tmp2))
                    n[i] = tmp2;
                else
                    throw new InvalidCharactersException();

            // Control number 1
            int k1 = 11 - (3 * n[0] + 7 * n[1] + 6 * n[2] + 1 * n[3] + 8 * n[4] + 9 * n[5] + 4 * n[6] + 5 * n[7] + 2 * n[8]) % 11;
            if (k1 == 11) k1 = 0;

            if (k1 == 10 || k1 != n[9])
                throw new InvalidControlNumberException();

            // Control number 2
            int k2 = 11 - (5 * n[0] + 4 * n[1] + 3 * n[2] + 2 * n[3] + 7 * n[4] + 6 * n[5] + 5 * n[6] + 4 * n[7] + 3 * n[8] + 2 * k1) % 11;
            if (k2 == 11) k2 = 0;

            if (k2 == 10 || k2 != n[10])
                throw new InvalidControlNumberException();

            // Sex
            return (Gender2)(n[8] & 1);
        }

        public class InvalidFodselsNumberException : ApplicationException
        {
        }

        public class InvalidCharactersException : InvalidFodselsNumberException
        {
        }

        public class InvalidControlNumberException : InvalidFodselsNumberException
        {
        }

        public class InvalidDateException : InvalidFodselsNumberException
        {
        }

        public class InvalidLengthException : InvalidFodselsNumberException
        {
        }

        private string _pnr;

        int[] pnrNumArray = null;

        public string ErrorStr = string.Empty;

        public  PersonNummerChecker(string pnr)
        {
            _pnr = pnr.Trim();

        }


        public string Gender
        {

            get
            {
                string ret = String.Empty;
                if (IsValid)
                {
                    int sjekk = pnrNumArray[8] % 2;

                    if (sjekk != 0)
                    {
                        ret = "M";

                    }
                    else
                    {
                        ret = "F";

                    }

                }

                return ret;

            }
        }


        public bool IsValid
        {
            get
            {

                if (_pnr.Length == 12)
                {
                    //we are in DUF mode, just return true for now

                    return true;
                }

                bool ret = true;
                if (_pnr.Length != ApInterfaces.HL7Constants.GUIConstants.PersonnummerConstants.LengthPnr)
                {
                    ret = false;
                    ErrorStr = ApInterfaces.HL7Constants.GUIConstants.PersonnummerConstants.Error1;
                }

                else
                {

                    int[] vekt1 = { 3, 7, 6, 1, 8, 9, 4, 5, 2, 1, 0 };
                    int[] vekt2 = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2, 1 };


                    pnrNumArray = new int[11];

                    try
                    {

                        for (int i = 0; i < 11; i++)
                        {
                            string aNrStr = _pnr.Substring(i, 1);
                            pnrNumArray[i] = System.Convert.ToInt32(aNrStr);
                        }
                    }

                    catch (System.Exception ex)
                    {

                        ErrorStr = ApInterfaces.HL7Constants.GUIConstants.PersonnummerConstants.Error2;
                        ret = false;

                    }



                   if (ret == true)
                   {
                        int sum1 = 0;
                        int sum2 = 0;
                        for (int i = 0; i < 11; i++)
                        {

                         
                            sum1 = sum1 + (pnrNumArray[i] * vekt1[i]);
                            sum2 = sum2 + (pnrNumArray[i] * vekt2[i]);

                        }


                          int res1 = sum1 % 11;
                          int res2 = sum2 % 11;


                          if (res1 != 0)
                          {
                              ErrorStr = ApInterfaces.HL7Constants.GUIConstants.PersonnummerConstants.Error3;
                            ret = false;
                          }

                          if (res2 != 0)
                          {
                              ErrorStr = ApInterfaces.HL7Constants.GUIConstants.PersonnummerConstants.Error4;
                           ret = false;

                          }

                    }



                    
                }

                return ret;
            }
           
        }

    }
}
