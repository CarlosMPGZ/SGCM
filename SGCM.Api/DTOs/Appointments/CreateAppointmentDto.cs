using System;
using System.Collections.Generic;
using System.Text;

namespace SGCM.Api.DTOs.Appointments
{
    public class CreateAppointmentDto
    {
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public DateTime Date { get; set; }
    }
}