namespace StudentCrudJWT.DTOs
{
    public class StudentResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string CreatedByUserName { get; set; } = string.Empty; 
      
    }
}