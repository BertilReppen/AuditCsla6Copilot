using System;
using System.Collections.Generic;
using System.Text;

namespace APConstants.DTO
{

	[Serializable()] 
    public class ClinDocAutPatRecBlob_DTO
    {
        private long _apid = 0;
        private long _periodeApid = 0;
        private long _episodeApid = 0;
        private long _subepisodeApid = 0;
        private long _subjectRoleid = 0;
        private long _locationId = 0;
        private long _performerId = 0;
        private long _authorId = 0;
        private long _dateentererId = 0;
        private long _legalAutenticatorId = 0;
        private long _verifierId = 0;
        private long _receiverId = 0;
        private long _custodianId = 0;
        private long _autenticatorId = 0;
        private string _externalIdExtension = string.Empty;
        private string _externalIdRoot = string.Empty;
        private string _externalIdAssigner = string.Empty;
        private string _classcodeCode = string.Empty;
        private string _classcodeDisplayname = string.Empty;
        private string _moodcodeCode = string.Empty;
        private string _moodcodeDisplayname = string.Empty;
        private string _codeCode = string.Empty;
        private string _codeDisplayname = string.Empty;
        private string _codeCodesys = string.Empty;
        private string _codeCodesysname = string.Empty;
        private string _codeCodesysver = string.Empty;
        private string _title = string.Empty;
        private string _textText = string.Empty;
        private string _textLanguageCode = string.Empty;
        private string _textLanguageDisplayname = string.Empty;
        private string _textMarkuttypeCode = string.Empty;
        private string _textMarkuttypeDisplayname = string.Empty;
        private string _statuscodeCode = string.Empty;
        private string _statuscodeDisplayname = string.Empty;

        //private SmartDate _effectivetimeTimeLow = new SmartDate(DateTime.Today);
        //private SmartDate _effectivetimeTimeHigh = new SmartDate(DateTime.Today);
        //private SmartDate _availabilitytime = new SmartDate(DateTime.Today);

        //private DateTime _effectivetimeTimeLow = string.Empty;
        //private DateTime _effectivetimeTimeHigh = string.Empty;
        //private DateTime _availabilitytime = string.Empty;

        private string _effectivetimeTimeLow = string.Empty;
        private string _effectivetimeTimeHigh = string.Empty;
        private string _availabilitytime = string.Empty;


        private string _confidentCode = string.Empty;
        private string _confidentDisplayname = string.Empty;
        private string _reasoncodeCode = string.Empty;
        private string _reasoncodeDisplayname = string.Empty;
        private string _languagecodeCode = string.Empty;
        private string _languagecodeDisplayname = string.Empty;
        private string _acttypecode = string.Empty;
        private string _idExtension = string.Empty;
        private string _idRoot = string.Empty;
        private string _idAssigner = string.Empty;
        private string _id2Extension = string.Empty;
        private string _id2Root = string.Empty;
        private string _id2Assigner = string.Empty;
        private string _setidExtension = string.Empty;
        private string _setidRoot = string.Empty;
        private string _setidAssigningauthorityname = string.Empty;
        private int _versionnumber = 0;
        private string _completioncodeCode = string.Empty;
        private string _completioncodeDisplayname = string.Empty;
        private string _dataMediatype = string.Empty;
        private string _dataText = string.Empty;
       // private long _autRoleId = 0;
       // private long _autPlayEntityId = 0;
       // private string _autExternalIdExtension = string.Empty;
       // private string _autInitialsExtension = string.Empty;
       // private string _autClasscodeCode = string.Empty;
       // private string _autNamerolePfx = string.Empty;
       // private string _autNameroleSfx = string.Empty;
       // private string _autAdressCtyCode = string.Empty;
       // private string _autAdressCty = string.Empty;
       // private string _autAdressZipCode = string.Empty;
       // private string _autAdressSal = string.Empty;
       // private string _autAdressPob = string.Empty;
       // private string _autTelTelephone = string.Empty;
       // private string _autTelMobile = string.Empty;
       // private string _autTelFax = string.Empty;
       // private string _autTelEMail = string.Empty;
       // private long _autScopeEntityId = 0;
       // private string _autHerExtension = string.Empty;
       // private string _autHprExtension = string.Empty;
       // private string _autPlClasscodeCode = string.Empty;
       // private string _autPlNameFam = string.Empty;
       // private string _autPlNameGiv = string.Empty;
       // private string _autPlNameGiv2 = string.Empty;
       // private string _autPlNamePfx = string.Empty;
       // private string _autPlNameSfx = string.Empty;
       // private string _autOrgNameOrg = string.Empty;
       // private string _autOrgNameMainOrg = string.Empty;
       // private string _autOrgCodeCode = string.Empty;
       // private string _autOrgCodeDisplayname = string.Empty;
       // private string _autHoleorgNameOrg = string.Empty;
       // private long _patRoleId = 0;
       // private string _patExternalIdExtension = string.Empty;
       // private string _patIdExtension = string.Empty;
       // private long _patPsnEntityId = 0;
       // private string _patPsnExternalIdExtension = string.Empty;
       // private string _patNameFam = string.Empty;
       // private string _patNameGiv = string.Empty;
       // private string _patNameGiv2 = string.Empty;
       // private string _patNamePfx = string.Empty;
       // private string _patNameSfx = string.Empty;
       // private string _patTelecomTelephone = string.Empty;
       // private string _patAdressCntCode = string.Empty;
       // private string _patAdressCnt = string.Empty;
       // private string _patAdressCtyCode = string.Empty;
       // private string _patAdressCty = string.Empty;
       // private string _patAdressZipCode = string.Empty;
       // private string _patAdressSal = string.Empty;
       // private string _patAdressDir = string.Empty;
       //// private SmartDate _patBirthtime = new SmartDate(DateTime.Today);
       // private DateTime _patBirthtime = DateTime.Today;
       // private string _patGendercodeDisplayname = string.Empty;
       // private string _patFnrExtension = string.Empty;
       // private string _patFnrRoot = string.Empty;
       // private string _patPnrExtension = string.Empty;
       // private string _patPnrRoot = string.Empty;
       // private long _recpRoleId = 0;
       // private long _recpPlayEntityId = 0;
       // private string _recpExternalIdExtension = string.Empty;
       // private string _recpInitialsExtension = string.Empty;
       // private string _recpClasscodeCode = string.Empty;
       // private string _recpCodeCode = string.Empty;
       // private string _recpCodeDisplayname = string.Empty;
       // private string _recpNamerolePfx = string.Empty;
       // private string _recpNameroleSfx = string.Empty;
       // private string _recpAdressCty = string.Empty;
       // private string _recpAdressZipCode = string.Empty;
       // private string _recpAdressSal = string.Empty;
       // private string _recpTelTelephone = string.Empty;
       // private string _recpTelMobile = string.Empty;
       // private string _recpTelFax = string.Empty;
       // private string _recpTelEMail = string.Empty;
       // private long _recpScopeEntityId = 0;
       // private string _recpHerExtension = string.Empty;
       // private string _recpHprExtension = string.Empty;
       // private string _recpPlClasscodeCode = string.Empty;
       // private string _recpPlExternalIdExtension = string.Empty;
       // private string _recpPlCodeCode = string.Empty;
       // private string _recpPlCodeDisplayname = string.Empty;
       // private string _recpPlNameFam = string.Empty;
       // private string _recpPlNameGiv = string.Empty;
       // private string _recpPlNameGiv2 = string.Empty;
       // private string _recpPlNamePfx = string.Empty;
       // private string _recpPlNameSfx = string.Empty;
       // private string _recpOrgNameOrg = string.Empty;
       // private string _recpOrgNameMainOrg = string.Empty;
       // private string _recpOrgCodeCode = string.Empty;
       // private string _recpOrgCodeDisplayname = string.Empty;
       // private string _recpHoleorgNameOrg = string.Empty;

   
        public long Apid
        {
            get
            {

                return _apid;
            }

            set
            {
               
                if (!_apid.Equals(value))
                {
                    _apid = value;

                }
            }
        }

        public long PeriodeApid
        {
            get
            {

                return _periodeApid;
            }
            set
            {
 
                if (!_periodeApid.Equals(value))
                {
                    _periodeApid = value;
  
                }
            }
        }

        public long EpisodeApid
        {
            get
            {

                return _episodeApid;
            }
            set
            {

                if (!_episodeApid.Equals(value))
                {
                    _episodeApid = value;

                }
            }
        }

        public long SubepisodeApid
        {
            get
            {

                return _subepisodeApid;
            }
            set
            {
  
                if (!_subepisodeApid.Equals(value))
                {
                    _subepisodeApid = value;

                }
            }
        }

