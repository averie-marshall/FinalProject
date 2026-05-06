using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    internal class GroupFacilitator : user
    {
        bool isVerified;
        int groupID;
        int donorCount;

        public GroupFacilitator(string username, string password, string email, int phone,
            string firstName, string lastName, bool isVerified, int groupID, int donorCount)
           : base(username, password, email, phone, firstName, lastName)
        {
            this.isVerified = isVerified;
            this.groupID = groupID;
            this.donorCount = donorCount;
        }

        public void sendThanks()
        {

        }

        public void createGroup(int groupID)
        {

        }

        public void viewDonors(int donorCount)
        {

        }

        public override string getRole()
        {
            return "Group Facilitator";
        }
    }
}
