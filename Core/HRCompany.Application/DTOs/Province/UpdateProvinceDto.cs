namespace HRCompany.Application.DTOs.Province
{
    public class UpdateProvinceDto : IProvinceDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
