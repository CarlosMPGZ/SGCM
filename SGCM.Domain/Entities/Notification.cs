using System;
using System.Collections.Generic;
using System.Text;

namespace SGCM.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; }
    }
}
