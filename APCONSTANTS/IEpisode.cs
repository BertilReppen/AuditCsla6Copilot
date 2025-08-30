using System;

namespace ApInterfaces
{
	/// <summary>
	/// Summary description for IEpisode.
	/// </summary>
	public interface IEpisode
	{
		int Count
		{
			get;
		}

		long Episode
		{
			get;
		}

		long Periode
		{
			get;
		}

		string ActiveSoknad2XML
		{
			get;
		}

		string ActiveSoknadRekvirent2XML
		{
			get;
		}

		long CurrLegeId
		{
			get;
		}

		DateTime EpisodeDate
		{
			get;		
		}

		IUser GetRekvirent
		{
			get;

		}

	}
}
