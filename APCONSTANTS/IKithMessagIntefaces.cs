using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace IKithINterfaces
{


    //public class MessageActors
    //{
    //    string _currentOrgHer = string.Empty;
    //    string _currentOrgEnh = string.Empty;

    //    public MessageActors(string aCurrentOrgHer,string aCurrentOrgEnh )
    //    {
    //        _currentOrgHer = aCurrentOrgHer;
    //        _currentOrgEnh = aCurrentOrgEnh;

    //    }
    //    private IKithINterfaces.HCP _sender;
    //    private IKithINterfaces.HCP _receiver;
    //    private IKithINterfaces.HCP _receiver_original;
    //    private List<IKithINterfaces.HCP> _copyDestinations;

    //    public HCP Sender
    //    {
    //        get
    //        {
    //            return _sender;
    //        }

    //        set
    //        {
    //            _sender = value;
    //        }
    //    }

    //    public HCP Receiver
    //    {
    //        get
    //        {
    //            return _receiver;
    //        }

    //        set
    //        {
    //            _receiver = value;
    //        }
    //    }

    //    public List<HCP> CopyDestinations
    //    {
    //        get
    //        {
    //            return _copyDestinations;
    //        }

    //        set
    //        {
    //            _copyDestinations = value;
    //        }
    //    }

    //    public HCP Receiver_original
    //    {
    //        get
    //        {
    //            return _receiver_original;
    //        }

    //        set
    //        {
    //            _receiver_original = value;
    //        }
    //    }


    //    public void SetReceiver(string _ENH, string _HER)
    //    {
    //        _currentOrgHer = _HER;
    //        _currentOrgEnh = _ENH;

    //        bool receiverFound = false;


    //        if (Receiver != null && Receiver.Inst != null
    //             && Receiver.Inst != null && Receiver.Inst.Id != null)
    //        {
    //             receiverFound = IsReceiver(Receiver, _ENH, _HER);

    //            if (!receiverFound)  // Må sjekke om vi er kopimottaker
    //            {
    //                foreach (var aHcp in CopyDestinations)
    //                {
    //                     receiverFound = IsReceiver(Receiver, _ENH, _HER);            
    //                }
    //            }
    //        }
    //    }

    //    public bool IsReceiver(HCP aHcp, string _ENH, string _HER)
    //    {

    //        bool receiverFound = false;

    //        if (aHcp.Inst != null && aHcp.Inst.TypeId != null)
    //        {

    //            if (aHcp.Inst.TypeId.V == "ENH")
    //            {
    //                if (aHcp.Inst.Id == _ENH)
    //                {
    //                    receiverFound = true;
    //                    Receiver_original = Receiver;
    //                    Receiver = aHcp;
    //                }

    //            }


    //            if (aHcp.Inst.TypeId.V == "HER" && !receiverFound)
    //            {
    //                if (Receiver.Inst.Id == _HER)
    //                {
    //                    receiverFound = true;
    //                    Receiver_original = Receiver;
    //                    Receiver = aHcp;
    //                }
    //            }
    //        }

    //        return receiverFound;
    //    }










    public partial class HCP : IHCP
    {

        private HCProf hcProfField;

        private Inst instField;

        private CV medSpecialityField;

        private Address addressField;


        public HCProf HCProf
        {
            get
            {
                return this.hcProfField;
            }
            set
            {
                this.hcProfField = value;
            }
        }


        public Inst Inst
        {
            get
            {
                return this.instField;
            }
            set
            {
                this.instField = value;
            }
        }

        /// <remarks/>
        public CV MedSpeciality
        {
            get
            {
                return this.medSpecialityField;
            }
            set
            {
                this.medSpecialityField = value;
            }
        }

        /// <remarks/>
        public Address Address
        {
            get
            {
                return this.addressField;
            }
            set
            {
                this.addressField = value;
            }
        }


    }

    public partial class HCProf
    {

        private CS typeField;

        private CV positionField;

        private string nameField;

        private CV[] qualField;

        private string idField;

        private CS typeIdField;

        private AdditionalId[] additionalIdField;

        /// <remarks/>
        public CS Type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        public CV Position
        {
            get
            {
                return this.positionField;
            }
            set
            {
                this.positionField = value;
            }
        }

        /// <remarks/>
        public string Name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>

        public CV[] Qual
        {
            get
            {
                return this.qualField;
            }
            set
            {
                this.qualField = value;
            }
        }

        /// <remarks/>
        public string Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        public CS TypeId
        {
            get
            {
                return this.typeIdField;
            }
            set
            {
                this.typeIdField = value;
            }
        }

        /// <remarks/>

        public AdditionalId[] AdditionalId
        {
            get
            {
                return this.additionalIdField;
            }
            set
            {
                this.additionalIdField = value;
            }
        }
    }

    /// <remarks/>
    public partial class AdditionalId
    {

        private string idField;

        private CS typeField;

        /// <remarks/>
        public string Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        public CS Type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }


    public partial class Inst
    {

        private string nameField;

        private string idField;

        private CS typeIdField;

        private Dept[] deptField;

        private HCPerson[] hCPersonField;

        private AdditionalId[] additionalIdField;

        /// <remarks/>
        public string Name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        public string Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        public CS TypeId
        {
            get
            {
                return this.typeIdField;
            }
            set
            {
                this.typeIdField = value;
            }
        }

        /// <remarks/>

        public Dept[] Dept
        {
            get
            {
                return this.deptField;
            }
            set
            {
                this.deptField = value;
            }
        }

        /// <remarks/>

        public HCPerson[] HCPerson
        {
            get
            {
                return this.hCPersonField;
            }
            set
            {
                this.hCPersonField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AdditionalId")]
        public AdditionalId[] AdditionalId
        {
            get
            {
                return this.additionalIdField;
            }
            set
            {
                this.additionalIdField = value;
            }
        }
    }

    public partial class Dept
    {

        private CS typeField;

        private string nameField;

        private string idField;

        private CS typeIdField;

        private AdditionalId[] additionalIdField;

        /// <remarks/>
        public CS Type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        public string Name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        public string Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        public CS TypeId
        {
            get
            {
                return this.typeIdField;
            }
            set
            {
                this.typeIdField = value;
            }
        }

        /// <remarks/>

        public AdditionalId[] AdditionalId
        {
            get
            {
                return this.additionalIdField;
            }
            set
            {
                this.additionalIdField = value;
            }
        }
    }
    public partial class HCPerson
    {

        private string nameField;

        private string idField;

        private CS typeIdField;

        private AdditionalId[] additionalIdField;

        /// <remarks/>
        public string Name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        public string Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        public CS TypeId
        {
            get
            {
                return this.typeIdField;
            }
            set
            {
                this.typeIdField = value;
            }
        }

        /// <remarks/>

        public AdditionalId[] AdditionalId
        {
            get
            {
                return this.additionalIdField;
            }
            set
            {
                this.additionalIdField = value;
            }
        }
    }

    /// <remarks/>
    public partial class Address
    {

        private CS typeField;

        private string streetAdrField;

        private string postalCodeField;

        private string cityField;

        private CS countyField;

        private CS countryField;

        private CS cityDistrField;

        private URL[] teleAddressField;

        /// <remarks/>
        public CS Type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        public string StreetAdr
        {
            get
            {
                return this.streetAdrField;
            }
            set
            {
                this.streetAdrField = value;
            }
        }

        /// <remarks/>
        public string PostalCode
        {
            get
            {
                return this.postalCodeField;
            }
            set
            {
                this.postalCodeField = value;
            }
        }

        /// <remarks/>
        public string City
        {
            get
            {
                return this.cityField;
            }
            set
            {
                this.cityField = value;
            }
        }

        /// <remarks/>
        public CS County
        {
            get
            {
                return this.countyField;
            }
            set
            {
                this.countyField = value;
            }
        }

        /// <remarks/>
        public CS Country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }

        /// <remarks/>
        public CS CityDistr
        {
            get
            {
                return this.cityDistrField;
            }
            set
            {
                this.cityDistrField = value;
            }
        }

        /// <remarks/>

        public URL[] TeleAddress
        {
            get
            {
                return this.teleAddressField;
            }
            set
            {
                this.teleAddressField = value;
            }
        }
    }

    public partial class URL
    {

        private string vField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "anyURI")]
        public string V
        {
            get
            {
                return this.vField;
            }
            set
            {
                this.vField = value;
            }
        }
    }

    public partial class CS
    {

        private string vField;

        private string dnField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "token")]
        public string V
        {
            get
            {
                return this.vField;
            }
            set
            {
                this.vField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string DN
        {
            get
            {
                return this.dnField;
            }
            set
            {
                this.dnField = value;
            }
        }
    }



    public partial class CV
    {

        private string vField;

        private string sField;

        private string dnField;

        private string otField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "token")]
        public string V
        {
            get
            {
                return this.vField;
            }
            set
            {
                this.vField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "token")]
        public string S
        {
            get
            {
                return this.sField;
            }
            set
            {
                this.sField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string DN
        {
            get
            {
                return this.dnField;
            }
            set
            {
                this.dnField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string OT
        {
            get
            {
                return this.otField;
            }
            set
            {
                this.otField = value;
            }
        }
    }
}


//namespace IKithMessagIntefaces
//{
//    public interface IAdditionalId
//    {
//        string Id { get; set; }
//        ICS Type { get; set; }
//    }

//    public interface IHCP
//    {
//        IAddress Address { get; set; }
//        object Item { get; set; }
//        ICV MedSpeciality { get; set; }
//    }


//    public interface IURL
//    {
//        string V { get; set; }
//    }


//    public interface ICS
//    {
//        string DN { get; set; }
//        string V { get; set; }
//    }

//    public interface ICV
//    {
//        string DN { get; set; }
//        string OT { get; set; }
//        string S { get; set; }
//        string V { get; set; }
//    }


//    public interface IIdent
//    {
//        string Id { get; set; }
//        ICV TypeId { get; set; }
//    }


//    public interface IAddress
//    {
//        string City { get; set; }
//        ICS CityDistr { get; set; }
//        ICS Country { get; set; }
//        ICS County { get; set; }
//        string PostalCode { get; set; }
//        string StreetAdr { get; set; }
//        IURL[] TeleAddress { get; set; }
//        ICS Type { get; set; }
//    }

//    public interface IInst
//    {
//        IAdditionalId[] AdditionalId { get; set; }
//        IDept[] Dept { get; set; }
//        IHCPerson[] HCPerson { get; set; }
//        string Id { get; set; }
//        string Name { get; set; }
//        ICS TypeId { get; set; }
//    }

//    public interface IDept
//    {
//        IAdditionalId[] AdditionalId { get; set; }
//        string Id { get; set; }
//        string Name { get; set; }
//        ICS Type { get; set; }
//        ICS TypeId { get; set; }
//    }

//    public interface IHCPerson
//    {
//        IAdditionalId[] AdditionalId { get; set; }
//        string Id { get; set; }
//        string Name { get; set; }
//        ICS TypeId { get; set; }
//    }


//}
