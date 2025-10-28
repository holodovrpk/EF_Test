using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Test.Data
{
    public class Student
    {
        public int StudentId { get; set; }
        [Required]
        public string Name { get; set; } // Имя студента
        public int Year { get; set; }
        [MaxLength (30)]
        public string Phone { get; set; }

        public int GroupId { get; set; } // Внешний ключ

        [ForeignKey("GroupId")]
        public Group Group { get; set; } // Навигационное свойство
    }
}
