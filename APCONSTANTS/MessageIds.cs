using System;
using System.Collections.Generic;
using System.Text;

namespace APConstants
{

    public class MessageId
    {

        private string _HCPType = string.Empty;
        private string _HCPFullType = string.Empty;
        private string _HCP_Name = string.Empty;
        private string _HER_ID_ORG = string.Empty;
        private string _ENH_ID = string.Empty;
        private string _HER_ID_DEPT = string.Empty;
        private string _AVD_ID_DEPT = string.Empty;
        private string _HER_ID_PSN = string.Empty;
        private string _RESH_ID = string.Empty;
        private string _HPR_ID = string.Empty;
        private string _FNR_ID = string.Empty;  // Føødselsnummer
        private string _DNR_ID = string.Empty;  // D- nummer
        private string _FHN_ID = string.Empty;  // Felles hjelpenummer
        private string _DUF_ID = string.Empty;

        private string _BY_REQUESTER_ID = string.Empty;
        private string _BY_SERVICEPROVIDER_ID = string.Empty;
        private long _INTERNAL_ID = 0;

        public string BY_SERVICEPROVIDER_ID
        {
            get { return _BY_SERVICEPROVIDER_ID; }
            set { _BY_SERVICEPROVIDER_ID = value; }
        }


        public string BY_REQUESTER_ID
        {
            get { return _BY_REQUESTER_ID; }
            set { _BY_REQUESTER_ID = value; }
        }

        public string HCPFullType
        {
            get { return _HCPFullType; }
            set { _HCPFullType = value; }
        }


        public string HCPType
        {
            get { return _HCPType; }
            set { _HCPType = value; }
        }



        public string HCP_Name
        {
            get { return _HCP_Name; }
            set { _HCP_Name = value; }
        }


        public string HER_ID_PSN
        {
            get { return _HER_ID_PSN; }
            set { _HER_ID_PSN = value; }
        }

        public string HER_ID_ORG
        {
            get { return _HER_ID_ORG; }
            set { _HER_ID_ORG = value; }
        }


        public string HER_ID_DEPT
        {
            get { return _HER_ID_DEPT; }
            set { _HER_ID_DEPT = value; }
        }


        public string AVD_ID_DEPT
        {
            get { return _AVD_ID_DEPT; }
            set { _AVD_ID_DEPT = value; }
        }


        public string ENH_ID
        {
            get { return _ENH_ID; }
            set { _ENH_ID = value; }
        }


        public string RESH_ID
        {
            get { return _RESH_ID; }
            set { _RESH_ID = value; }
        }

        public string HPR_ID
        {
            get { return _HPR_ID; }
            set { _HPR_ID = value; }
        }

        public string FNR_ID
        {
            get { return _FNR_ID; }
            set { _FNR_ID = value; }
        }

        public long INTERNAL_ID
        {
            get { return _INTERNAL_ID; }
            set { _INTERNAL_ID = value; }
        }

        public string DNR_ID
        {
            get
            {
                return _DNR_ID;
            }

            set
            {
                _DNR_ID = value;
            }
        }

        public string FHN_ID
        {
            get
            {
                return _FHN_ID;
            }

            set
            {
                _FHN_ID = value;
            }
        }

        public string DUF_ID
        {
            get
            {
                return _DUF_ID;
            }

            set
            {
                _DUF_ID = value;
            }
        }


    }



    public class MessageIds
    {
        private List<MessageId> AllInfItems = new List<MessageId>();

        public void Add(MessageId aDto)
        {
            AllInfItems.Add(aDto);
        }

        public MessageId[] GetArray()
        {
            return AllInfItems.ToArray();
        }



        public MessageId RelatedPractitionerIds
        {
            get
            {

                MessageId ret = null;

                foreach (MessageId aII in AllInfItems)
                {
                    if (aII.HCPType == "RELHAGENT")
                    {
                        ret = aII;
                    }

                }

                return ret;
            }
        }


        public List<MessageId> CopyDestIds
        {
            get
            {

                List<MessageId> ret = null;

                foreach (MessageId aII in AllInfItems)
                {
                    if (aII.HCPType == "COPYDEST")
                    {
                        if (ret == null)
                        {
                            ret = new List<MessageId>();
                        }

                        ret.Add(aII);
                    }

                }

                return ret;
            }
        }


        public MessageId PatientIds
        {
            get
            {

                MessageId ret = null;

                foreach (MessageId aII in AllInfItems)
                {
                    if (aII.HCPType == "PATIENT")
                    {
                        ret = aII;
                    }

                }

                return ret;
            }
        }

        public MessageId ApprecSenderIds
        {
            get
            {

                MessageId ret = null;

                foreach (MessageId aII in AllInfItems)
                {
                    if (aII.HCPType == "SENDER")
                    {
                        ret = aII;
                    }

                }

                return ret;
            }
        }


        public MessageId ApprecReceiverIds
        {
            get
            {

                MessageId ret = null;

                foreach (MessageId aII in AllInfItems)
                {
                    if (aII.HCPType == "RECEIVER")
                    {
                        ret = aII;
                    }

                }

                return ret;
            }
        }

        public MessageId RequesterIds
        {
            get
            {

                MessageId ret = null;

                foreach (MessageId aII in AllInfItems)
                {
                    if (aII.HCPType == "REQUESTER")
                    {
                        ret = aII;
                    }

                }

                return ret;
            }
        }


        public MessageId ServiceProviderIds
        {
            get
            {

                MessageId ret = null;

                foreach (MessageId aII in AllInfItems)
                {
                    if (aII.HCPType == "SERVPROVIDER")
                    {
                        ret = aII;
                    }

                }

                return ret;
            }
        }
    }
}
