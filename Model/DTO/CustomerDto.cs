namespace Odata_Implementation.Model.DTO
{
    public class CustomerDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public List<int> DepartmentIds { get; set; }
    }

    public class CustomerGridDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string DepartmentNames { get; set; }
        public List<int> DepartmentIds { get; set; }
    }
}
