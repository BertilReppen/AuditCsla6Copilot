using System;
using System.Collections.Generic;
using System.Text;


namespace ApDTO
{ 
	[Serializable()] 
	public class AssignedPersonEDDTO 
	{
        //private long _roleId = 0;

        //public long RoleId
        //{
        //    get { return _roleId; }
        //    set { _roleId = value; }
        //}
        private long _playEntityId = 0;

        public long PlayEntityId
        {
            get { return _playEntityId; }
            set { _playEntityId = value; }
        }
        private string _externalIdExtension = string.Empty;

        public string ExternalIdExtension
        {
            get { return _externalIdExtension; }
            set { _externalIdExtension = value; }
        }
        private string _initialsExtension = string.Empty;

        public string InitialsExtension
        {
            get { return _initialsExtension; }
            set { _initialsExtension = value; }
        }
        private string _classcodeCode = string.Empty;

        public string ClasscodeCode
        {
            get { return _classcodeCode; }
            set { _classcodeCode = value; }
        }
        private string _codeCode = string.Empty;

        public string CodeCode
        {
            get { return _codeCode; }
            set { _codeCode = value; }
        }
        private string _codeDisplayname = string.Empty;

        public string CodeDisplayname
        {
            get { return _codeDisplayname; }
            set { _codeDisplayname = value; }
        }
        private string _namerolePfx = string.Empty;

        public string NamerolePfx
        {
            get { return _namerolePfx; }
            set { _namerolePfx = value; }
        }
        private string _adressCty = string.Empty;

        public string AdressCty
        {
            get { return _adressCty; }
            set { _adressCty = value; }
        }
        private string _adressZipCode = string.Empty;

        public string AdressZipCode
        {
            get { return _adressZipCode; }
            set { _adressZipCode = value; }
        }
        private string _adressSal = string.Empty;

        public string AdressSal
        {
            get { return _adressSal; }
            set { _adressSal = value; }
        }
        private string _telTelephone = string.Empty;

        public string TelTelephone
        {
            get { return _telTelephone; }
            set { _telTelephone = value; }
        }
        private string _telMobile = string.Empty;

        public string TelMobile
        {
            get { return _telMobile; }
            set { _telMobile = value; }
        }
        private string _telFax = string.Empty;

        public string TelFax
        {
            get { return _telFax; }
            set { _telFax = value; }
        }
        private string _statuscodeCode = string.Empty;

        public string StatuscodeCode
        {
            get { return _statuscodeCode; }
            set { _statuscodeCode = value; }
        }
        private string _statuscodeDisplayname = string.Empty;

        public string StatuscodeDisplayname
        {
            get { return _statuscodeDisplayname; }
            set { _statuscodeDisplayname = value; }
        }
        private long _scopeEntityId = 0;

        public long ScopeEntityId
        {
            get { return _scopeEntityId; }
            set { _scopeEntityId = value; }
        }
        private string _herExtension = string.Empty;

        public string HerExtension
        {
            get { return _herExtension; }
            set { _herExtension = value; }
        }
        private string _hprExtension = string.Empty;

        public string HprExtension
        {
            get { return _hprExtension; }
            set { _hprExtension = value; }
        }
        private string _plClasscodeCode = string.Empty;

        public string PlClasscodeCode
        {
            get { return _plClasscodeCode; }
            set { _plClasscodeCode = value; }
        }
        private string _plExternalIdExtension = string.Empty;

        public string PlExternalIdExtension
        {
            get { return _plExternalIdExtension; }
            set { _plExternalIdExtension = value; }
        }
        private string _plNameFam = string.Empty;

        public string PlNameFam
        {
            get { return _plNameFam; }
            set { _plNameFam = value; }
        }
        private string _plNameGiv = string.Empty;

        public string PlNameGiv
        {
            get { return _plNameGiv; }
            set { _plNameGiv = value; }
        }
        private string _plNameGiv2 = string.Empty;

        public string PlNameGiv2
        {
            get { return _plNameGiv2; }
            set { _plNameGiv2 = value; }
        }
        private string _plFnrExtension = string.Empty;

        public string PlFnrExtension
        {
            get { return _plFnrExtension; }
            set { _plFnrExtension = value; }
        }
        private string _orgNameOrg = string.Empty;

        public string OrgNameOrg
        {
            get { return _orgNameOrg; }
            set { _orgNameOrg = value; }
        }
        private string _orgNameMainOrg = string.Empty;

        public string OrgNameMainOrg
        {
            get { return _orgNameMainOrg; }
            set { _orgNameMainOrg = value; }
        }
        private string _orgCodeCode = string.Empty;

        public string OrgCodeCode
        {
            get { return _orgCodeCode; }
            set { _orgCodeCode = value; }
        }
        private string _orgCodeDisplayname = string.Empty;

        public string OrgCodeDisplayname
        {
            get { return _orgCodeDisplayname; }
            set { _orgCodeDisplayname = value; }
        }
        private string _holeorgNameOrg = string.Empty;

        public string HoleorgNameOrg
        {
            get { return _holeorgNameOrg; }
            set { _holeorgNameOrg = value; }
        }
        private string _holeorgNameOrg2 = string.Empty;

        public string HoleorgNameOrg2
        {
            get { return _holeorgNameOrg2; }
            set { _holeorgNameOrg2 = value; }
        }		
	}

    public class AssignedPersonEDDTOList
    {
        private List<AssignedPersonEDDTO> AllInfItems = new List<AssignedPersonEDDTO>();

        public void Add(AssignedPersonEDDTO aDto)
        {
            AllInfItems.Add(aDto);
        }

        public AssignedPersonEDDTO[] GetArray()
        {
            return AllInfItems.ToArray();
        }
    }
}
