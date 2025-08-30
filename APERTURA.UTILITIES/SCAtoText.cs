using System;

namespace Apertura.Utilities
{
	/// <summary>
	/// Summary description for SCAtoText.
	/// </summary>
	public class SCAtoText
	{
		static public string SPHtoText (double val)
		{
			if ( double.IsNaN(val) == true )
				return "";

			if ( val > 0.0 )
			{
				return val.ToString("+##0.00");
			}
			else
			{
				return val.ToString("##0.00");

			}
		}
		static public string CYLtoText (double val)
		{
			if ( double.IsNaN(val) == true )
				return "";
			return val.ToString("##0.00");
		}			
		static public string AXIStoText (double val)
		{
			if ( double.IsNaN(val) == true )
				return "";
			return val.ToString("###");
		}
		
		static public string PDtoText (double val)
		{
			if ( double.IsNaN(val) == true )
				return "";
			return val.ToString("###");
		}

		static public string GetSCAString(double shp, double cyl, double axis)
		{

			string ret = "";
			if (double.IsNaN(cyl))
			{
				ret = SPHtoText(shp);
				return ret;

			}
			else
			{
				// Sjekker om det er axis
				if (double.IsNaN(axis))
				{
					ret = SPHtoText(shp) +  " " + CYLtoText(cyl) + " X 0";
				}
				else
				{
					ret = SPHtoText(shp) +  " " + CYLtoText(cyl) + " X " + AXIStoText (axis);

				}
				return ret;

			}
			return ret;


		}
	}
}
