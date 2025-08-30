namespace APConstants.DTO
{
    public class ApServiceGeneralResponseDTO
    {
        public long ResponseId { get; set; }
        public bool IsStatusOperationOK { get; set; }
        public string BusinessMessage { get; set; }
        public string ExceptionInfo { get; set; }
        public string InternalTechnicalDetails { get; set; }
    }
}
