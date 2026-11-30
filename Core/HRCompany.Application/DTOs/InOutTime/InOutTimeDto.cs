namespace HRCompany.Application.DTOs.InOutTime
{
    public class InOutTimeDto : IInOutTimeDto
    {
        public long Id { get; set; }
        public int? IdPersonnel { get; set; }
        public DateTime? DateTime { get; set; }
        public bool Type { get; set; }
        public string? Source { get; set; }
        public DateTime? WorkDate { get; set; }
        public string? PersonnelName { get; set; }
    }
}