        public long SubjectRoleid
        {
            get
            {

                return _subjectRoleid;
            }
            set
            {
  
                if (!_subjectRoleid.Equals(value))
                {
                    _subjectRoleid = value;

                }
            }
        }

        public long LocationId
        {
            get
            {

                return _locationId;
            }
            set
            {
  
                if (!_locationId.Equals(value))
                {
                    _locationId = value;

                }
            }
        }

        public long PerformerId
        {
            get
            {

                return _performerId;
            }
            set
            {
     
                if (!_performerId.Equals(value))
                {
                    _performerId = value;

                }
            }
        }

        public long AuthorId
        {
            get
            {
// CanReadProperty("AuthorId", true);
                return _authorId;
            }
            set
            {
                // CanWriteProperty("AuthorId", true);
                if (!_authorId.Equals(value))
                {
                    _authorId = value;
                    // PropertyHasChanged("AuthorId");
                }
            }
        }

        public long DateentererId
        {
            get
            {
// CanReadProperty("DateentererId", true);
                return _dateentererId;
            }
            set
            {
                // CanWriteProperty("DateentererId", true);
                if (!_dateentererId.Equals(value))
                {
                    _dateentererId = value;
                    // PropertyHasChanged("DateentererId");
                }
            }
        }

        public long LegalAutenticatorId
        {
            get
            {
// CanReadProperty("LegalAutenticatorId", true);
                return _legalAutenticatorId;
            }
            set
            {
                // CanWriteProperty("LegalAutenticatorId", true);
                if (!_legalAutenticatorId.Equals(value))
                {
                    _legalAutenticatorId = value;
                    // PropertyHasChanged("LegalAutenticatorId");
                }
            }
        }

        public long VerifierId
        {
            get
            {
// CanReadProperty("VerifierId", true);
                return _verifierId;
            }
            set
            {
                // CanWriteProperty("VerifierId", true);
                if (!_verifierId.Equals(value))
                {
                    _verifierId = value;
                    // PropertyHasChanged("VerifierId");
                }
            }
        }

        public long ReceiverId
        {
            get
            {
// CanReadProperty("ReceiverId", true);
                return _receiverId;
            }
            set
            {
                // CanWriteProperty("ReceiverId", true);
                if (!_receiverId.Equals(value))
                {
                    _receiverId = value;
                    // PropertyHasChanged("ReceiverId");
                }
            }
        }

        public long CustodianId
        {
            get
            {
// CanReadProperty("CustodianId", true);
                return _custodianId;
            }
            set
            {
                // CanWriteProperty("CustodianId", true);
                if (!_custodianId.Equals(value))
                {
                    _custodianId = value;
                    // PropertyHasChanged("CustodianId");
                }
            }
        }

        public long AutenticatorId
        {
            get
            {
// CanReadProperty("AutenticatorId", true);
                return _autenticatorId;
            }
            set
            {
                // CanWriteProperty("AutenticatorId", true);
                if (!_autenticatorId.Equals(value))
                {
                    _autenticatorId = value;
                    // PropertyHasChanged("AutenticatorId");
                }
            }
        }

        public string ExternalIdExtension
        {
            get
            {
// CanReadProperty("ExternalIdExtension", true);
                return _externalIdExtension;
            }
            set
            {
                // CanWriteProperty("ExternalIdExtension", true);
                if (value == null) value = string.Empty;
                if (!_externalIdExtension.Equals(value))
                {
                    _externalIdExtension = value;
                    // PropertyHasChanged("ExternalIdExtension");
                }
            }
        }

        public string ExternalIdRoot
        {
            get
            {
// CanReadProperty("ExternalIdRoot", true);
                return _externalIdRoot;
            }
            set
            {
                // CanWriteProperty("ExternalIdRoot", true);
                if (value == null) value = string.Empty;
                if (!_externalIdRoot.Equals(value))
                {
                    _externalIdRoot = value;
                    // PropertyHasChanged("ExternalIdRoot");
                }
            }
        }

        public string ExternalIdAssigner
        {
            get
            {
// CanReadProperty("ExternalIdAssigner", true);
                return _externalIdAssigner;
            }
            set
            {
                // CanWriteProperty("ExternalIdAssigner", true);
                if (value == null) value = string.Empty;
                if (!_externalIdAssigner.Equals(value))
                {
                    _externalIdAssigner = value;
                    // PropertyHasChanged("ExternalIdAssigner");
                }
            }
        }

        public string ClasscodeCode
        {
            get
            {
// CanReadProperty("ClasscodeCode", true);
                return _classcodeCode;
            }
            set
            {
                // CanWriteProperty("ClasscodeCode", true);
                if (value == null) value = string.Empty;
                if (!_classcodeCode.Equals(value))
                {
                    _classcodeCode = value;
                    // PropertyHasChanged("ClasscodeCode");
                }
            }
        }

        public string ClasscodeDisplayname
        {
            get
            {
// CanReadProperty("ClasscodeDisplayname", true);
                return _classcodeDisplayname;
            }
            set
            {
                // CanWriteProperty("ClasscodeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_classcodeDisplayname.Equals(value))
                {
                    _classcodeDisplayname = value;
                    // PropertyHasChanged("ClasscodeDisplayname");
                }
            }
        }

        public string MoodcodeCode
        {
            get
            {
// CanReadProperty("MoodcodeCode", true);
                return _moodcodeCode;
            }
            set
            {
                // CanWriteProperty("MoodcodeCode", true);
                if (value == null) value = string.Empty;
                if (!_moodcodeCode.Equals(value))
                {
                    _moodcodeCode = value;
                    // PropertyHasChanged("MoodcodeCode");
                }
            }
        }

        public string MoodcodeDisplayname
        {
            get
            {
// CanReadProperty("MoodcodeDisplayname", true);
                return _moodcodeDisplayname;
            }
            set
            {
                // CanWriteProperty("MoodcodeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_moodcodeDisplayname.Equals(value))
                {
                    _moodcodeDisplayname = value;
                    // PropertyHasChanged("MoodcodeDisplayname");
                }
            }
        }

        public string CodeCode
        {
            get
            {
// CanReadProperty("CodeCode", true);
                return _codeCode;
            }
            set
            {
                // CanWriteProperty("CodeCode", true);
                if (value == null) value = string.Empty;
                if (!_codeCode.Equals(value))
                {
                    _codeCode = value;
                    // PropertyHasChanged("CodeCode");
                }
            }
        }

        public string CodeDisplayname
        {
            get
            {
// CanReadProperty("CodeDisplayname", true);
                return _codeDisplayname;
            }
            set
            {
                // CanWriteProperty("CodeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_codeDisplayname.Equals(value))
                {
                    _codeDisplayname = value;
                    // PropertyHasChanged("CodeDisplayname");
                }
            }
        }

        public string CodeCodesys
        {
            get
            {
// CanReadProperty("CodeCodesys", true);
                return _codeCodesys;
            }
            set
            {
                // CanWriteProperty("CodeCodesys", true);
                if (value == null) value = string.Empty;
                if (!_codeCodesys.Equals(value))
                {
                    _codeCodesys = value;
                    // PropertyHasChanged("CodeCodesys");
                }
            }
        }

        public string CodeCodesysname
        {
            get
            {
// CanReadProperty("CodeCodesysname", true);
                return _codeCodesysname;
            }
            set
            {
                // CanWriteProperty("CodeCodesysname", true);
                if (value == null) value = string.Empty;
                if (!_codeCodesysname.Equals(value))
                {
                    _codeCodesysname = value;
                    // PropertyHasChanged("CodeCodesysname");
                }
            }
        }

        public string CodeCodesysver
        {
            get
            {
// CanReadProperty("CodeCodesysver", true);
                return _codeCodesysver;
            }
            set
            {
                // CanWriteProperty("CodeCodesysver", true);
                if (value == null) value = string.Empty;
                if (!_codeCodesysver.Equals(value))
                {
                    _codeCodesysver = value;
                    // PropertyHasChanged("CodeCodesysver");
                }
            }
        }

        public string Title
        {
            get
            {
// CanReadProperty("Title", true);
                return _title;
            }
            set
            {
                // CanWriteProperty("Title", true);
                if (value == null) value = string.Empty;
                if (!_title.Equals(value))
                {
                    _title = value;
                    // PropertyHasChanged("Title");
                }
            }
        }

        public string TextText
        {
            get
            {
// CanReadProperty("TextText", true);
                return _textText;
            }
            set
            {
                // CanWriteProperty("TextText", true);
                if (!_textText.Equals(value))
                {
                    _textText = value;
                    // PropertyHasChanged("TextText");
                }
            }
        }

        public string TextLanguageCode
        {
            get
            {
// CanReadProperty("TextLanguageCode", true);
                return _textLanguageCode;
            }
            set
            {
                // CanWriteProperty("TextLanguageCode", true);
                if (value == null) value = string.Empty;
                if (!_textLanguageCode.Equals(value))
                {
                    _textLanguageCode = value;
                    // PropertyHasChanged("TextLanguageCode");
                }
            }
        }

