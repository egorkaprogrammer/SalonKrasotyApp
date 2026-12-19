using System;
using System.Collections.Generic;
using System.Text;

namespace SalonKrasotyApp.ModelLitera
{
    public class User
    {
        public int UserID { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public int RoleID { get; set; }
        public bool IsBlocked { get; set; }
        public int FailedAttempts { get; set; }
        public DateTime? LastLogin { get; set; }
        public virtual Role Role { get; set; }
    }
}