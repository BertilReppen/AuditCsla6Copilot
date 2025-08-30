using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Apertura.Utilities
{
	/// <summary>
	/// Summary description for DateTimeUtil.
	/// </summary>

	public class DateTimeUtil
	{
		private IFormatProvider m_CultureInfo;

		public DateTimeUtil()
		{
			m_CultureInfo = new CultureInfo("nb-NO",false);  // No user overide
		}
		public DateTimeUtil(IFormatProvider CultureInfo)
		{
			this.m_CultureInfo = CultureInfo;  
		}	
		
		public IFormatProvider CultureInfo
		{

			set
			{
				m_CultureInfo = value;
			}
		}
		public string xml2shortDate ( string xmlDate)
		{
			return xmlDateString2FormattedString("d",xmlDate);	
		}

        public string xml2shortDateYY(string xmlDate)
        {
            return xmlDateString2FormattedString("dd.MM.yy", xmlDate);
        }

        public string shortDateYY(DateTime dt)
        {
            string str = dt.ToString("dd.MM.yy", m_CultureInfo);
            return str;
        }

		public string shortDate ( DateTime dt)
		{
			string str = dt.ToString("d",m_CultureInfo); 
			return str;
		}
		public string xml2longDate ( string xmlDate)
		{
			return xmlDateString2FormattedString("D",xmlDate);	
		}
		public string longDate ( DateTime dt)
		{
			string str = dt.ToString("D",m_CultureInfo); 
			return str;		
		}
		
		public string xml2shortDateTime ( string xmlDate)
		{
			return xmlDateString2FormattedString("g",xmlDate);	
		}

		public string shortDateTime ( DateTime dt)
		{
			string str = dt.ToString("g",m_CultureInfo); 
			return str;		
		}
		public string xml2fullDateTime ( string xmlDate)
		{
			return xmlDateString2FormattedString("f",xmlDate);	
		}
		public string fullDateTime ( DateTime dt)
		{
			string str = dt.ToString("f",m_CultureInfo); 
			return str;
		}
		public string xml2shortTime ( string xmlDate)
		{
			return xmlDateString2FormattedString("t",xmlDate);	
		}
		public string shortTime ( DateTime dt)
		{
			string str = dt.ToString("t",m_CultureInfo); 
			return str;
		}
		public DateTime xml2DateTime ( string xmlDate)
		{
			DateTime dt=DateTime.Parse(xmlDate);
			return dt;	
		}
		private string xmlDateString2FormattedString(string strFmt, string xmlDate )
		{
			//  // ISO 8601
			//string s =dateFmt.SortableDateTimePattern;
			try
			{
				DateTime dt=DateTime.Parse(xmlDate);
				string str = dt.ToString(strFmt,m_CultureInfo); 
				return str;
			}
			catch(Exception ex)
			{
				return ex.Message;
			}
			
		}

        public static int GetWeekOfYear(string sDate)
        {
            System.String  format = "dd-MM-yyyy HH.mm";

            // Parse the string to a DateTime object using ParseExact
            DateTime  dt = System.DateTime.ParseExact(sDate, format, System.Globalization.CultureInfo.InvariantCulture);

            System.Globalization.CultureInfo  culture = System.Globalization.CultureInfo.InvariantCulture;

            int week = culture.Calendar.GetWeekOfYear(dt.Date.AddDays(1),
                                                        culture.DateTimeFormat.CalendarWeekRule,
                                                        culture.DateTimeFormat.FirstDayOfWeek);


            return week;

        }

        public static int GetWeekOfYear(DateTime date)
        {
            System.String format = "dd-MM-yyyy HH.mm";

            return GetWeekOfYear(date.ToString(format));

        }
    }
	
}
