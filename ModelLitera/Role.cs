using System;
using System.Collections.Generic;
using System.Text;

namespace SalonKrasotyApp.ModelLitera
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}