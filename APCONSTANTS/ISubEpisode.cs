using System;

namespace ApInterfaces
{
	/// <summary>
	/// Summary description for ISubEpisode.
	/// </summary>
	public interface ISubEpisode
	{
	 

		long PASIENTNR
		{
			get;
		}

		DateTime KONSDATO
		{
			get;
	
		}

		long BRUKER_NO
		{
			get;
	
		}

		string BRUKER_ETTERNAVN
		{
			get;
		
		}
		string BRUKER_FORNAVN
		{
			get;
		}
		string BRUKER_TITTEL
		{
			get;
		}

		 long HENVISENDE_LEGE_NO
		{
			get;
		}
		 long SOKNAD_LOPENR
		{
			get;
		}
		long NOTAT_TYPE
		{
			get;
		}
		long EPISODEID
		{
			get;
		}
		long SUBEPISODEID
		{
			get;
		}
		string GetXml();
	}
}
