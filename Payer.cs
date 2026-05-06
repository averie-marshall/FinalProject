using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    internal class Payer : user
    {
        public string billAddress;

        Payment payDetails;

        public Payer(string username, string password, string email, int phone, string firstName, string lastName, string billAddress)
            :base(username, password, email, phone, firstName, lastName)
        {
            this.billAddress = billAddress;
        }

        //short constructor for logging in
        public Payer(string username, string password) : base (username, password, "", 0, "", "")
        { 
        
        }

        public void selectGroup()
        {

        }

        public void makePayment()
        {

        }

        public override string getRole()
        {
            return "Payer";
        }

        public bool updateProfile()
        {
            return false;
        }
    }
}
