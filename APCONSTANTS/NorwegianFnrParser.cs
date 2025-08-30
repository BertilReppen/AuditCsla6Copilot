using System;
using System.Text;
using APConstants.DTO;
using ApInterfaces.HL7Constants;

namespace APConstants
{
	public class NorwegianFnrParser
	{
		public static Fnr2PersonDTO Parse(string _fnr)
		{
			var parsedFnr = new Fnr2PersonDTO() { IsValid = true };

			StringBuilder errorMessages = new StringBuilder();

			string _day;
			string _month;
			string _year;
			string _individual;
			string _k1;
			string _k2;
			int _d1;
			int _d2;
			int _m1;
			int _m2;
			int _y1;
			int _y2;
			int _i1;
			int _i2;
			int _i3;
			int _k1Calculated = -1;

			if (_fnr.Length != 11)
			{
				parsedFnr.IsValid = false;

				parsedFnr.ErrorMessage = $"kan ikke analysere denne fnr  = {_fnr} fordi dens lengde ikke er lik 11";

				return parsedFnr;
				//throw new Exception($"kan ikke analysere denne fnr  = {_fnr} fordi dens lengde ikke er lik 11");
			}



			long fnr;
			bool isParsible = Int64.TryParse(_fnr, out fnr);


			if (!isParsible)
			{
				parsedFnr.IsValid = false;

				parsedFnr.ErrorMessage = $"kan ikke analysere denne fnr  = {_fnr}";

				return parsedFnr;

				//throw new Exception($"kan ikke analysere denne fnr  = {_fnr} it's not Int64/long");
			}

			//example: fnr =  01413429761
			_day = _fnr.Substring(0, 2); //01
			_month = _fnr.Substring(2, 2); //41
			_year = _fnr.Substring(4, 2); // 34
			_individual = _fnr.Substring(6, 3); //297
			_k1 = _fnr.Substring(9, 1); //6
			_k2 = _fnr.Substring(10, 1); //1

			_d1 = Convert.ToInt32(_day.Substring(0, 1));   //0
			_d2 = Convert.ToInt32(_day.Substring(1, 1));   //1
			_m1 = Convert.ToInt32(_month.Substring(0, 1)); //4
			_m2 = Convert.ToInt32(_month.Substring(1, 1)); //1
			_y1 = Convert.ToInt32(_year.Substring(0, 1));  //3
			_y2 = Convert.ToInt32(_year.Substring(1, 1));  //4
			_i1 = Convert.ToInt32(_individual.Substring(0, 1)); //2
			_i2 = Convert.ToInt32(_individual.Substring(1, 1)); //9
			_i3 = Convert.ToInt32(_individual.Substring(2, 1)); //7


			int i = Convert.ToInt32(_individual);
			string birthRange = PersonBirtdateRange.FindRange(i, Convert.ToInt32(_year));

			switch (birthRange)
			{
				case PersonBirtdateRange.R_1900_1999:
					_year = _year.Insert(0, "19");
					break;
				case PersonBirtdateRange.R_1940_1999:
					_year = _year.Insert(0, "19");
					break;
				case PersonBirtdateRange.R_2000_2039:
					_year = _year.Insert(0, "20");
					break;
				default:
					break;
			}


			string date = _fnr.Substring(0, 6);

			if (_fnr[0] > '7')
			{
				parsedFnr.IsFHNR = true;
				//date = (_fnr[0] - '4') + _fnr.Substring(1, 5);
				_day = $"{_day[0] - '4'}{_day[1]}";
				date = $"{_day}{_month}{_year}";
			}
			else if (_fnr[0] > '3')
			{
				parsedFnr.IsDNr = true;
				_day = $"{_day[0] - '4'}{_day[1]}"; 
				date = $"{_day}{_month}{_year}";
				//date = (_fnr[0] - '4') + _fnr.Substring(1, 5);
			}

			if (_month[0] > '3')
			{
				parsedFnr.IsHNr = true;

				date = (_day + (_month[0] - '4') + _month[1] + _year);
			}
			// Both D and H number isn't allowed
			if ((parsedFnr.IsFHNR || parsedFnr.IsDNr) && parsedFnr.IsHNr)
			{
				parsedFnr.IsValid = false;

				parsedFnr.ErrorMessage = $"fnr = {_fnr} it is NOT allowed to be FHNR/DNR and  HNR at the same time";


				return parsedFnr;
				//throw new Exception($"fnr = {_fnr} it is NOT allowed to be DNR and  HNR at the same time");
			}

			//parsedFnr.Date = 


			/*
						• 000-499 ncludes persons born during the period 1900-1999.
						• 500-749 ncludes persons born during the period 1854-1899.
						• 500-999  ncludes persons born during the period 2000-2039.
						• 900-999 ncludes persons born during the period 1940-1999.
			 * */


			if (!parsedFnr.IsDNr & !parsedFnr.IsFHNR && !parsedFnr.IsHNr)
			{
				if (date.Length == 6)
				{
					date = $"{_day}{_month}{_year}";
				}
			}

			DateTime tmpDate;
			bool isDateParsible = DateTime.TryParseExact(date, "ddMMyyyy",
										  System.Globalization.CultureInfo.InvariantCulture,
										  System.Globalization.DateTimeStyles.None,
										  out tmpDate);

			if (!isDateParsible)
			{
				parsedFnr.IsValid = false;

				parsedFnr.ErrorMessage = $"fnr = {_fnr} not able to extract date. Date is being parsed:  {date}";

				return parsedFnr;
				//throw new Exception($"fnr = {_fnr} not able to extract date");
			}


			parsedFnr.BirthDate = tmpDate;

			if (_i3 % 2 == 0)
			{
				parsedFnr.Gender = PersonGender.ADMIN_GENDER_DISPLAYNAME_Female;
			}
			else
			{
				parsedFnr.Gender = PersonGender.ADMIN_GENDER_DISPLAYNAME_Male;
			}

			//check number 1
			if (!parsedFnr.IsHNr)
			{
				// Calculate k1 (first check digit)
				_k1Calculated = 11 - (((3 * _d1) + (7 * _d2) + (6 * _m1) + (1 * _m2) + (8 * _y1) + (9 * _y2) + (4 * _i1) + (5 * _i2) + (2 * _i3)) % 11);
				_k1Calculated = (_k1Calculated == 11 ? 0 : _k1Calculated);
				// k1 cannot be 10
				if (_k1Calculated == 10)
				{
					parsedFnr.WrongCheckNumber1 = false;
				}
				else
				{
					// Is calculated k1 the same as k1 in _fnr?
					parsedFnr.WrongCheckNumber1 = _k1Calculated == Convert.ToInt32(_k1);
				}

				// Calculate k2 (second check digit)
				int k2Calculated = 11 - (((5 * _d1) + (4 * _d2) + (3 * _m1) + (2 * _m2) + (7 * _y1) + (6 * _y2) + (5 * _i1) + (4 * _i2) + (3 * _i3) + (2 * _k1Calculated)) % 11);
				k2Calculated = (k2Calculated == 11 ? 0 : k2Calculated);
				// Fnr with k2 = 10 is invalid
				if (k2Calculated == 10)
				{
					parsedFnr.WrongCheckNumber2 = false;
				}
				else
				{
					// Is calculated k2 the same as k2 in _fnr?
					parsedFnr.WrongCheckNumber2 = k2Calculated == Convert.ToInt32(_k2);
				}
			}

			return parsedFnr;
		}

	}
}
