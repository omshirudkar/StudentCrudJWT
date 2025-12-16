namespace StudentCrudJWT.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
       

       
        public int CreatedByUserId { get; set; }

       
        public User CreatedByUser { get; set; }
    }
}
