using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class SaveKonsultasjonDto
    {
        public Guid DtoId { get; set; }
        public bool IsStatusOperationOk { get; set; }
        public string BusinessMessage { get; set; }
        public string ExceptionInfo { get; set; }
        public string InternalTechnicalDetails { get; set; }
        public long KonsultasjonId { get; set; }
        public long NumberUpdatedHenvisnings { get; set; }
        public long NumberUpdatedEpikrises { get; set; }

        public SaveKonsultasjonDto()
        {
            DtoId = Guid.NewGuid();
            IsStatusOperationOk = false;
        }
    }
}
