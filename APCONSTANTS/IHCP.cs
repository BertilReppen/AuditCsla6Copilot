namespace IKithINterfaces
{
    public interface IHCP
    {
        Address Address { get; set; }
        HCProf HCProf { get; set; }
        Inst Inst { get; set; }
        CV MedSpeciality { get; set; }
    }
}