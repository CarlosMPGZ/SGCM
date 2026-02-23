using System;
using System.Collections.Generic;
using System.Text;

namespace SGCM.Domain.Entities
{
    public class Doctor : User
    {
        public string Speciality { get; set; }
    }
}
