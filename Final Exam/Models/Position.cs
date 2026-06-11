using Final_Exam.Models.Base;

namespace Final_Exam.Models
{
    public class Position : BaseEntity
    {
        public string Name { get; set; }
        public List<Member> Members { get; set; }
    }
}
