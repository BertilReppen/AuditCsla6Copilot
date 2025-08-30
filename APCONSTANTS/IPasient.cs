using System;

namespace ApInterfaces
{
	/// <summary>
	/// Summary description for IPasient.
	/// </summary>
	public interface IPasient
	{

		/// <summary>
		/// Pasient property
		/// </summary>
		/// 
		string FinnKodeString(int code , int extraInfo);

        //short KJONN_OLD
        //{

        //    get;

        //}


        string KJONN   
        {
            get;
        }


		long PASIENTNR
		{
			get;
			set;
		}

		int FAST_LEGE
		{
			get;
			set;
		}


		string ETTERNAVN
		{
			get;
		}

		string FORNAVN
		{
			get;
		}

		string NAVN
		{
			get;
		}

		DateTime FODSELSDATO
		{
			get;
		}
		long PASIENTNR_EXTERNAL
		{
			get;
			set;
		}


        string PASIENTNR_EXTERNAL_STR
        {
            get;
            set;
        }

		string GetXml();

		string FODSELSDATO_STR
		{
			get;
		}

		string PasientInfo
		{
			get;
		}

		string ADRESSE
		{
			get;
		}

		string POSTNUMMER
		{
			get;
		}

		string STED
		{
			get;
		}

		string KOMMUNE
		{
			get;
		}

		string TELEFON
		{
			get;
		}

		string PERSONNUMMER
		{
			get;
		}
		string PNOTAT
		{
			get;
			set;
		}

		string FRIKORT
		{
			get;
			
		}


        int FRIKORT_NumberCode
        {
            get;

        }


		int  KONTRAKTPAS 
		{
			get;
			
		}

        string KONTRAKTPAS_INSTITUSJON
        {
            get;
           
        }


		
//		int ROLEID
//		{
//			get;
//			set;
//		}
//
//		int PLAY_ENTITYID
//		{
//			get;
//			set;
//		}
//
//		int SCOPER_ENTITYID
//		{
//			get;
//			set;
//		}

		void WriteRoleAdress(System.Xml.XmlTextWriter aXmlWriter);
		void WriteRoleTel(System.Xml.XmlTextWriter aXmlWriter);
		void WritePersonName(System.Xml.XmlTextWriter aXmlWriter);
		void WritePersonPersonnummer(System.Xml.XmlTextWriter aXmlWriter);

	}
}
