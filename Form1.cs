using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Morabe_IT202WM_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Image Files (.jpg; *.jpeg; *.png; *.gif; *.bmp)|.jpg; .jpeg; *.png; *.gif; *.bmp|All files (.*)|*.*";
			openFileDialog.Title = "Select an Image File";

			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error loading image: " + ex.Message);
				}
			}
		}

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label39_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CultureInfo peso = CultureInfo.GetCultureInfo("en-PH");
			double bp_rate, bp_hours, bp_total, hi_rate, hi_hours, hi_total, oi_rate, oi_hours, oi_total, gross_income, total_deduction,
                   sss_loan, pagibig_loan, savings_deposit, savings_loan, salary_loan, other_loan;
            try
            {
                bp_rate = Convert.ToDouble(txtBPRate.Text);
				bp_hours = Convert.ToDouble(txtBPNoofHours.Text);
				hi_rate = Convert.ToDouble(txtHIRate.Text);
                hi_hours = Convert.ToDouble(txtHINoofHours.Text);
                oi_rate = Convert.ToDouble(txtOIRate.Text);
                oi_hours = Convert.ToDouble(txtOINoofHours.Text);
                sss_loan = Convert.ToDouble(txtSSSLoan.Text);
                pagibig_loan = Convert.ToDouble(txtPagibigLoan.Text);
                savings_deposit = Convert.ToDouble(txtFacultyDeposit.Text);
                savings_loan = Convert.ToDouble(txtFacultyLoan.Text);
                salary_loan = Convert.ToDouble(txtSalaryLoan.Text);
                other_loan = Convert.ToDouble(txtOtherLoan.Text);


				bp_total = bp_rate * bp_hours;
                hi_total = hi_rate * hi_hours;
                oi_total = oi_rate * oi_hours;
                gross_income = bp_total + hi_total + oi_total;

                txtBPIncome.Text = bp_total.ToString("C", peso);
				txtHIPay.Text = hi_total.ToString("C",peso);
				txtOITotal.Text = oi_total.ToString("C", peso);
                txtGrossIncome.Text = gross_income.ToString("C", peso);

                double sss_cont, ph_cont, pagibig_cont, tax, loan_deduction, net_income;
                sss_cont = gross_income * 0.03;
                ph_cont = gross_income * 0.01;
                pagibig_cont = gross_income * 0.01;
                tax = gross_income * 0.03;
                loan_deduction = sss_cont + ph_cont + pagibig_cont + tax;
                total_deduction = loan_deduction + sss_loan + pagibig_loan + savings_deposit + savings_loan + salary_loan + other_loan;
				net_income = gross_income - total_deduction;


				txtSSSCont.Text = sss_cont.ToString("C", peso);
                txtPhilhealthCont.Text = ph_cont.ToString("C", peso);
                txtPagibigCont.Text = pagibig_cont.ToString("C", peso);
                txtTax.Text = tax.ToString("C", peso);
                txtTotalDeduction.Text = total_deduction.ToString("C", peso);
                txtNetIncome.Text = net_income.ToString("C", peso);

			}
            catch (Exception)
            {
                MessageBox.Show("Please enter valid numeric values for rates and hours.");
                txtBPRate.Clear();
                txtBPNoofHours.Clear();
                txtBPIncome.Clear();
				txtHIRate.Clear();
                txtHINoofHours.Clear();
                txtHIRate.Clear();
                txtOIRate.Clear();
                txtOINoofHours.Clear();
                txtOITotal.Clear();
                txtSSSCont.Clear();
                txtPhilhealthCont.Clear();
                txtPagibigCont.Clear();
                txtTax.Clear();
                txtGrossIncome.Clear();
                txtNetIncome.Clear();
				txtSSSLoan.Text = "0.00";
                txtPagibigLoan.Text = "0.00";
                txtFacultyDeposit.Text = "0.00";
                txtFacultyLoan.Text = "0.00";
                txtSalaryLoan.Text = "0.00";
                txtOtherLoan.Text = "0.00";

			}
		}

        private void txtOITotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSSSLoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtEmpNum.Clear();
            txtFirstname.Clear();
            txtMiddlename.Clear();
            txtxSurname.Clear();
            txtCivilStatus.Clear();
            txtDesignation.Clear();
            txtDependents.Clear();
            txtEmpStatus.Clear();
            txtDepartment.Clear();
			txtBPRate.Clear();
			txtBPNoofHours.Clear();
			txtBPIncome.Clear();
			txtHIRate.Clear();
			txtHINoofHours.Clear();
			txtHIRate.Clear();
			txtOIRate.Clear();
			txtOINoofHours.Clear();
			txtOITotal.Clear();
			txtSSSCont.Clear();
			txtPhilhealthCont.Clear();
			txtPagibigCont.Clear();
			txtTax.Clear();
			txtGrossIncome.Clear();
			txtNetIncome.Clear();
			txtSSSLoan.Text = "0.00";
			txtPagibigLoan.Text = "0.00";
			txtFacultyDeposit.Text = "0.00";
			txtFacultyLoan.Text = "0.00";
			txtSalaryLoan.Text = "0.00";
			txtOtherLoan.Text = "0.00";
            txtEmpNum.Focus();
		}

        private void txtHIRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
			txtBPRate.Clear();
			txtBPNoofHours.Clear();
			txtBPIncome.Clear();
			txtHIRate.Clear();
			txtHINoofHours.Clear();
			txtHIRate.Clear();
			txtOIRate.Clear();
			txtOINoofHours.Clear();
			txtOITotal.Clear();
			txtSSSCont.Clear();
			txtPhilhealthCont.Clear();
			txtPagibigCont.Clear();
			txtTax.Clear();
			txtGrossIncome.Clear();
			txtNetIncome.Clear();
			txtSSSLoan.Text = "0.00";
			txtPagibigLoan.Text = "0.00";
			txtFacultyDeposit.Text = "0.00";
			txtFacultyLoan.Text = "0.00";
			txtSalaryLoan.Text = "0.00";
			txtOtherLoan.Text = "0.00";
		}

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Printing Payslip.... (Simulation)");
		}

        private void btnPreview_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Previewing Payslip.... (Simulation)");
		}

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
