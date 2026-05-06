using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace FinalProject
{
    abstract class user
    {
        public string username;
        public string password;
        public string email;
        public int phone;
        public string firstName;
        public string lastName;

        public user(string username, string password, string email, int phone, string firstName, string lastName)
        {
            this.username = username;
            this.password = password;
            this.email = email;
            this.phone = phone;
            this.firstName = firstName;
            this.lastName = lastName;

            passwordEncrypt();
        }

        private void passwordEncrypt()
        {
            //i had to look up how to encrypt this as mentioned in my project proposal
            this.password = EncryptString(this.password); 
        }

        //make a seperate function helper method
        public static string EncryptString(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder result = new StringBuilder();
                foreach (byte b in bytes)
                {
                    result.Append(b.ToString("x2"));
                }
                return result.ToString();
            }
        }

        public virtual string getRole()
        {
            return "User";
        }
    }

}
