using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class User
    {

        public int Id { get; set; }
        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string Password { get; set; }

        public Guid SecurityStamp { get; set; }


        public User()
        {
            
        }

        public User(int id, string fullName, string email, string password)
        {
            Id = id;
            FullName = fullName;
            Email = email;
            Password = password;
            SecurityStamp = Guid.NewGuid();
        }



        public UserDTO ToDTO( )
        {
            return new UserDTO(
            Id = this.Id,
            FullName =this. FullName,
            Email = this.Email
            );

        }

        public override string ToString()
        {
            return $"Id: {Id}, FullName: {FullName}, Email: {Email}, SecurityStamp: {SecurityStamp}";
        }

    }
}
