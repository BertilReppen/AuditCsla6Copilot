using System;
using System.Collections.Generic;
using System.Text;

namespace ApInterfaces
{
    public interface IAdress
    {
        string AdressAdl { get;  }
        string AdressCnt { get;  }
        string AdressCntCode { get;  }
        string AdressCpa { get;  }
        string AdressCpaCode { get;  }
        string AdressCty { get;  }
        string AdressCtyCode { get;  }
        string AdressDir { get;  }
        string AdressHnr { get;  }
        string AdressPob { get;  }
        //string AdressPre { get;  }
        //string AdressPreCode { get;  }
        string AdressSal { get;  }
        string AdressSta { get;  }
        string AdressStaCode { get;  }
       // string AdressStatusCode { get;  }
        string AdressStr { get;  }
        //string AdressUseCode { get;  }
        //string AdressUseCodesystem { get;  }
        //string AdressUseCodesystemname { get;  }
        //string AdressUseDisplayname { get;  }
        //DateTime AdressValidFrom { get; }
        //string AdressValidFromString { get;  }
        //DateTime AdressValidTo { get; }
        //string AdressValidToString { get;  }
        string AdressZipCode { get;  }
    }
}
