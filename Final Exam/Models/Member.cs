using Final_Exam.Models.Base;

namespace Final_Exam.Models
{
    public class Member:BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Description { get; set; }
      
        public int PositionId { get; set; }
        public Position Position { get; set; }
        public string ImageUrl { get; set; }
    }
}
