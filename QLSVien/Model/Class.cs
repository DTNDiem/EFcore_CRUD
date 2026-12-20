using System.Collections.Generic;

namespace QLSVien.model
{
    public class Class
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<Student> Students { get; set; } = new List<Student>();
    }
}