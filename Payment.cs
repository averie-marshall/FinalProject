using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    internal class Payment
    {
        Payer payerDetails;
        Group groupDonatingTo;

        public int donationAmount;
        public long creditCard;
        public int CVC;
        public DateTime ExpDate;

        public Payment(Payer payerDetails, int donationAmount, long creditCard, int CVC, DateTime expDate)
        {
            this.payerDetails = payerDetails;
            this.donationAmount = donationAmount;
            this.creditCard = creditCard;
            this.CVC = CVC;
            this.ExpDate = expDate;
        }

        public bool chargeCard()
        {
            return true;
        }

        public bool testCard()
        {
            return true;
        }

        public int updateGoal(Group groupDonatingTo)
        {
            groupDonatingTo.moneyRaised += donationAmount;
            Console.WriteLine("{0} successfully donated", donationAmount);
            return groupDonatingTo.moneyRaised;
        }

    }
}
