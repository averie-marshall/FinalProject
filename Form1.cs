using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Security.Cryptography;

namespace FinalProject
{
    public partial class TrojanGiveback : Form
    {
        List<Group> groups = new List<Group>();
        Logger logger = new Logger();
        Payer loggedInUser = null;
        Group selected = null;
        public TrojanGiveback()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //dont let non user submit will validate in submit for login/create
            submitButton.Enabled = false;

            // int counter = 0;
            groups.Add(new Group("Track and Field", "Thank you!", 10000, 5000));
            groups.Add(new Group("Science Club", "Your donation is much appreciated!", 5000, 20));
            foreach (var group in groups)
            {
                groupNamesCombo.Items.Add(group.groupName);
            }

        }

        private void groupNamesCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = groupNamesCombo.SelectedIndex;
            selected = groups[index];

            groupMessageBox.Text = selected.message;
            lblGoalNum.Text = selected.fundingGoal.ToString();
            //converts to 0 so have to double it temp
            int progress = (int)(((double)selected.moneyRaised / selected.fundingGoal) * 100);
            donationGoalBar.Value = progress;

        }



        private void submitButton_Click(object sender, EventArgs e)
        {
            #region validEntering
            /*//check for da password input actually being in
            if (string.IsNullOrWhiteSpace(usernameText.Text) || string.IsNullOrWhiteSpace(passwordText.Text))
            {
                MessageBox.Show("Please enter a username and password");
                return;
            } dont need this anymore as authenticate login below :) */

            //credit card check
            if (string.IsNullOrWhiteSpace(CreditCardBox.Text) || string.IsNullOrWhiteSpace(cvcBox.Text)
                || string.IsNullOrWhiteSpace(expDateBox.Text))
            {
                MessageBox.Show("Please enter your credit card information");
                return;
            }

            //donation now
            if (string.IsNullOrWhiteSpace(donationAmtBox.Text))
            {
                MessageBox.Show("Please enter a valid donation amount");
                return;
            }

            //group selected?
            if(groupNamesCombo.SelectedIndex == -1)
            {
                MessageBox.Show("No Group Selected");
                return;
            }
            

            //first name and all the other random billing stuff
            if (string.IsNullOrWhiteSpace(firstNameText.Text) || string.IsNullOrWhiteSpace(lastNameBox.Text) ||
                string.IsNullOrWhiteSpace(emailBox.Text) || string.IsNullOrWhiteSpace(phoneBox.Text) ||
                string.IsNullOrWhiteSpace(billingAddBox.Text))
            {
                MessageBox.Show("You are missing personal information");
                return;
            }
            #endregion

            //da payer begins now
            Payer payer1 = new Payer(usernameText.Text,
                passwordText.Text,
                emailBox.Text, int.Parse(phoneBox.Text),
                firstNameText.Text, lastNameBox.Text, billingAddBox.Text);

            Payment Payment1 = new Payment(payer1, int.Parse(donationAmtBox.Text),
                long.Parse(CreditCardBox.Text), int.Parse(cvcBox.Text),
                DateTime.Parse(expDateBox.Text));

            testPayment tester = new testPayment(Payment1);
            if(tester.paymentTest(Payment1) == false)
            {
                MessageBox.Show("Invalid card information. Please check your information");
                return;
            }

            if (Payment1.chargeCard() == true)
            {
                Payment1.updateGoal(selected);

                logger.paymentNums += 1;

                int progress = (int)(((double)selected.moneyRaised / selected.fundingGoal) * 100);
                donationGoalBar.Value = progress;

                //clear all fields
                firstNameText.Text = "";
                lastNameBox.Text = "";
                emailBox.Text = "";
                phoneBox.Text = "";
                billingAddBox.Text = "";
                CreditCardBox.Text = "";
                cvcBox.Text = "";
                expDateBox.Text = "";


                MessageBox.Show("Payment Successful!");
                return;
            }
            else
            {
                MessageBox.Show("Payment failed");
            }
        }

        private void createAccButton_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(createPasswordText.Text) || string.IsNullOrWhiteSpace(createUserText.Text))
            {
                MessageBox.Show("You must enter in a new username/password");
                return;
            }
            foreach (var payer in logger.userPayers)
            {
                if (payer.username == createUserText.Text)
                {
                    MessageBox.Show("Username already exists. Please choose a different one");
                    return;
                }
            }          

            logger.userPayers.Add(new Payer(createUserText.Text, createPasswordText.Text));
            
            createPasswordText.Text = "";

            logger.paymentNums++;

            MessageBox.Show("Account created successfully. You are not logged in.");
           // submitButton.Enabled = true;
            }

        private void loginButton_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(usernameText.Text) || string.IsNullOrWhiteSpace(passwordText.Text))
            {
                MessageBox.Show("Enter both a username and Password please.");
                return;
            }

            //bool to check if people are doing this properly
            bool loginFound = false;

            foreach (var payer in logger.userPayers)
            {
                if (payer.username == usernameText.Text && payer.password == user.EncryptString(passwordText.Text))
                {
                    loginFound = true;
                    loggedInUser = payer;
                    //let people pay now mwhahaha
                    submitButton.Enabled = true;
                    break; //i dont like using breaks but im stumped
                }
            }

            if(loginFound)
            {
                MessageBox.Show("Login successful. Welcome back " + loggedInUser.getRole());

                //clear password but keep username
                passwordText.Text = "";
            }
            else
            {
                MessageBox.Show("Error logging in. Check username and password");
            }

        }

        #region thingsIAccidentallyClicked
        private void orgMessageButton_Click(object sender, EventArgs e)
        {

        }

        private void groupMessageLabel_Click(object sender, EventArgs e)
        {

        }

        private void donationAmtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void TitlePageName_Click(object sender, EventArgs e)
        {

        }

        private void passwordLabel_Click(object sender, EventArgs e)
        {

        }

        private void loginLabel_Click(object sender, EventArgs e)
        {

        }

        private void lblGoalNum_Click(object sender, EventArgs e)
        {

        }

        private void mkDonationLabel_Click(object sender, EventArgs e)
        {

        }
        private void groupMessageBox_TextChanged(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
