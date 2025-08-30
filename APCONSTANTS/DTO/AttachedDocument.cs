using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    [Serializable]
    public class AttachedDocument
    {
        public string MimeType { get; set; }
        public byte[] BinaryContent { get; set; }
        public byte[] BinaryContentOriginal { get; set; }
        public string FileExtension { get; set; }
        public string FilePath { get; set; }
        public int Width { get; set; }  
        public int Height { get; set; } 
        public int WidthOriginal { get; set; }
        public int HeightOriginal { get; set; }

        public AttachedDocumentLocation LocationType { get; set; }
    }

    public enum AttachedDocumentLocation
    { 
        InFile,
        InMemory,
        InDatabase
    }
}