        public string TextLanguageDisplayname
        {
            get
            {
// CanReadProperty("TextLanguageDisplayname", true);
                return _textLanguageDisplayname;
            }
            set
            {
                // CanWriteProperty("TextLanguageDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_textLanguageDisplayname.Equals(value))
                {
                    _textLanguageDisplayname = value;
                    // PropertyHasChanged("TextLanguageDisplayname");
                }
            }
        }

        public string TextMarkuttypeCode
        {
            get
            {
// CanReadProperty("TextMarkuttypeCode", true);
                return _textMarkuttypeCode;
            }
            set
            {
                // CanWriteProperty("TextMarkuttypeCode", true);
                if (value == null) value = string.Empty;
                if (!_textMarkuttypeCode.Equals(value))
                {
                    _textMarkuttypeCode = value;
                    // PropertyHasChanged("TextMarkuttypeCode");
                }
            }
        }

        public string TextMarkuttypeDisplayname
        {
            get
            {
// CanReadProperty("TextMarkuttypeDisplayname", true);
                return _textMarkuttypeDisplayname;
            }
            set
            {
                // CanWriteProperty("TextMarkuttypeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_textMarkuttypeDisplayname.Equals(value))
                {
                    _textMarkuttypeDisplayname = value;
                    // PropertyHasChanged("TextMarkuttypeDisplayname");
                }
            }
        }

        public string StatuscodeCode
        {
            get
            {
// CanReadProperty("StatuscodeCode", true);
                return _statuscodeCode;
            }
            set
            {
                // CanWriteProperty("StatuscodeCode", true);
                if (value == null) value = string.Empty;
                if (!_statuscodeCode.Equals(value))
                {
                    _statuscodeCode = value;
                    // PropertyHasChanged("StatuscodeCode");
                }
            }
        }

        public string StatuscodeDisplayname
        {
            get
            {
// CanReadProperty("StatuscodeDisplayname", true);
                return _statuscodeDisplayname;
            }
            set
            {
                // CanWriteProperty("StatuscodeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_statuscodeDisplayname.Equals(value))
                {
                    _statuscodeDisplayname = value;
                    // PropertyHasChanged("StatuscodeDisplayname");
                }
            }
        }

        //public DateTime EffectivetimeTimeLow
        //{
        //    get
        //    {
        //        return _effectivetimeTimeLow;
        //    }
        //    set
        //    {
        //        _effectivetimeTimeLow = value;

        //    }
        //}

        public string EffectivetimeTimeLowString
        {
            get
            {

                return _effectivetimeTimeLow;
            }
            set
            {

                if (value == null) value = string.Empty;
                if (!_effectivetimeTimeLow.Equals(value))
                {
                    _effectivetimeTimeLow = value;

                }
            }
        }

        //public DateTime EffectivetimeTimeHigh
        //{
        //    get
        //    {

        //        return _effectivetimeTimeHigh.Date;
        //    }

        //    set
        //    {
        //        _effectivetimeTimeHigh = value;

        //    }
        //}

        public string EffectivetimeTimeHighString
        {
            get
            {

                return _effectivetimeTimeHigh;
            }
            set
            {
                // CanWriteProperty("EffectivetimeTimeHighString", true);
                if (value == null) value = string.Empty;
                if (!_effectivetimeTimeHigh.Equals(value))
                {
                    _effectivetimeTimeHigh = value;
                    // PropertyHasChanged("EffectivetimeTimeHighString");
                }
            }
        }

        //public DateTime Availabilitytime
        //{
        //    get
        //    {

        //        return _availabilitytime;
        //    }

        //    set
        //    {
        //        _availabilitytime = value;

        //    }
        //}

        public string AvailabilitytimeString
        {
            get
            {
   
                return _availabilitytime;
            }
            set
            {

                if (value == null) value = string.Empty;
                if (!_availabilitytime.Equals(value))
                {
                    _availabilitytime = value;
  
                }
            }
        }

        public string ConfidentCode
        {
            get
            {
// CanReadProperty("ConfidentCode", true);
                return _confidentCode;
            }
            set
            {
                // CanWriteProperty("ConfidentCode", true);
                if (value == null) value = string.Empty;
                if (!_confidentCode.Equals(value))
                {
                    _confidentCode = value;
                    // PropertyHasChanged("ConfidentCode");
                }
            }
        }

        public string ConfidentDisplayname
        {
            get
            {
// CanReadProperty("ConfidentDisplayname", true);
                return _confidentDisplayname;
            }
            set
            {
                // CanWriteProperty("ConfidentDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_confidentDisplayname.Equals(value))
                {
                    _confidentDisplayname = value;
                    // PropertyHasChanged("ConfidentDisplayname");
                }
            }
        }

        public string ReasoncodeCode
        {
            get
            {
// CanReadProperty("ReasoncodeCode", true);
                return _reasoncodeCode;
            }
            set
            {
                // CanWriteProperty("ReasoncodeCode", true);
                if (value == null) value = string.Empty;
                if (!_reasoncodeCode.Equals(value))
                {
                    _reasoncodeCode = value;
                    // PropertyHasChanged("ReasoncodeCode");
                }
            }
        }

        public string ReasoncodeDisplayname
        {
            get
            {
// CanReadProperty("ReasoncodeDisplayname", true);
                return _reasoncodeDisplayname;
            }
            set
            {
                // CanWriteProperty("ReasoncodeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_reasoncodeDisplayname.Equals(value))
                {
                    _reasoncodeDisplayname = value;
                    // PropertyHasChanged("ReasoncodeDisplayname");
                }
            }
        }

        public string LanguagecodeCode
        {
            get
            {
// CanReadProperty("LanguagecodeCode", true);
                return _languagecodeCode;
            }
            set
            {
                // CanWriteProperty("LanguagecodeCode", true);
                if (value == null) value = string.Empty;
                if (!_languagecodeCode.Equals(value))
                {
                    _languagecodeCode = value;
                    // PropertyHasChanged("LanguagecodeCode");
                }
            }
        }

        public string LanguagecodeDisplayname
        {
            get
            {
// CanReadProperty("LanguagecodeDisplayname", true);
                return _languagecodeDisplayname;
            }
            set
            {
                // CanWriteProperty("LanguagecodeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_languagecodeDisplayname.Equals(value))
                {
                    _languagecodeDisplayname = value;
                    // PropertyHasChanged("LanguagecodeDisplayname");
                }
            }
        }

        public string Acttypecode
        {
            get
            {
// CanReadProperty("Acttypecode", true);
                return _acttypecode;
            }
            set
            {
                // CanWriteProperty("Acttypecode", true);
                if (value == null) value = string.Empty;
                if (!_acttypecode.Equals(value))
                {
                    _acttypecode = value;
                    // PropertyHasChanged("Acttypecode");
                }
            }
        }

        public string IdExtension
        {
            get
            {
// CanReadProperty("IdExtension", true);
                return _idExtension;
            }
            set
            {
                // CanWriteProperty("IdExtension", true);
                if (value == null) value = string.Empty;
                if (!_idExtension.Equals(value))
                {
                    _idExtension = value;
                    // PropertyHasChanged("IdExtension");
                }
            }
        }

        public string IdRoot
        {
            get
            {
// CanReadProperty("IdRoot", true);
                return _idRoot;
            }
            set
            {
                // CanWriteProperty("IdRoot", true);
                if (value == null) value = string.Empty;
                if (!_idRoot.Equals(value))
                {
                    _idRoot = value;
                    // PropertyHasChanged("IdRoot");
                }
            }
        }

        public string IdAssigner
        {
            get
            {
// CanReadProperty("IdAssigner", true);
                return _idAssigner;
            }
            set
            {
                // CanWriteProperty("IdAssigner", true);
                if (value == null) value = string.Empty;
                if (!_idAssigner.Equals(value))
                {
                    _idAssigner = value;
                    // PropertyHasChanged("IdAssigner");
                }
            }
        }

        public string Id2Extension
        {
            get
            {
// CanReadProperty("Id2Extension", true);
                return _id2Extension;
            }
            set
            {
                // CanWriteProperty("Id2Extension", true);
                if (value == null) value = string.Empty;
                if (!_id2Extension.Equals(value))
                {
                    _id2Extension = value;
                    // PropertyHasChanged("Id2Extension");
                }
            }
        }

        public string Id2Root
        {
            get
            {
// CanReadProperty("Id2Root", true);
                return _id2Root;
            }
            set
            {
                // CanWriteProperty("Id2Root", true);
                if (value == null) value = string.Empty;
                if (!_id2Root.Equals(value))
                {
                    _id2Root = value;
                    // PropertyHasChanged("Id2Root");
                }
            }
        }

