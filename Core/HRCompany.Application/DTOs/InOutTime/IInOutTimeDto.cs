namespace HRCompany.Application.DTOs.InOutTime
{
    public interface IInOutTimeDto
    {
        public long Id { get; set; }
        public int? IdPersonnel { get; set; }
        public DateTime? DateTime { get; set; }
        public bool Type { get; set; }
    }
}
