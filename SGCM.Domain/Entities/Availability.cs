using System;
using System.Collections.Generic;
using System.Text;

namespace SGCM.Domain.Entities
{
    public class Availability
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
