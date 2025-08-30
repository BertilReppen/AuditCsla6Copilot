using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class PersonServiceStatusDto
    {
        public bool IsOk { get; set; }
        public string CurrentState { get; set; }
        public string Message { get; set; }
    }
}
