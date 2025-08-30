using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class ReceiverResponse
    {
        public long MessageApId { get; set; }
        public string ExternalMessageId { get; set; }
        public long ControlActIdNo { get; set; }
        public long DocumentApId { get; set; }
        public long TaskApId { get; set; }
        public long SenderApId { get; set; }
        public long ReceiverApId { get; set; }
        public long PatientRoleId { get; set; }
        public string InternalTechnicalMessage { get; set; }
        public string Errors { get; set; }
        public bool IsSuccess { get; set; }
        
    }
}
