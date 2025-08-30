using System;

namespace ApInterfaces
{
    public interface IPatientChild
    {

        long PatRoleId { get; }
        string AdressCty { get; }
        string AdressCtyCode { get; }
        string AdressSal { get; }
        string AdressStr { get; }
        string AdressZipCode { get; }
        DateTime Birthtime { get; }
        string BirthtimeString { get; }
        string FnrExtension { get; }
        string GendercodeCode { get; }
        string GendercodeDisplayname { get; }
        string NameFam { get; }
        string NameGiv { get; }
        string PasName { get; }
        string TelecomEMail { get; } 
        string TelecomFax { get; }
        string TelecomMobile { get; }
        string TelecomTelephone { get; }
    }
    public interface IPatientChild36
    {

        long PatRoleId { get; }
        string AdressCty { get; }
        string AdressCtyCode { get; }
        string AdressSal { get; }
        string AdressStr { get; }
        string AdressZipCode { get; }
        DateTime BirthtimeDateTime { get; }
        string Birthtime { get; }
        string GendercodeCode { get; }
        string GendercodeDisplayname { get; }
        string NameFam { get; }
        string NameGiv { get; }
        string PasName { get; }
        string TelecomEMail { get; }
        string TelecomFax { get; }
        string TelecomMobile { get; }
        string TelecomTelephone { get; }

        #region FHIR specific DSTU2
        string PatExternalIdExtension { get; }
        string FnrRoot { get; }
        string FnrExtension { get; }
        string DipsInternalSystem { get; }
        string DipsInternalValue { get; }
        string PatStatuscodeCode { get; }
        string AdressAdl { get;  }
        #endregion
    }

    public interface IPersonChild
    {
        string AdressCty { get; }
        string AdressCtyCode { get; }
        string AdressSal { get; }
        string AdressStr { get; }
        string AdressZipCode { get; }
        DateTime BirthtimeDateTime { get; }
        string Birthtime { get; }
        string FnrExtension { get; }
        string GendercodeCode { get; }
        string GendercodeDisplayname { get; }
        string NameFam { get; }
        string NameGiv { get; }
        string TelecomEMail { get; }
        string TelecomFax { get; }
        string TelecomMobile { get; }
        string TelecomTelephone { get; }
    
    
    }
}
