using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class ReceiverIncomingMessageDto
    {
        public string PayloadXml { get; set; }
        public ReceiverSettings Settings { get; set; }
    }
}
