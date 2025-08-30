using System;
using System.Collections.Generic;
using System.Text;

namespace ApDTO
{


    [Serializable()]
    public class PatientsEDChildDTO
    {       
        //declare members
        public long _patRoleId = 0;
        public string _patExternalIdExtension = string.Empty;
        public string _patIdExtension = string.Empty;
        public string _patStatuscodeCode = string.Empty;
        public string _patStatuscodeDisplayname = string.Empty;
        public long _psnEntityId = 0;
        public string _psnExternalIdExtension = string.Empty;
        public string _psnStatuscodeCode = string.Empty;
        public string _psnStatuscodeDisplayname = string.Empty;
        public string _nameFam = string.Empty;
        public string _nameGiv = string.Empty;
        public string _nameGiv2 = string.Empty;
        public string _namePfx = string.Empty;
        public string _nameSfx = string.Empty;
        public string _telecomTelephone = string.Empty;
        public string _telecomMobile = string.Empty;
        public string _telecomFax = string.Empty;
        public string _telecomEMail = string.Empty;
        public string _telecomWebSite = string.Empty;
        public string _telecomUseCode = string.Empty;
        public string _telecomUseDisplayname = string.Empty;
        public string _telecomUseCodesystem = string.Empty;
        public string _telecomUseCodesystemname = string.Empty;
        public string _telecomStatusCode = string.Empty;
        public string _adressCntCode = string.Empty;
        public string _adressCnt = string.Empty;
        public string _adressStaCode = string.Empty;
        public string _adressSta = string.Empty;
        public string _adressCpaCode = string.Empty;
        public string _adressCpa = string.Empty;
        public string _adressCtyCode = string.Empty;
        public string _adressCty = string.Empty;
        public string _adressZipCode = string.Empty;
        public string _adressStr = string.Empty;
        public string _adressHnr = string.Empty;
        public string _adressSal = string.Empty;
        public string _adressDir = string.Empty;
        public string _adressAdl = string.Empty;
        public string _adressPob = string.Empty;
        public string _birthtime = string.Empty;
    //    public SmartDate _birthtime = new SmartDate(false);
        public string _gendercodeCode = string.Empty;
        public string _gendercodeDisplayname = string.Empty;
        public string _fnrExtension = string.Empty;
        public string _fnrRoot = string.Empty;
        public string _pnrExtension = string.Empty;
        public string _pnrRoot = string.Empty;
    
    }

    [Serializable()]
    public class PatientsEDChildDTOList
    {
       private List<PatientsEDChildDTO> AllInfItems = new List<PatientsEDChildDTO>();

       public void Add(PatientsEDChildDTO aDto)
       {
           AllInfItems.Add(aDto);
       }

       public PatientsEDChildDTO[]  GetArray()
       {
           return AllInfItems.ToArray(); 
       }

    }
}
