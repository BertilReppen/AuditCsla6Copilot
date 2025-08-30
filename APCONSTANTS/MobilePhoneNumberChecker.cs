using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace APConstants
{
    public class MobilePhoneNumberChecker
    {
        public string MobileNumber { get; set; }

        public MobilePhoneNumberChecker()
        {
        }

        public MobilePhoneNumberChecker(string mobileNumber)
        {
            MobileNumber = mobileNumber;
        }

        public  string CleanPhone()
        {
            return CleanPhone(MobileNumber);
        }

        public  bool IsMobilePhone()
        {
            return IsMobilePhone(MobileNumber);
        }

        public static string CleanPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
            {
                return string.Empty;
            }


            return Regex.Replace(phone, "[^+0-9]", string.Empty);
        }

        public static bool IsMobilePhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
            {
                return false;
            }

            return Regex.IsMatch(CleanPhone(phone), "^([+]47)?(0047)?[49][0-9]{7}$");
        }
    }
}
