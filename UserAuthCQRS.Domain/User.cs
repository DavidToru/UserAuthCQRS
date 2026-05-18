using System;
using System.Collections.Generic;
using System.Text;

namespace UserAuthCQRS.Domain
{
    public  class User
    {
        public int Id { get; set; }
        public String FirstName { get; set; }
        public String LastName  { get; set; }
        public String Email { get; set; }
        public String Password { get; set; }

        public string Role { get; set; } = "User";

        public bool IsActive { get; set; } = true;

        public DateTime createdAT { get; set; } = DateTime.UtcNow;

    }
}
