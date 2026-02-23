using System;
using System.Collections.Generic;
using System.Text;
using SGCM.Domain.Enums;

namespace SGCM.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime Date { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
