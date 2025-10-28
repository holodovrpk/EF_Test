using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Test.Data
{
    public class Group
    {
        public int GroupId { get; set; }

        [Required]
        public string Name { get; set; } // Название группы

        [MaxLength (35)]
        public string Curator { get; set; }

        public ICollection<Student> Students { get; set; } // Коллекция студентов в группе

    }
}
