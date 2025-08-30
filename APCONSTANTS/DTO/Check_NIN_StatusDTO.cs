using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class Check_NIN_StatusDTO
    {
        public long AperturaId { get; set; }
        public bool Status { get; set; }
        public string Message { get; set; }
    }
}
