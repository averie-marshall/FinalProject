using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    internal class testPayment
    {

        Payment payment; 

        public testPayment(Payment payment)
        {
            this.payment = payment;
        }

        public bool paymentTest(Payment payment)
        {
            //this.payment = payment;
            bool isValid = true;

            //google says credit cards are either 15 or 16 digits
            if (payment.creditCard.ToString().Length != 15 && payment.creditCard.ToString().Length != 16)
            {
                isValid = false;
            }
            if (payment.CVC.ToString().Length != 3)
            {
                isValid = false;
            }

            return isValid;
        }
    }
}
