using System;
using System.Collections.Generic;
using System.Text;

namespace ApInterfaces
{
    public interface IOrganization
    {
        string AdressAdl { get; set; }
        string AdressCty { get; set; }
        string AdressDir { get; set; }
        string AdressHnr { get; set; }
        string AdressPob { get; set; }
        string AdressSal { get; set; }
        string AdressStr { get; set; }
        string AdressZipCode { get; set; }
        string AvdAssigning { get; set; }
        string AvdExtension { get; set; }
        string AvdRoot { get; set; }
        DateTime AvdValidTimeHigh { get; }
        string AvdValidTimeHighString { get; set; }
        DateTime AvdValidTimeLow { get; }
        string AvdValidTimeLowString { get; set; }
        string ClasscodeCode { get; set; }
        string ClasscodeDisplayname { get; set; }
        string CodeCode { get; set; }
        string CodeCodesys { get; set; }
        string CodeCodesysname { get; set; }
        string CodeCodesysver { get; set; }
        string CodeDisplayname { get; set; }
        string DeterminercodeCode { get; set; }
        string DeterminercodeDisplayname { get; set; }
        string EnhAssigning { get; set; }
        string EnhExtension { get; set; }
        string EnhRoot { get; set; }
        DateTime EnhValidTimeHigh { get; }
        string EnhValidTimeHighString { get; set; }
        DateTime EnhValidTimeLow { get; }
        string EnhValidTimeLowString { get; set; }
        long EntityId { get; }
        string ExternalIdAssigning { get; set; }
        string ExternalIdExtension { get; set; }
        string ExternalIdRoot { get; set; }
        DateTime ExternalIdValidTimeHigh { get; }
        string ExternalIdValidTimeHighString { get; set; }
        DateTime ExternalIdValidTimeLow { get; }
        string ExternalIdValidTimeLowString { get; set; }
        string LocAssigning { get; set; }
        string LocExtension { get; set; }
        string LocRoot { get; set; }
        DateTime LocValidTimeHigh { get; }
        string LocValidTimeHighString { get; set; }
        DateTime LocValidTimeLow { get; }
        string LocValidTimeLowString { get; set; }
        string NameMainOrg { get; set; }
        string NameOrg { get; set; }
        string StdindCode { get; set; }
        string StdindCodesys { get; set; }
        string StdindCodesysname { get; set; }
        string StdindCodesysver { get; set; }
        string StdindDisplayname { get; set; }
    }
}
