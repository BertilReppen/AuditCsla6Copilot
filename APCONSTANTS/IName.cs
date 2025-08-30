using System;
using System.Collections.Generic;
using System.Text;

namespace ApInterfaces
{
    public interface IName
    {
        string NameFam { get;  }
        string NameGiv { get;  }
        string NameGiv2 { get;  }
        string NamePfx { get;  }
        string NameSfx { get;  }
        string NameStatusCode { get;  }
        string NameUseCode { get;  }
        string NameUseCodesystem { get;  }
        string NameUseCodesystemname { get;  }
        string NameUseDisplayname { get;  }
        //DateTime NameValidFrom { get; }
        //string NameValidFromString { get;  }
        //DateTime NameValidTo { get; }
        //string NameValidToString { get;  }
    }
}
