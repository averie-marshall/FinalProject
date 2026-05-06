using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    internal class Group
    {
        public string groupName;
        public string message;
        public DateTime goalDue;
        public int fundingGoal;
        public int moneyRaised;
        public Array links;

        //all constructor
        public Group(string groupName, string message, DateTime goalDue, int fundingGoal, int moneyRaised, Array links)
        {
            this.groupName = groupName;
            this.message = message;
            this.goalDue = goalDue;
            this.fundingGoal = fundingGoal;
            this.moneyRaised = moneyRaised;
            this.links = links;
        }
        
        //smaller constructor for testing rn
        public Group(string groupName, string message, int fundingGoal, int moneyRaised)
        {
            this.groupName = groupName;
            this.message = message;
            this.fundingGoal =fundingGoal;
            this.moneyRaised =moneyRaised;
        }

        public void setGoal(int fundingGoal)
        {
            this.fundingGoal = fundingGoal;
        }

        public void setMessage(string message)
        {
            this.message = message;
        }

        public int remainingGoal(int fundingGoal, int moneyRaised)
        {
            return fundingGoal - moneyRaised;
        }
    }
}