        public string Id2Assigner
        {
            get
            {
// CanReadProperty("Id2Assigner", true);
                return _id2Assigner;
            }
            set
            {
                // CanWriteProperty("Id2Assigner", true);
                if (value == null) value = string.Empty;
                if (!_id2Assigner.Equals(value))
                {
                    _id2Assigner = value;
                    // PropertyHasChanged("Id2Assigner");
                }
            }
        }

        public string SetidExtension
        {
            get
            {
// CanReadProperty("SetidExtension", true);
                return _setidExtension;
            }
            set
            {
                // CanWriteProperty("SetidExtension", true);
                if (value == null) value = string.Empty;
                if (!_setidExtension.Equals(value))
                {
                    _setidExtension = value;
                    // PropertyHasChanged("SetidExtension");
                }
            }
        }

        public string SetidRoot
        {
            get
            {
// CanReadProperty("SetidRoot", true);
                return _setidRoot;
            }
            set
            {
                // CanWriteProperty("SetidRoot", true);
                if (value == null) value = string.Empty;
                if (!_setidRoot.Equals(value))
                {
                    _setidRoot = value;
                    // PropertyHasChanged("SetidRoot");
                }
            }
        }

        public string SetidAssigningauthorityname
        {
            get
            {
// CanReadProperty("SetidAssigningauthorityname", true);
                return _setidAssigningauthorityname;
            }
            set
            {
                // CanWriteProperty("SetidAssigningauthorityname", true);
                if (value == null) value = string.Empty;
                if (!_setidAssigningauthorityname.Equals(value))
                {
                    _setidAssigningauthorityname = value;
                    // PropertyHasChanged("SetidAssigningauthorityname");
                }
            }
        }

        public int Versionnumber
        {
            get
            {
// CanReadProperty("Versionnumber", true);
                return _versionnumber;
            }
            set
            {
                // CanWriteProperty("Versionnumber", true);
                if (!_versionnumber.Equals(value))
                {
                    _versionnumber = value;
                    // PropertyHasChanged("Versionnumber");
                }
            }
        }

        public string CompletioncodeCode
        {
            get
            {
// CanReadProperty("CompletioncodeCode", true);
                return _completioncodeCode;
            }
            set
            {
                // CanWriteProperty("CompletioncodeCode", true);
                if (value == null) value = string.Empty;
                if (!_completioncodeCode.Equals(value))
                {
                    _completioncodeCode = value;
                    // PropertyHasChanged("CompletioncodeCode");
                }
            }
        }

        public string CompletioncodeDisplayname
        {
            get
            {
// CanReadProperty("CompletioncodeDisplayname", true);
                return _completioncodeDisplayname;
            }
            set
            {
                // CanWriteProperty("CompletioncodeDisplayname", true);
                if (value == null) value = string.Empty;
                if (!_completioncodeDisplayname.Equals(value))
                {
                    _completioncodeDisplayname = value;
                    // PropertyHasChanged("CompletioncodeDisplayname");
                }
            }
        }

        public string DataMediatype
        {
            get
            {
// CanReadProperty("DataMediatype", true);
                return _dataMediatype;
            }
            set
            {
                // CanWriteProperty("DataMediatype", true);
                if (value == null) value = string.Empty;
                if (!_dataMediatype.Equals(value))
                {
                    _dataMediatype = value;
                    // PropertyHasChanged("DataMediatype");
                }
            }
        }

