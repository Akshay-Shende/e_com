using Core.Enumerations;
using Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Entities.User
{
    public class User : Auditable
    {
        public string    FirstName    { get; set; }
        public string    LastName     { get; set; }
        public DateTime? DateOfBirth  { get; set; }
        public string    Email        { get; set; }
        public Gender?   Gender       { get; set; }
        public bool      IsEnabled    { get; set; }
        public long      PhoneNumber  { get; set; }
        public string    PasswordHash { get; set; }
        public string    PasswordSalt { get; set; }


    }
}
