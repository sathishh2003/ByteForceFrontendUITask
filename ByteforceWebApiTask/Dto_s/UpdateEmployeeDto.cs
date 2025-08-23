namespace ByteforceWebApiTask.Dto_s
{
    public class UpdateEmployeeDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public bool IsActive { get; set; }
    }
}