        public string DataText
        {
            get
            {
// CanReadProperty("DataText", true);
                return _dataText;
            }
            set
            {
                // CanWriteProperty("DataText", true);
                if (!_dataText.Equals(value))
                {
                    _dataText = value;
                    // PropertyHasChanged("DataText");
                }
            }
        }

//        public long AutRoleId
//        {
//            get
//            {
//// CanReadProperty("AutRoleId", true);
//                return _autRoleId;
//            }
//            set
//            {
//                // CanWriteProperty("AutRoleId", true);
//                if (!_autRoleId.Equals(value))
//                {
//                    _autRoleId = value;
//                    // PropertyHasChanged("AutRoleId");
//                }
//            }
//        }

//        public long AutPlayEntityId
//        {
//            get
//            {
//// CanReadProperty("AutPlayEntityId", true);
//                return _autPlayEntityId;
//            }
//            set
//            {
//                // CanWriteProperty("AutPlayEntityId", true);
//                if (!_autPlayEntityId.Equals(value))
//                {
//                    _autPlayEntityId = value;
//                    // PropertyHasChanged("AutPlayEntityId");
//                }
//            }
//        }

//        public string AutExternalIdExtension
//        {
//            get
//            {
//// CanReadProperty("AutExternalIdExtension", true);
//                return _autExternalIdExtension;
//            }
//            set
//            {
//                // CanWriteProperty("AutExternalIdExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_autExternalIdExtension.Equals(value))
//                {
//                    _autExternalIdExtension = value;
//                    // PropertyHasChanged("AutExternalIdExtension");
//                }
//            }
//        }

//        public string AutInitialsExtension
//        {
//            get
//            {
//// CanReadProperty("AutInitialsExtension", true);
//                return _autInitialsExtension;
//            }
//            set
//            {
//                // CanWriteProperty("AutInitialsExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_autInitialsExtension.Equals(value))
//                {
//                    _autInitialsExtension = value;
//                    // PropertyHasChanged("AutInitialsExtension");
//                }
//            }
//        }

//        public string AutClasscodeCode
//        {
//            get
//            {
//// CanReadProperty("AutClasscodeCode", true);
//                return _autClasscodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("AutClasscodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_autClasscodeCode.Equals(value))
//                {
//                    _autClasscodeCode = value;
//                    // PropertyHasChanged("AutClasscodeCode");
//                }
//            }
//        }

//        public string AutNamerolePfx
//        {
//            get
//            {
//// CanReadProperty("AutNamerolePfx", true);
//                return _autNamerolePfx;
//            }
//            set
//            {
//                // CanWriteProperty("AutNamerolePfx", true);
//                if (value == null) value = string.Empty;
//                if (!_autNamerolePfx.Equals(value))
//                {
//                    _autNamerolePfx = value;
//                    // PropertyHasChanged("AutNamerolePfx");
//                }
//            }
//        }

//        public string AutNameroleSfx
//        {
//            get
//            {
//// CanReadProperty("AutNameroleSfx", true);
//                return _autNameroleSfx;
//            }
//            set
//            {
//                // CanWriteProperty("AutNameroleSfx", true);
//                if (value == null) value = string.Empty;
//                if (!_autNameroleSfx.Equals(value))
//                {
//                    _autNameroleSfx = value;
//                    // PropertyHasChanged("AutNameroleSfx");
//                }
//            }
//        }

//        public string AutAdressCtyCode
//        {
//            get
//            {
//// CanReadProperty("AutAdressCtyCode", true);
//                return _autAdressCtyCode;
//            }
//            set
//            {
//                // CanWriteProperty("AutAdressCtyCode", true);
//                if (value == null) value = string.Empty;
//                if (!_autAdressCtyCode.Equals(value))
//                {
//                    _autAdressCtyCode = value;
//                    // PropertyHasChanged("AutAdressCtyCode");
//                }
//            }
//        }

//        public string AutAdressCty
//        {
//            get
//            {
//// CanReadProperty("AutAdressCty", true);
//                return _autAdressCty;
//            }
//            set
//            {
//                // CanWriteProperty("AutAdressCty", true);
//                if (value == null) value = string.Empty;
//                if (!_autAdressCty.Equals(value))
//                {
//                    _autAdressCty = value;
//                    // PropertyHasChanged("AutAdressCty");
//                }
//            }
//        }

//        public string AutAdressZipCode
//        {
//            get
//            {
//// CanReadProperty("AutAdressZipCode", true);
//                return _autAdressZipCode;
//            }
//            set
//            {
//                // CanWriteProperty("AutAdressZipCode", true);
//                if (value == null) value = string.Empty;
//                if (!_autAdressZipCode.Equals(value))
//                {
//                    _autAdressZipCode = value;
//                    // PropertyHasChanged("AutAdressZipCode");
//                }
//            }
//        }

//        public string AutAdressSal
//        {
//            get
//            {
//// CanReadProperty("AutAdressSal", true);
//                return _autAdressSal;
//            }
//            set
//            {
//                // CanWriteProperty("AutAdressSal", true);
//                if (value == null) value = string.Empty;
//                if (!_autAdressSal.Equals(value))
//                {
//                    _autAdressSal = value;
//                    // PropertyHasChanged("AutAdressSal");
//                }
//            }
//        }

//        public string AutAdressPob
//        {
//            get
//            {
//// CanReadProperty("AutAdressPob", true);
//                return _autAdressPob;
//            }
//            set
//            {
//                // CanWriteProperty("AutAdressPob", true);
//                if (value == null) value = string.Empty;
//                if (!_autAdressPob.Equals(value))
//                {
//                    _autAdressPob = value;
//                    // PropertyHasChanged("AutAdressPob");
//                }
//            }
//        }

//        public string AutTelTelephone
//        {
//            get
//            {
//// CanReadProperty("AutTelTelephone", true);
//                return _autTelTelephone;
//            }
//            set
//            {
//                // CanWriteProperty("AutTelTelephone", true);
//                if (value == null) value = string.Empty;
//                if (!_autTelTelephone.Equals(value))
//                {
//                    _autTelTelephone = value;
//                    // PropertyHasChanged("AutTelTelephone");
//                }
//            }
//        }

//        public string AutTelMobile
//        {
//            get
//            {
//// CanReadProperty("AutTelMobile", true);
//                return _autTelMobile;
//            }
//            set
//            {
//                // CanWriteProperty("AutTelMobile", true);
//                if (value == null) value = string.Empty;
//                if (!_autTelMobile.Equals(value))
//                {
//                    _autTelMobile = value;
//                    // PropertyHasChanged("AutTelMobile");
//                }
//            }
//        }

//        public string AutTelFax
//        {
//            get
//            {
//// CanReadProperty("AutTelFax", true);
//                return _autTelFax;
//            }
//            set
//            {
//                // CanWriteProperty("AutTelFax", true);
//                if (value == null) value = string.Empty;
//                if (!_autTelFax.Equals(value))
//                {
//                    _autTelFax = value;
//                    // PropertyHasChanged("AutTelFax");
//                }
//            }
//        }

//        public string AutTelEMail
//        {
//            get
//            {
//// CanReadProperty("AutTelEMail", true);
//                return _autTelEMail;
//            }
//            set
//            {
//                // CanWriteProperty("AutTelEMail", true);
//                if (value == null) value = string.Empty;
//                if (!_autTelEMail.Equals(value))
//                {
//                    _autTelEMail = value;
//                    // PropertyHasChanged("AutTelEMail");
//                }
//            }
//        }

//        public long AutScopeEntityId
//        {
//            get
//            {
//// CanReadProperty("AutScopeEntityId", true);
//                return _autScopeEntityId;
//            }
//            set
//            {
//                // CanWriteProperty("AutScopeEntityId", true);
//                if (!_autScopeEntityId.Equals(value))
//                {
//                    _autScopeEntityId = value;
//                    // PropertyHasChanged("AutScopeEntityId");
//                }
//            }
//        }

//        public string AutHerExtension
//        {
//            get
//            {
//// CanReadProperty("AutHerExtension", true);
//                return _autHerExtension;
//            }
//            set
//            {
//                // CanWriteProperty("AutHerExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_autHerExtension.Equals(value))
//                {
//                    _autHerExtension = value;
//                    // PropertyHasChanged("AutHerExtension");
//                }
//            }
//        }

//        public string AutHprExtension
//        {
//            get
//            {
//// CanReadProperty("AutHprExtension", true);
//                return _autHprExtension;
//            }
//            set
//            {
//                // CanWriteProperty("AutHprExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_autHprExtension.Equals(value))
//                {
//                    _autHprExtension = value;
//                    // PropertyHasChanged("AutHprExtension");
//                }
//            }
//        }

//        public string AutPlClasscodeCode
//        {
//            get
//            {
//// CanReadProperty("AutPlClasscodeCode", true);
//                return _autPlClasscodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("AutPlClasscodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_autPlClasscodeCode.Equals(value))
//                {
//                    _autPlClasscodeCode = value;
//                    // PropertyHasChanged("AutPlClasscodeCode");
//                }
//            }
//        }

//        public string AutPlNameFam
//        {
//            get
//            {
//// CanReadProperty("AutPlNameFam", true);
//                return _autPlNameFam;
//            }
//            set
//            {
//                // CanWriteProperty("AutPlNameFam", true);
//                if (value == null) value = string.Empty;
//                if (!_autPlNameFam.Equals(value))
//                {
//                    _autPlNameFam = value;
//                    // PropertyHasChanged("AutPlNameFam");
//                }
//            }
//        }

//        public string AutPlNameGiv
//        {
//            get
//            {
//// CanReadProperty("AutPlNameGiv", true);
//                return _autPlNameGiv;
//            }
//            set
//            {
//                // CanWriteProperty("AutPlNameGiv", true);
//                if (value == null) value = string.Empty;
//                if (!_autPlNameGiv.Equals(value))
//                {
//                    _autPlNameGiv = value;
//                    // PropertyHasChanged("AutPlNameGiv");
//                }
//            }
//        }

//        public string AutPlNameGiv2
//        {
//            get
//            {
//// CanReadProperty("AutPlNameGiv2", true);
//                return _autPlNameGiv2;
//            }
//            set
//            {
//                // CanWriteProperty("AutPlNameGiv2", true);
//                if (value == null) value = string.Empty;
//                if (!_autPlNameGiv2.Equals(value))
//                {
//                    _autPlNameGiv2 = value;
//                    // PropertyHasChanged("AutPlNameGiv2");
//                }
//            }
//        }

//        public string AutPlNamePfx
//        {
//            get
//            {
//// CanReadProperty("AutPlNamePfx", true);
//                return _autPlNamePfx;
//            }
//            set
//            {
//                // CanWriteProperty("AutPlNamePfx", true);
//                if (value == null) value = string.Empty;
//                if (!_autPlNamePfx.Equals(value))
//                {
//                    _autPlNamePfx = value;
//                    // PropertyHasChanged("AutPlNamePfx");
//                }
//            }
//        }

//        public string AutPlNameSfx
//        {
//            get
//            {
//// CanReadProperty("AutPlNameSfx", true);
//                return _autPlNameSfx;
//            }
//            set
//            {
//                // CanWriteProperty("AutPlNameSfx", true);
//                if (value == null) value = string.Empty;
//                if (!_autPlNameSfx.Equals(value))
//                {
//                    _autPlNameSfx = value;
//                    // PropertyHasChanged("AutPlNameSfx");
//                }
//            }
//        }

//        public string AutOrgNameOrg
//        {
//            get
//            {
//// CanReadProperty("AutOrgNameOrg", true);
//                return _autOrgNameOrg;
//            }
//            set
//            {
//                // CanWriteProperty("AutOrgNameOrg", true);
//                if (value == null) value = string.Empty;
//                if (!_autOrgNameOrg.Equals(value))
//                {
//                    _autOrgNameOrg = value;
//                    // PropertyHasChanged("AutOrgNameOrg");
//                }
//            }
//        }

//        public string AutOrgNameMainOrg
//        {
//            get
//            {
//// CanReadProperty("AutOrgNameMainOrg", true);
//                return _autOrgNameMainOrg;
//            }
//            set
//            {
//                // CanWriteProperty("AutOrgNameMainOrg", true);
//                if (value == null) value = string.Empty;
//                if (!_autOrgNameMainOrg.Equals(value))
//                {
//                    _autOrgNameMainOrg = value;
//                    // PropertyHasChanged("AutOrgNameMainOrg");
//                }
//            }
//        }

//        public string AutOrgCodeCode
//        {
//            get
//            {
//// CanReadProperty("AutOrgCodeCode", true);
//                return _autOrgCodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("AutOrgCodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_autOrgCodeCode.Equals(value))
//                {
//                    _autOrgCodeCode = value;
//                    // PropertyHasChanged("AutOrgCodeCode");
//                }
//            }
//        }

//        public string AutOrgCodeDisplayname
//        {
//            get
//            {
//// CanReadProperty("AutOrgCodeDisplayname", true);
//                return _autOrgCodeDisplayname;
//            }
//            set
//            {
//                // CanWriteProperty("AutOrgCodeDisplayname", true);
//                if (value == null) value = string.Empty;
//                if (!_autOrgCodeDisplayname.Equals(value))
//                {
//                    _autOrgCodeDisplayname = value;
//                    // PropertyHasChanged("AutOrgCodeDisplayname");
//                }
//            }
//        }

//        public string AutHoleorgNameOrg
//        {
//            get
//            {
//// CanReadProperty("AutHoleorgNameOrg", true);
//                return _autHoleorgNameOrg;
//            }
//            set
//            {
//                // CanWriteProperty("AutHoleorgNameOrg", true);
//                if (value == null) value = string.Empty;
//                if (!_autHoleorgNameOrg.Equals(value))
//                {
//                    _autHoleorgNameOrg = value;
//                    // PropertyHasChanged("AutHoleorgNameOrg");
//                }
//            }
//        }

//        public long PatRoleId
//        {
//            get
//            {
//// CanReadProperty("PatRoleId", true);
//                return _patRoleId;
//            }
//            set
//            {
//                // CanWriteProperty("PatRoleId", true);
//                if (!_patRoleId.Equals(value))
//                {
//                    _patRoleId = value;
//                    // PropertyHasChanged("PatRoleId");
//                }
//            }
//        }

//        public string PatExternalIdExtension
//        {
//            get
//            {
//// CanReadProperty("PatExternalIdExtension", true);
//                return _patExternalIdExtension;
//            }
//            set
//            {
//                // CanWriteProperty("PatExternalIdExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_patExternalIdExtension.Equals(value))
//                {
//                    _patExternalIdExtension = value;
//                    // PropertyHasChanged("PatExternalIdExtension");
//                }
//            }
//        }

//        public string PatIdExtension
//        {
//            get
//            {
//// CanReadProperty("PatIdExtension", true);
//                return _patIdExtension;
//            }
//            set
//            {
//                // CanWriteProperty("PatIdExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_patIdExtension.Equals(value))
//                {
//                    _patIdExtension = value;
//                    // PropertyHasChanged("PatIdExtension");
//                }
//            }
//        }

//        public long PatPsnEntityId
//        {
//            get
//            {
//// CanReadProperty("PatPsnEntityId", true);
//                return _patPsnEntityId;
//            }
//            set
//            {
//                // CanWriteProperty("PatPsnEntityId", true);
//                if (!_patPsnEntityId.Equals(value))
//                {
//                    _patPsnEntityId = value;
//                    // PropertyHasChanged("PatPsnEntityId");
//                }
//            }
//        }

//        public string PatPsnExternalIdExtension
//        {
//            get
//            {
//// CanReadProperty("PatPsnExternalIdExtension", true);
//                return _patPsnExternalIdExtension;
//            }
//            set
//            {
//                // CanWriteProperty("PatPsnExternalIdExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_patPsnExternalIdExtension.Equals(value))
//                {
//                    _patPsnExternalIdExtension = value;
//                    // PropertyHasChanged("PatPsnExternalIdExtension");
//                }
//            }
//        }

//        public string PatNameFam
//        {
//            get
//            {
//// CanReadProperty("PatNameFam", true);
//                return _patNameFam;
//            }
//            set
//            {
//                // CanWriteProperty("PatNameFam", true);
//                if (value == null) value = string.Empty;
//                if (!_patNameFam.Equals(value))
//                {
//                    _patNameFam = value;
//                    // PropertyHasChanged("PatNameFam");
//                }
//            }
//        }

//        public string PatNameGiv
//        {
//            get
//            {
//// CanReadProperty("PatNameGiv", true);
//                return _patNameGiv;
//            }
//            set
//            {
//                // CanWriteProperty("PatNameGiv", true);
//                if (value == null) value = string.Empty;
//                if (!_patNameGiv.Equals(value))
//                {
//                    _patNameGiv = value;
//                    // PropertyHasChanged("PatNameGiv");
//                }
//            }
//        }

//        public string PatNameGiv2
//        {
//            get
//            {
//// CanReadProperty("PatNameGiv2", true);
//                return _patNameGiv2;
//            }
//            set
//            {
//                // CanWriteProperty("PatNameGiv2", true);
//                if (value == null) value = string.Empty;
//                if (!_patNameGiv2.Equals(value))
//                {
//                    _patNameGiv2 = value;
//                    // PropertyHasChanged("PatNameGiv2");
//                }
//            }
//        }

//        public string PatNamePfx
//        {
//            get
//            {
//// CanReadProperty("PatNamePfx", true);
//                return _patNamePfx;
//            }
//            set
//            {
//                // CanWriteProperty("PatNamePfx", true);
//                if (value == null) value = string.Empty;
//                if (!_patNamePfx.Equals(value))
//                {
//                    _patNamePfx = value;
//                    // PropertyHasChanged("PatNamePfx");
//                }
//            }
//        }

//        public string PatNameSfx
//        {
//            get
//            {
//// CanReadProperty("PatNameSfx", true);
//                return _patNameSfx;
//            }
//            set
//            {
//                // CanWriteProperty("PatNameSfx", true);
//                if (value == null) value = string.Empty;
//                if (!_patNameSfx.Equals(value))
//                {
//                    _patNameSfx = value;
//                    // PropertyHasChanged("PatNameSfx");
//                }
//            }
//        }

//        public string PatTelecomTelephone
//        {
//            get
//            {
//// CanReadProperty("PatTelecomTelephone", true);
//                return _patTelecomTelephone;
//            }
//            set
//            {
//                // CanWriteProperty("PatTelecomTelephone", true);
//                if (value == null) value = string.Empty;
//                if (!_patTelecomTelephone.Equals(value))
//                {
//                    _patTelecomTelephone = value;
//                    // PropertyHasChanged("PatTelecomTelephone");
//                }
//            }
//        }

//        public string PatAdressCntCode
//        {
//            get
//            {
//// CanReadProperty("PatAdressCntCode", true);
//                return _patAdressCntCode;
//            }
//            set
//            {
//                // CanWriteProperty("PatAdressCntCode", true);
//                if (value == null) value = string.Empty;
//                if (!_patAdressCntCode.Equals(value))
//                {
//                    _patAdressCntCode = value;
//                    // PropertyHasChanged("PatAdressCntCode");
//                }
//            }
//        }

//        public string PatAdressCnt
//        {
//            get
//            {
//// CanReadProperty("PatAdressCnt", true);
//                return _patAdressCnt;
//            }
//            set
//            {
//                // CanWriteProperty("PatAdressCnt", true);
//                if (value == null) value = string.Empty;
//                if (!_patAdressCnt.Equals(value))
//                {
//                    _patAdressCnt = value;
//                    // PropertyHasChanged("PatAdressCnt");
//                }
//            }
//        }

//        public string PatAdressCtyCode
//        {
//            get
//            {
//// CanReadProperty("PatAdressCtyCode", true);
//                return _patAdressCtyCode;
//            }
//            set
//            {
//                // CanWriteProperty("PatAdressCtyCode", true);
//                if (value == null) value = string.Empty;
//                if (!_patAdressCtyCode.Equals(value))
//                {
//                    _patAdressCtyCode = value;
//                    // PropertyHasChanged("PatAdressCtyCode");
//                }
//            }
//        }

//        public string PatAdressCty
//        {
//            get
//            {
//// CanReadProperty("PatAdressCty", true);
//                return _patAdressCty;
//            }
//            set
//            {
//                // CanWriteProperty("PatAdressCty", true);
//                if (value == null) value = string.Empty;
//                if (!_patAdressCty.Equals(value))
//                {
//                    _patAdressCty = value;
//                    // PropertyHasChanged("PatAdressCty");
//                }
//            }
//        }

//        public string PatAdressZipCode
//        {
//            get
//            {
//// CanReadProperty("PatAdressZipCode", true);
//                return _patAdressZipCode;
//            }
//            set
//            {
//                // CanWriteProperty("PatAdressZipCode", true);
//                if (value == null) value = string.Empty;
//                if (!_patAdressZipCode.Equals(value))
//                {
//                    _patAdressZipCode = value;
//                    // PropertyHasChanged("PatAdressZipCode");
//                }
//            }
//        }

//        public string PatAdressSal
//        {
//            get
//            {
//// CanReadProperty("PatAdressSal", true);
//                return _patAdressSal;
//            }
//            set
//            {
//                // CanWriteProperty("PatAdressSal", true);
//                if (value == null) value = string.Empty;
//                if (!_patAdressSal.Equals(value))
//                {
//                    _patAdressSal = value;
//                    // PropertyHasChanged("PatAdressSal");
//                }
//            }
//        }

//        public string PatAdressDir
//        {
//            get
//            {
//// CanReadProperty("PatAdressDir", true);
//                return _patAdressDir;
//            }
//            set
//            {
//                // CanWriteProperty("PatAdressDir", true);
//                if (value == null) value = string.Empty;
//                if (!_patAdressDir.Equals(value))
//                {
//                    _patAdressDir = value;
//                    // PropertyHasChanged("PatAdressDir");
//                }
//            }
//        }

//        public DateTime PatBirthtime
//        {
//            get
//            {

//                return _patBirthtime;
//            }
//            set
//            {
//                _patBirthtime = value;

//            }
//        }

////        public string PatBirthtimeString
////        {
////            get
////            {
////// CanReadProperty("PatBirthtimeString", true);
////                return _patBirthtime.Text;
////            }
////            set
////            {
////                // CanWriteProperty("PatBirthtimeString", true);
////                if (value == null) value = string.Empty;
////                if (!_patBirthtime.Equals(value))
////                {
////                    _patBirthtime.Text = value;
////                    // PropertyHasChanged("PatBirthtimeString");
////                }
////            }
////        }

//        public string PatGendercodeDisplayname
//        {
//            get
//            {
//// CanReadProperty("PatGendercodeDisplayname", true);
//                return _patGendercodeDisplayname;
//            }
//            set
//            {
//                // CanWriteProperty("PatGendercodeDisplayname", true);
//                if (value == null) value = string.Empty;
//                if (!_patGendercodeDisplayname.Equals(value))
//                {
//                    _patGendercodeDisplayname = value;
//                    // PropertyHasChanged("PatGendercodeDisplayname");
//                }
//            }
//        }

//        public string PatFnrExtension
//        {
//            get
//            {
//// CanReadProperty("PatFnrExtension", true);
//                return _patFnrExtension;
//            }
//            set
//            {
//                // CanWriteProperty("PatFnrExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_patFnrExtension.Equals(value))
//                {
//                    _patFnrExtension = value;
//                    // PropertyHasChanged("PatFnrExtension");
//                }
//            }
//        }

//        public string PatFnrRoot
//        {
//            get
//            {
//// CanReadProperty("PatFnrRoot", true);
//                return _patFnrRoot;
//            }
//            set
//            {
//                // CanWriteProperty("PatFnrRoot", true);
//                if (value == null) value = string.Empty;
//                if (!_patFnrRoot.Equals(value))
//                {
//                    _patFnrRoot = value;
//                    // PropertyHasChanged("PatFnrRoot");
//                }
//            }
//        }

//        public string PatPnrExtension
//        {
//            get
//            {
//// CanReadProperty("PatPnrExtension", true);
//                return _patPnrExtension;
//            }
//            set
//            {
//                // CanWriteProperty("PatPnrExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_patPnrExtension.Equals(value))
//                {
//                    _patPnrExtension = value;
//                    // PropertyHasChanged("PatPnrExtension");
//                }
//            }
//        }

//        public string PatPnrRoot
//        {
//            get
//            {
//// CanReadProperty("PatPnrRoot", true);
//                return _patPnrRoot;
//            }
//            set
//            {
//                // CanWriteProperty("PatPnrRoot", true);
//                if (value == null) value = string.Empty;
//                if (!_patPnrRoot.Equals(value))
//                {
//                    _patPnrRoot = value;
//                    // PropertyHasChanged("PatPnrRoot");
//                }
//            }
//        }

//        public long RecpRoleId
//        {
//            get
//            {
//// CanReadProperty("RecpRoleId", true);
//                return _recpRoleId;
//            }
//            set
//            {
//                // CanWriteProperty("RecpRoleId", true);
//                if (!_recpRoleId.Equals(value))
//                {
//                    _recpRoleId = value;
//                    // PropertyHasChanged("RecpRoleId");
//                }
//            }
//        }

//        public long RecpPlayEntityId
//        {
//            get
//            {
//// CanReadProperty("RecpPlayEntityId", true);
//                return _recpPlayEntityId;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlayEntityId", true);
//                if (!_recpPlayEntityId.Equals(value))
//                {
//                    _recpPlayEntityId = value;
//                    // PropertyHasChanged("RecpPlayEntityId");
//                }
//            }
//        }

//        public string RecpExternalIdExtension
//        {
//            get
//            {
//// CanReadProperty("RecpExternalIdExtension", true);
//                return _recpExternalIdExtension;
//            }
//            set
//            {
//                // CanWriteProperty("RecpExternalIdExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_recpExternalIdExtension.Equals(value))
//                {
//                    _recpExternalIdExtension = value;
//                    // PropertyHasChanged("RecpExternalIdExtension");
//                }
//            }
//        }

//        public string RecpInitialsExtension
//        {
//            get
//            {
//// CanReadProperty("RecpInitialsExtension", true);
//                return _recpInitialsExtension;
//            }
//            set
//            {
//                // CanWriteProperty("RecpInitialsExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_recpInitialsExtension.Equals(value))
//                {
//                    _recpInitialsExtension = value;
//                    // PropertyHasChanged("RecpInitialsExtension");
//                }
//            }
//        }

//        public string RecpClasscodeCode
//        {
//            get
//            {
//// CanReadProperty("RecpClasscodeCode", true);
//                return _recpClasscodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("RecpClasscodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_recpClasscodeCode.Equals(value))
//                {
//                    _recpClasscodeCode = value;
//                    // PropertyHasChanged("RecpClasscodeCode");
//                }
//            }
//        }

//        public string RecpCodeCode
//        {
//            get
//            {
//// CanReadProperty("RecpCodeCode", true);
//                return _recpCodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("RecpCodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_recpCodeCode.Equals(value))
//                {
//                    _recpCodeCode = value;
//                    // PropertyHasChanged("RecpCodeCode");
//                }
//            }
//        }

//        public string RecpCodeDisplayname
//        {
//            get
//            {
//// CanReadProperty("RecpCodeDisplayname", true);
//                return _recpCodeDisplayname;
//            }
//            set
//            {
//                // CanWriteProperty("RecpCodeDisplayname", true);
//                if (value == null) value = string.Empty;
//                if (!_recpCodeDisplayname.Equals(value))
//                {
//                    _recpCodeDisplayname = value;
//                    // PropertyHasChanged("RecpCodeDisplayname");
//                }
//            }
//        }

//        public string RecpNamerolePfx
//        {
//            get
//            {
//// CanReadProperty("RecpNamerolePfx", true);
//                return _recpNamerolePfx;
//            }
//            set
//            {
//                // CanWriteProperty("RecpNamerolePfx", true);
//                if (value == null) value = string.Empty;
//                if (!_recpNamerolePfx.Equals(value))
//                {
//                    _recpNamerolePfx = value;
//                    // PropertyHasChanged("RecpNamerolePfx");
//                }
//            }
//        }

//        public string RecpNameroleSfx
//        {
//            get
//            {
//// CanReadProperty("RecpNameroleSfx", true);
//                return _recpNameroleSfx;
//            }
//            set
//            {
//                // CanWriteProperty("RecpNameroleSfx", true);
//                if (value == null) value = string.Empty;
//                if (!_recpNameroleSfx.Equals(value))
//                {
//                    _recpNameroleSfx = value;
//                    // PropertyHasChanged("RecpNameroleSfx");
//                }
//            }
//        }

//        public string RecpAdressCty
//        {
//            get
//            {
//// CanReadProperty("RecpAdressCty", true);
//                return _recpAdressCty;
//            }
//            set
//            {
//                // CanWriteProperty("RecpAdressCty", true);
//                if (value == null) value = string.Empty;
//                if (!_recpAdressCty.Equals(value))
//                {
//                    _recpAdressCty = value;
//                    // PropertyHasChanged("RecpAdressCty");
//                }
//            }
//        }

//        public string RecpAdressZipCode
//        {
//            get
//            {
//// CanReadProperty("RecpAdressZipCode", true);
//                return _recpAdressZipCode;
//            }
//            set
//            {
//                // CanWriteProperty("RecpAdressZipCode", true);
//                if (value == null) value = string.Empty;
//                if (!_recpAdressZipCode.Equals(value))
//                {
//                    _recpAdressZipCode = value;
//                    // PropertyHasChanged("RecpAdressZipCode");
//                }
//            }
//        }

//        public string RecpAdressSal
//        {
//            get
//            {
//// CanReadProperty("RecpAdressSal", true);
//                return _recpAdressSal;
//            }
//            set
//            {
//                // CanWriteProperty("RecpAdressSal", true);
//                if (value == null) value = string.Empty;
//                if (!_recpAdressSal.Equals(value))
//                {
//                    _recpAdressSal = value;
//                    // PropertyHasChanged("RecpAdressSal");
//                }
//            }
//        }

//        public string RecpTelTelephone
//        {
//            get
//            {
//// CanReadProperty("RecpTelTelephone", true);
//                return _recpTelTelephone;
//            }
//            set
//            {
//                // CanWriteProperty("RecpTelTelephone", true);
//                if (value == null) value = string.Empty;
//                if (!_recpTelTelephone.Equals(value))
//                {
//                    _recpTelTelephone = value;
//                    // PropertyHasChanged("RecpTelTelephone");
//                }
//            }
//        }

//        public string RecpTelMobile
//        {
//            get
//            {
//// CanReadProperty("RecpTelMobile", true);
//                return _recpTelMobile;
//            }
//            set
//            {
//                // CanWriteProperty("RecpTelMobile", true);
//                if (value == null) value = string.Empty;
//                if (!_recpTelMobile.Equals(value))
//                {
//                    _recpTelMobile = value;
//                    // PropertyHasChanged("RecpTelMobile");
//                }
//            }
//        }

//        public string RecpTelFax
//        {
//            get
//            {
//// CanReadProperty("RecpTelFax", true);
//                return _recpTelFax;
//            }
//            set
//            {
//                // CanWriteProperty("RecpTelFax", true);
//                if (value == null) value = string.Empty;
//                if (!_recpTelFax.Equals(value))
//                {
//                    _recpTelFax = value;
//                    // PropertyHasChanged("RecpTelFax");
//                }
//            }
//        }

//        public string RecpTelEMail
//        {
//            get
//            {
//// CanReadProperty("RecpTelEMail", true);
//                return _recpTelEMail;
//            }
//            set
//            {
//                // CanWriteProperty("RecpTelEMail", true);
//                if (value == null) value = string.Empty;
//                if (!_recpTelEMail.Equals(value))
//                {
//                    _recpTelEMail = value;
//                    // PropertyHasChanged("RecpTelEMail");
//                }
//            }
//        }

//        public long RecpScopeEntityId
//        {
//            get
//            {
//// CanReadProperty("RecpScopeEntityId", true);
//                return _recpScopeEntityId;
//            }
//            set
//            {
//                // CanWriteProperty("RecpScopeEntityId", true);
//                if (!_recpScopeEntityId.Equals(value))
//                {
//                    _recpScopeEntityId = value;
//                    // PropertyHasChanged("RecpScopeEntityId");
//                }
//            }
//        }

//        public string RecpHerExtension
//        {
//            get
//            {
//// CanReadProperty("RecpHerExtension", true);
//                return _recpHerExtension;
//            }
//            set
//            {
//                // CanWriteProperty("RecpHerExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_recpHerExtension.Equals(value))
//                {
//                    _recpHerExtension = value;
//                    // PropertyHasChanged("RecpHerExtension");
//                }
//            }
//        }

//        public string RecpHprExtension
//        {
//            get
//            {
//// CanReadProperty("RecpHprExtension", true);
//                return _recpHprExtension;
//            }
//            set
//            {
//                // CanWriteProperty("RecpHprExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_recpHprExtension.Equals(value))
//                {
//                    _recpHprExtension = value;
//                    // PropertyHasChanged("RecpHprExtension");
//                }
//            }
//        }

//        public string RecpPlClasscodeCode
//        {
//            get
//            {
//// CanReadProperty("RecpPlClasscodeCode", true);
//                return _recpPlClasscodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlClasscodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlClasscodeCode.Equals(value))
//                {
//                    _recpPlClasscodeCode = value;
//                    // PropertyHasChanged("RecpPlClasscodeCode");
//                }
//            }
//        }

//        public string RecpPlExternalIdExtension
//        {
//            get
//            {
//// CanReadProperty("RecpPlExternalIdExtension", true);
//                return _recpPlExternalIdExtension;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlExternalIdExtension", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlExternalIdExtension.Equals(value))
//                {
//                    _recpPlExternalIdExtension = value;
//                    // PropertyHasChanged("RecpPlExternalIdExtension");
//                }
//            }
//        }

//        public string RecpPlCodeCode
//        {
//            get
//            {
//// CanReadProperty("RecpPlCodeCode", true);
//                return _recpPlCodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlCodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlCodeCode.Equals(value))
//                {
//                    _recpPlCodeCode = value;
//                    // PropertyHasChanged("RecpPlCodeCode");
//                }
//            }
//        }

//        public string RecpPlCodeDisplayname
//        {
//            get
//            {
//// CanReadProperty("RecpPlCodeDisplayname", true);
//                return _recpPlCodeDisplayname;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlCodeDisplayname", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlCodeDisplayname.Equals(value))
//                {
//                    _recpPlCodeDisplayname = value;
//                    // PropertyHasChanged("RecpPlCodeDisplayname");
//                }
//            }
//        }

//        public string RecpPlNameFam
//        {
//            get
//            {
//// CanReadProperty("RecpPlNameFam", true);
//                return _recpPlNameFam;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlNameFam", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlNameFam.Equals(value))
//                {
//                    _recpPlNameFam = value;
//                    // PropertyHasChanged("RecpPlNameFam");
//                }
//            }
//        }

//        public string RecpPlNameGiv
//        {
//            get
//            {
//// CanReadProperty("RecpPlNameGiv", true);
//                return _recpPlNameGiv;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlNameGiv", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlNameGiv.Equals(value))
//                {
//                    _recpPlNameGiv = value;
//                    // PropertyHasChanged("RecpPlNameGiv");
//                }
//            }
//        }

//        public string RecpPlNameGiv2
//        {
//            get
//            {
//// CanReadProperty("RecpPlNameGiv2", true);
//                return _recpPlNameGiv2;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlNameGiv2", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlNameGiv2.Equals(value))
//                {
//                    _recpPlNameGiv2 = value;
//                    // PropertyHasChanged("RecpPlNameGiv2");
//                }
//            }
//        }

//        public string RecpPlNamePfx
//        {
//            get
//            {
//// CanReadProperty("RecpPlNamePfx", true);
//                return _recpPlNamePfx;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlNamePfx", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlNamePfx.Equals(value))
//                {
//                    _recpPlNamePfx = value;
//                    // PropertyHasChanged("RecpPlNamePfx");
//                }
//            }
//        }

//        public string RecpPlNameSfx
//        {
//            get
//            {
//// CanReadProperty("RecpPlNameSfx", true);
//                return _recpPlNameSfx;
//            }
//            set
//            {
//                // CanWriteProperty("RecpPlNameSfx", true);
//                if (value == null) value = string.Empty;
//                if (!_recpPlNameSfx.Equals(value))
//                {
//                    _recpPlNameSfx = value;
//                    // PropertyHasChanged("RecpPlNameSfx");
//                }
//            }
//        }

//        public string RecpOrgNameOrg
//        {
//            get
//            {
//// CanReadProperty("RecpOrgNameOrg", true);
//                return _recpOrgNameOrg;
//            }
//            set
//            {
//                // CanWriteProperty("RecpOrgNameOrg", true);
//                if (value == null) value = string.Empty;
//                if (!_recpOrgNameOrg.Equals(value))
//                {
//                    _recpOrgNameOrg = value;
//                    // PropertyHasChanged("RecpOrgNameOrg");
//                }
//            }
//        }

//        public string RecpOrgNameMainOrg
//        {
//            get
//            {
//// CanReadProperty("RecpOrgNameMainOrg", true);
//                return _recpOrgNameMainOrg;
//            }
//            set
//            {
//                // CanWriteProperty("RecpOrgNameMainOrg", true);
//                if (value == null) value = string.Empty;
//                if (!_recpOrgNameMainOrg.Equals(value))
//                {
//                    _recpOrgNameMainOrg = value;
//                    // PropertyHasChanged("RecpOrgNameMainOrg");
//                }
//            }
//        }

//        public string RecpOrgCodeCode
//        {
//            get
//            {
//// CanReadProperty("RecpOrgCodeCode", true);
//                return _recpOrgCodeCode;
//            }
//            set
//            {
//                // CanWriteProperty("RecpOrgCodeCode", true);
//                if (value == null) value = string.Empty;
//                if (!_recpOrgCodeCode.Equals(value))
//                {
//                    _recpOrgCodeCode = value;
//                    // PropertyHasChanged("RecpOrgCodeCode");
//                }
//            }
//        }

//        public string RecpOrgCodeDisplayname
//        {
//            get
//            {
//// CanReadProperty("RecpOrgCodeDisplayname", true);
//                return _recpOrgCodeDisplayname;
//            }
//            set
//            {
//                // CanWriteProperty("RecpOrgCodeDisplayname", true);
//                if (value == null) value = string.Empty;
//                if (!_recpOrgCodeDisplayname.Equals(value))
//                {
//                    _recpOrgCodeDisplayname = value;
//                    // PropertyHasChanged("RecpOrgCodeDisplayname");
//                }
//            }
//        }

//        public string RecpHoleorgNameOrg
//        {
//            get
//            {
//// CanReadProperty("RecpHoleorgNameOrg", true);
//                return _recpHoleorgNameOrg;
//            }
//            set
//            {
//                // CanWriteProperty("RecpHoleorgNameOrg", true);
//                if (value == null) value = string.Empty;
//                if (!_recpHoleorgNameOrg.Equals(value))
//                {
//                    _recpHoleorgNameOrg = value;
//                    // PropertyHasChanged("RecpHoleorgNameOrg");
//                }
//            }
//        }
    }


    public class ClinDocAutPatRecBlob_DTOList
    {
        private List<ClinDocAutPatRecBlob_DTO> AllInfItems = new List<ClinDocAutPatRecBlob_DTO>();

        public void Add(ClinDocAutPatRecBlob_DTO aDto)
        {
            AllInfItems.Add(aDto);
        }

        public ClinDocAutPatRecBlob_DTO[] GetArray()
        {
            return AllInfItems.ToArray();
        }
    }


}





