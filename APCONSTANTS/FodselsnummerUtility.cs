//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;

//namespace APConstants
//{
//    class FodselsnummerUtility
//    {
//    }
//}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApInterfaces
{
  

 public  class FodselsnummerUtility {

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

  private FodselsnummerUtility() {
  }

  public static DateTime nationalIdentificationNumberToDate(String pnr) {
    int individsifre = Convert.ToInt32(pnr.Substring(6, 3));
    int day = Convert.ToInt32(pnr.Substring(0, 2));
    int birthday;
    if (day > 40) {
      // D-nummer
      birthday = day - 40;
    } else {
      birthday = day;
    }
    int month = Convert.ToInt32(pnr.Substring(2, 2));
    int birthmonth;
    if (month > 40) {
      // H-nummer
      birthmonth = month - 40;
    } else {
      birthmonth = month;
    }
    int year = Convert.ToInt32(pnr.Substring(4, 2));
    int century;
    if (individsifre >= 0 && individsifre <= 499) {
      // 000-499 is 1900-1999
      century = 19;
    } else if (individsifre >= 500 && individsifre <= 749
        && year >= 55) {
      // 500-749 is 1855-1899
      century = 18;
    } else if (individsifre >= 500 && individsifre <= 999
        && year <= 39) {
      // 500-999 is 2000-2039
      century = 20;
    } else if (individsifre >= 900 && individsifre <= 999
        && year >= 40) {
      // 900-999 is 1940–1999
      century = 19;
    } else {
        throw new ApplicationException(
          "cannot convert the national identification number (" + pnr
              + ") to a birth date");
    }
    year = century * 100 + year;
    return new DateTime(year, birthmonth, birthday, 0, 0, 0, 0);
  }

  public static String convertToBirthDateString(String fnr,
      String individsifre, String checksum) {
    String pnr = fnr + individsifre + checksum;
    DateTime dateTime = nationalIdentificationNumberToDate(pnr);
    return DateConverterUtility.dateToDdmmyyyy(dateTime);
  }
}
}

public  class DateConverterUtility {

    public static String dateToDdmmyyyy(DateTime dateTime) {
        String day;
        String month;

      //  dateTime.Day
        if (dateTime.Day < 10)
        {
            day = "0" + dateTime.Day;
        } else {
            day = "" + dateTime.Day;
        }

        if (dateTime.Month < 10) {
            month = "0" + dateTime.Month;
        } else {
            month = "" + dateTime.Month;
        }
        return day + "." + month + "." + dateTime.Year;
    }
}

