using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKithINterfaces
{
    public class MessageActors
    {
        //string _currentOrgHer = string.Empty;
        //string _currentOrgEnh = string.Empty;

        public MessageActors()
        {
            //_currentOrgHer = aCurrentOrgHer;
            //_currentOrgEnh = aCurrentOrgEnh;

        }
        private IKithINterfaces.HCP _sender;
        private IKithINterfaces.HCP _receiver;
        private IKithINterfaces.HCP _receiver_original;
        private List<IKithINterfaces.HCP> _copyDestinations;

        public HCP Sender
        {
            get
            {
                return _sender;
            }

            set
            {
                _sender = value;
            }
        }

        public HCP Receiver
        {
            get
            {
                return _receiver;
            }

            set
            {
                _receiver = value;
            }
        }

        public List<HCP> CopyDestinations
        {
            get
            {
                return _copyDestinations;
            }

            set
            {
                _copyDestinations = value;
            }
        }

        public HCP Receiver_original
        {
            get
            {
                return _receiver_original;
            }

            set
            {
                _receiver_original = value;
            }
        }


        public bool SetReceiver(string _ENH, string _HER)
        {
            //_currentOrgHer = _HER;
            //_currentOrgEnh = _ENH;

            bool receiverFound = false;

            if (Receiver != null && Receiver.Inst != null
                 && Receiver.Inst != null && Receiver.Inst.Id != null)
            {
                receiverFound = IsReceiver(Receiver, _ENH, _HER);

                if (!receiverFound)  // Må sjekke om vi er kopimottaker
                {
                    foreach (var aHcp in CopyDestinations)
                    {
                        receiverFound = IsReceiver(Receiver, _ENH, _HER);
                    }
                }
            }
            return receiverFound;
        }

        public bool IsReceiver(HCP aHcp, string _ENH, string _HER)
        {
            bool receiverFound = false;
            if (aHcp.Inst != null && aHcp.Inst.TypeId != null)
            {
                if (aHcp.Inst.TypeId.V == "ENH")
                {
                    if (aHcp.Inst.Id == _ENH)
                    {
                        receiverFound = true;
                        Receiver_original = Receiver;
                        Receiver = aHcp;
                    }
                }

                if (aHcp.Inst.TypeId.V == "HER" && !receiverFound)
                {
                    if (Receiver.Inst.Id == _HER)
                    {
                        receiverFound = true;
                        Receiver_original = Receiver;
                        Receiver = aHcp;
                    }
                }
            }
            return receiverFound;
        }


        public HCP  GetReceiver(string _ENH, string _HER)
        {

            bool receiverFound = false;

            HCP aRet = null;


            HCP aReceiver = Receiver;

            if (aReceiver.Inst.TypeId.V == "ENH")
            {
                if (aReceiver.Inst.Id == _ENH)
                {

                    aRet = aReceiver;
                    receiverFound = true;
                }
            }

            if (aReceiver.Inst.TypeId.V == "HER" && !receiverFound)
            {
                if (Receiver.Inst.Id == _HER)
                {
                    aRet = aReceiver;
                    receiverFound = true;
                }
            }


            if (!receiverFound)  // Må sjekke om vi er kopimottaker
            {
                foreach (var aHcp in CopyDestinations)
                {
                    if (aHcp.Inst.TypeId.V == "ENH")
                    {
                        if (aHcp.Inst.Id == _ENH)
                        {
                           
                            aRet = aHcp;
                            receiverFound = true;
                        }
                    }

                    if (aHcp.Inst.TypeId.V == "HER" && !receiverFound)
                    {
                        if (Receiver.Inst.Id == _HER)
                        {
                            aRet = aHcp;
                            receiverFound = true;
                        }
                    }
                }
            }



            
           
            return aRet;
        }
    }
}
