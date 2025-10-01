using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class UserDTO
    {

        public int Id { get; set; }
        public string? FullName { get; set; }

        public string? Email { get; set; }
        public UserDTO(int id, string fullName, string email)
        {
            Id = id;
            FullName = fullName;
            Email = email;
        }




        public  User FromDTO(UserDTO x, string password = "")
        {
            return new User(
                x.Id, 
                x.FullName,
                x.Email,
                password
                );

        }

        public override string ToString()
        {
            return $"Id: {Id}, FullName: {FullName}, Email: {Email}";
        }


    }
}
