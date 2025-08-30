using System;
using System.Collections.Generic;
using System.Text;

namespace ApInterfaces
{
    public interface ITelecom
    {
        string TelecomEMail { get; set; }
        string TelecomFax { get; set; }
        string TelecomMobile { get; set; }
        string TelecomStatusCode { get; set; }
        string TelecomTelephone { get; set; }
        string TelecomUseCode { get; set; }
        string TelecomUseCodesystem { get; set; }
        string TelecomUseCodesystemname { get; set; }
        string TelecomUseDisplayname { get; set; }
      //  DateTime TelecomValidFrom { get; }
      //  string TelecomValidFromString { get; set; }
      //  DateTime TelecomValidTo { get; }
      //  string TelecomValidToString { get; set; }
        string TelecomWebSite { get; set; }
    }


    public interface ITelecomRole
    {

        string TelEMail { get; set; }
        string TelFax { get; set; }
        string TelMobile { get; set; }
        string TelStatusCode { get; set; }
        string TelTelephone { get; set; }
        string TelUseCode { get; set; }
        string TelUseCodesystem { get; set; }
        string TelUseCodesystemname { get; set; }
        string TelUseDisplayname { get; set; }
     //   DateTime TelValidFrom { get; }
     //   string TelValidFromString { get; set; }
     //    DateTime TelValidTo { get; }
     //   string TelValidToString { get; set; }
        string TelWebSite { get; set; }

    }

  }
