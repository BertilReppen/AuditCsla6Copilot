using System;

namespace ApInterfaces
{
    /// <summary>
    /// Summary description for IUser.
    /// </summary>
    public interface IUser
    {

        string FinnKodeString(int code, int extraInfo);

        string PLAYERTYPE
        {
            get;
        }

        string ROLETEL
        {
            get;
        }

        string ROLEFAX
        {
            get;
        }

        string ROLEEMAIL
        {
            get;
        }

        string ORGTEL
        {
            get;
        }

        string ORGFAX
        {
            get;
        }

        string ORGEMAIL
        {
            get;
        }

        string ROLENAME
        {
            get;
        }

        string ROLEADDRESS
        {
            get;
        }

        string ROLECITY
        {
            get;
        }

        string ROLEZIPNO
        {
            get;
        }


        string FIRSTNAME
        {
            get;
        }

        int BRUKERTYPE
        {
            get;
        }

        string ORGNUMMER
        {

            get;
        }

        string HELSEPERSONID
        {
            get;

        }

        string TITLE_CODE
        {
            get;
        }

        string TITLE_NAME
        {
            get;
        }

        string LASTNAME
        {
            get;
        }

        string ORGFIRSTNAME
        {
            get;
        }

        string ORGLASTNAME
        {
            get;
        }

        string ORGNAME
        {
            get;
        }

        string ORGADDRESS
        {
            get;
        }

        string ORGZIPNO
        {
            get;
        }

        string ORGCITY
        {
            get;
        }

        string INITIALS
        {
            get;

        }
        long ID
        {
            get;
        }
        long PERSONID
        {
            get;
        }

        string ADDRESS
        {
            get;
        }
        string ZIPNO
        {
            get;
        }
        string CITY
        {
            get;
        }
        string NAME
        {
            get;
        }

        string BANKGIRO
        {
            get;
        }

        string PERSONNUMMER
        {
            get;
        }

        string TELEFON
        {
            get;
        }


        //		string FAX
        //		{
        //			get;
        //		}
        //
        //		string EMAIL
        //		{
        //			get;
        //		}

        int REFUSJON
        {
            get;
        }

        decimal FASTTILLEGGSHONORAR
        {
            get;
        }

        decimal TILLEGGEHONORARKONTROLL
        {
            get;
        }

        decimal TILLEGGEFULLUS
        {
            get;
        }

        decimal TILLEGGFRIKORT
        {
            get;
        }

        decimal EGENFULLUS
        {
            get;
        }

        decimal EGENKONTROLL
        {
            get;
        }

        string REKVIRENTNAVN
        {
            get;

        }



        //		m_TilleggKontroll= (float)0.0 ;
        //		m_EgenFullUs = (float)0.0 ;
        //		m_EgenKontroll= (float)0.0 ;
        //		m_refusjon = 0;
        //		m_TilleggFrikort= (float)0.0 ;



        string GetXml();

        void InformationRecipientXml(ref System.Xml.XmlTextWriter aXmlWriter, string atype);

        void WriteOrgName(System.Xml.XmlTextWriter aXmlWriter);
        void WriteOrgAdress(System.Xml.XmlTextWriter aXmlWriter);
        void WriteRoleAdress(System.Xml.XmlTextWriter aXmlWriter);
        void WritePersonName(System.Xml.XmlTextWriter aXmlWriter);

    }



    public interface IUser36
    {

        string FinnKodeString(int code, int extraInfo);

        string PLAYERTYPE
        {
            get;
        }

        string ROLETEL
        {
            get;
        }

        string ROLEFAX
        {
            get;
        }

        string ROLEEMAIL
        {
            get;
        }

        string ORGTEL
        {
            get;
        }

        string ORGFAX
        {
            get;
        }

        string ORGEMAIL
        {
            get;
        }

        string ROLENAME
        {
            get;
        }

        string ROLEADDRESS
        {
            get;
        }

        string ROLECITY
        {
            get;
        }

        string ROLEZIPNO
        {
            get;
        }


        string FIRSTNAME
        {
            get;
        }

        int BRUKERTYPE
        {
            get;
        }

        string ORGNUMMER
        {

            get;
        }

        string HELSEPERSONID
        {
            get;

        }

        string TITLE_CODE
        {
            get;
        }

        string TITLE_NAME
        {
            get;
        }

        string LASTNAME
        {
            get;
        }

        string ORGFIRSTNAME
        {
            get;
        }

        string ORGLASTNAME
        {
            get;
        }

        string ORGNAME
        {
            get;
        }



        string ORGADDRESS
        {
            get;
        }

        string ORGZIPNO
        {
            get;
        }

        string ORGCITY
        {
            get;
        }



        string INITIALS
        {
            get;

        }
        long ID
        {
            get;
        }
        long PERSONID
        {
            get;
        }

        string ADDRESS
        {
            get;
        }
        string ZIPNO
        {
            get;
        }
        string CITY
        {
            get;
        }
        string NAME
        {
            get;
        }

        string BANKGIRO
        {
            get;
        }

        string PERSONNUMMER
        {
            get;
        }

        string TELEFON
        {
            get;
        }


        //		string FAX
        //		{
        //			get;
        //		}
        //
        //		string EMAIL
        //		{
        //			get;
        //		}

        int REFUSJON
        {
            get;
        }

        decimal? FASTTILLEGGSHONORAR
        {
            get;
        }

        decimal? TILLEGGEHONORARKONTROLL
        {
            get;
        }

        decimal? TILLEGGEFULLUS
        {
            get;
        }

        decimal? TILLEGGFRIKORT
        {
            get;
        }


        decimal? EGENFULLUS
        {
            get;
        }

        decimal? EGENKONTROLL
        {
            get;
        }

        string REKVIRENTNAVN
        {
            get;

        }



        //		m_TilleggKontroll= (float)0.0 ;
        //		m_EgenFullUs = (float)0.0 ;
        //		m_EgenKontroll= (float)0.0 ;
        //		m_refusjon = 0;
        //		m_TilleggFrikort= (float)0.0 ;



        string GetXml();

        void InformationRecipientXml(ref System.Xml.XmlTextWriter aXmlWriter, string atype);

        void WriteOrgName(System.Xml.XmlTextWriter aXmlWriter);
        void WriteOrgAdress(System.Xml.XmlTextWriter aXmlWriter);
        void WriteRoleAdress(System.Xml.XmlTextWriter aXmlWriter);
        void WritePersonName(System.Xml.XmlTextWriter aXmlWriter);

    }



}
