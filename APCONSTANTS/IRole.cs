using System;
using System.Collections.Generic;
using System.Text;

namespace APBusinessObjectsFlat
{
    public interface IRole
    {
        long PlayEntityId { get; set; }
        long RoleId { get; }
        long ScopeEntityId { get; set; }
        string StatuscodeCode { get; set; }
        string StatuscodeDisplayname { get; set; }

        string ClasscodeCode { get; set; }
        string ClasscodeDisplayname { get; set; }

        string CodeCode { get; set; }
        string CodeCodesys { get; set; }
        string CodeCodesysname { get; set; }
        string CodeCodesysver { get; set; }
        string CodeDisplayname { get; set; }
        string CodeOrgtext { get; set; }
        string CodeTCode { get; set; }
        string CodeTCodesystem { get; set; }
        string CodeTCsver { get; set; }
        string CodeTDisplayname { get; set; }
        string CodeTSystemname { get; set; }

        string ExternalIdAssigning { get; set; }
        string ExternalIdExtension { get; set; }
        string ExternalIdRoot { get; set; }
        DateTime ExternalIdValidTimeHigh { get; }
        string ExternalIdValidTimeHighString { get; set; }
        DateTime ExternalIdValidTimeLow { get; }
        string ExternalIdValidTimeLowString { get; set; }

        bool IsDirty { get; }
        bool IsValid { get; }
    }
}
