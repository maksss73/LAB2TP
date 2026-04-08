using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace lab2.Models
{
    public class Student
    {
        [DisplayName("Номер зачётной книжки")]
        public int StudentId { get; set; }

        [DisplayName("Фамилия")]
        public string LastName { get; set; }

        [DisplayName("Имя")]
        public string FirstName { get; set; }

        [DisplayName("Дата рождения")]
        public DateTime BirthDate { get; set; }

        [DisplayName("Телефон")]
        [DataType(DataType.PhoneNumber)]       
        public string Phone { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }

        [DisplayName("Группа")]
        public string Group { get; set; }

        [DisplayName("Средний балл")]
        public decimal AverageGrade { get; set; }

        [DisplayName("Форма обучения")]
        public string EducationForm { get; set; }
    }
}