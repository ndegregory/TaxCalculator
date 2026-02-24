using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaxCalculator
{
    // This class implements a form that calculates the income tax owed based on predefined tax brackets
    // It takes user input for taxable income, applies the appropriate tax rates, and displays the final tax amount
    public partial class frmTaxCalculator : Form
    {
        public frmTaxCalculator()
        {
            InitializeComponent();
        }

        private decimal CalculateTax(decimal income)
        {
            decimal tax = 0; // Declare a varibale for the tax

            // Figure out the tax owed based on income brackets
            if (income <= 9225)
                tax = (income * .10m); // 10% tax for this bracket
            else if (income > 9225 && income <= 37450)
                tax = 922.5m + ((income - 9225) * .15m); // Base tax + 15% of extra income
            else if (income > 37450 && income <= 90750)
                tax = 5156.25m + ((income - 37450) * .25m); // Base tax + 25% of extra income
            else if (income > 90750 && income <= 189300)
                tax = 18481.25m + ((income - 90750) * .28m); // Base tax + 28% of extra income
            else if (income > 189300 && income <= 411500)
                tax = 46075.25m + ((income - 189300) * .33m); // Base tax + 33% of extra income
            else if (income > 411500 && income <= 413200)
                tax = 119401.25m + ((income - 411500) * .35m); // Base tax + 35% of extra income
            else if (income > 413200)
                tax = 119996.25m + ((income - 413200) * .396m); // Base tax + 39.6% of extra income

            return tax; // Return the calculated tax
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Get taxable income as a decimal
            decimal income = decimal.Parse(txtTaxableIncome.Text); // Convert input to decimal
            
            decimal tax = CalculateTax(income); // Calculate the tax by calling the CalculateTax method

            txtTaxOwed.Text = tax.ToString("N2"); // Print result with cents included
        }

        private void ClearTaxOwed(object sender, EventArgs e)
        {
            txtTaxOwed.Text = ""; // Set result to empty string
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
