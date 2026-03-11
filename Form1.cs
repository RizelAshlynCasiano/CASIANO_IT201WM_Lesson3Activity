using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CASIANO_IT201WM_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            for (int i = 1; i <= 7; i++) 
            { 
                dgvCourses.Rows.Add(); 
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblYearLevel_Click(object sender, EventArgs e)
        {

        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboProgram.Items.Add("BS Information Technology");
            cboProgram.Items.Add("BS Computer Science");
            cboProgram.Items.Add("BS Computer Engineering");
            cboProgram.Items.Add("BS Electrical Engineering");
            cboProgram.Items.Add("BS Mechanical Engineering");
            cboProgram.Items.Add("BS Industrial Engineering");

            dgvCourses.Rows.Clear(); for (int i = 0; i < 7; i++)
            {
                dgvCourses.Rows.Add(); 
                dgvCourses.Rows[i].Cells["colRowNumber"].Value = i + 1;
            }
        }

        private void txtTotalMiscellaneousFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTotalMiscellaneousFee_Click(object sender, EventArgs e)
        {

        }

        private void txtCISCOLaboratoryFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtExamBookletFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblExamBookletFee_Click(object sender, EventArgs e)
        {

        }

        private void lblCISCOLaboratoryFee_Click(object sender, EventArgs e)
        {

        }

        private void txtComputerLaboratoryFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSAPFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSAPFee_Click(object sender, EventArgs e)
        {

        }

        private void lblComputerLaboratoryFee_Click(object sender, EventArgs e)
        {

        }

        private void txtTotalTuitionFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMiscellaneousFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTotalMiscellaneousFee_Click_1(object sender, EventArgs e)
        {

        }

        private void lblTotalTuitionFee_Click(object sender, EventArgs e)
        {

        }

        private void btnCOMPUTEFEES_Click(object sender, EventArgs e)
        {
            int totalLectureUnits = 0;
            int totalLabUnits = 0;

            int lec1 = int.TryParse(txtLectureUnits1.Text, out int l1) ? l1 : 0;
            int lab1 = int.TryParse(txtLaboratoryUnits1.Text, out int b1) ? b1 : 0;
            txtCreditUnits1.Text = (lec1 + lab1).ToString();
            totalLectureUnits += lec1;
            totalLabUnits += lab1;

            int lec2 = int.TryParse(txtLectureUnits2.Text, out int l2) ? l2 : 0;
            int lab2 = int.TryParse(txtLaboratoryUnits2.Text, out int b2) ? b2 : 0;
            txtCreditUnits2.Text = (lec2 + lab2).ToString();
            totalLectureUnits += lec2;
            totalLabUnits += lab2;

            int lec3 = int.TryParse(txtLectureUnits3.Text, out int l3) ? l3 : 0;
            int lab3 = int.TryParse(txtLaboratoryUnits3.Text, out int b3) ? b3 : 0;
            txtCreditUnits3.Text = (lec3 + lab3).ToString();
            totalLectureUnits += lec3;
            totalLabUnits += lab3;

            int lec4 = int.TryParse(txtLectureUnits4.Text, out int l4) ? l4 : 0;
            int lab4 = int.TryParse(txtLaboratoryUnits4.Text, out int b4) ? b4 : 0;
            txtCreditUnits4.Text = (lec4 + lab4).ToString();
            totalLectureUnits += lec4;
            totalLabUnits += lab4;

            int lec5 = int.TryParse(txtLectureUnits5.Text, out int l5) ? l5 : 0;
            int lab5 = int.TryParse(txtLaboratoryUnits5.Text, out int b5) ? b5 : 0;
            txtCreditUnits5.Text = (lec5 + lab5).ToString();
            totalLectureUnits += lec5;
            totalLabUnits += lab5;

            int lec6 = int.TryParse(txtLectureUnits6.Text, out int l6) ? l6 : 0;
            int lab6 = int.TryParse(txtLaboratoryUnits6.Text, out int b6) ? b6 : 0;
            txtCreditUnits6.Text = (lec6 + lab6).ToString();
            totalLectureUnits += lec6;
            totalLabUnits += lab6;

            int lec7 = int.TryParse(txtLectureUnits7.Text, out int l7) ? l7 : 0;
            int lab7 = int.TryParse(txtLaboratoryUnits7.Text, out int b7) ? b7 : 0;
            txtCreditUnits7.Text = (lec7 + lab7).ToString();
            totalLectureUnits += lec7;
            totalLabUnits += lab7;

            decimal tuitionFee = totalLectureUnits * 1500;
            decimal labFee = totalLabUnits * 2500;
            decimal ciscoFee = 4500;
            decimal examFee = 450;
            decimal sapFee = 2000;
            decimal miscFee = labFee + ciscoFee + examFee + sapFee;
            decimal totalFees = tuitionFee + miscFee;

            txtTotalCreditUnits.Text = (totalLectureUnits + totalLabUnits).ToString();
            txtTotalTuitionFee.Text = tuitionFee.ToString("N2");
            txtComputerLaboratoryFee.Text = labFee.ToString("N2");
            txtCISCOLaboratoryFee.Text = ciscoFee.ToString("N2");
            txtExamBookletFee.Text = examFee.ToString("N2");
            txtSAPFee.Text = sapFee.ToString("N2");
            txtTotalMiscellaneousFee.Text = miscFee.ToString("N2");
            txtTOTALTUITIONANDFEES.Text = totalFees.ToString("N2");

            decimal downpayment = 8000;
            decimal balance = totalFees - downpayment;
            decimal installment = balance / 3;

            txtDownpayment.Text = downpayment.ToString("N2");
            txtInstallmentCharge.Text = installment.ToString("N2");
            txt1stInstallment.Text = installment.ToString("N2");
            txt2ndInstallment.Text = installment.ToString("N2");
            txt3rdInstallment.Text = installment.ToString("N2");
            txtAMOUNTDUE.Text = installment.ToString("N2");
            txtGRANDTOTAL.Text = totalFees.ToString("N2");
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCLEARSTUDENTINFORMATION_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear(); 
            txtStudentNumber.Clear();

            cboProgram.Text = string.Empty;
            cboYearLevel.Text = string.Empty;
            cboScholar.Text = string.Empty;
            cboModule.Text = string.Empty;

            txtStudentName.Focus();
        }

        private void cboProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnCLEARSCHEDULEOFCOURSES_Click(object sender, EventArgs e)
        {
            txtCourseCode1.Clear(); txtCourseCode2.Clear(); txtCourseCode3.Clear(); txtCourseCode4.Clear(); txtCourseCode5.Clear(); txtCourseCode6.Clear(); txtCourseCode7.Clear();
            txtSection1.Clear(); txtSection2.Clear(); txtSection3.Clear(); txtSection4.Clear(); txtSection5.Clear(); txtSection6.Clear(); txtSection7.Clear();
            txtDescription1.Clear(); txtDescription2.Clear(); txtDescription3.Clear(); txtDescription4.Clear(); txtDescription5.Clear(); txtDescription6.Clear(); txtDescription7.Clear();
            txtLectureUnits1.Clear(); txtLectureUnits2.Clear(); txtLectureUnits3.Clear(); txtLectureUnits4.Clear(); txtLectureUnits5.Clear(); txtLectureUnits6.Clear(); txtLectureUnits7.Clear();
            txtLaboratoryUnits1.Clear(); txtLaboratoryUnits2.Clear(); txtLaboratoryUnits3.Clear(); txtLaboratoryUnits4.Clear(); txtLaboratoryUnits5.Clear(); txtLaboratoryUnits6.Clear(); txtLaboratoryUnits7.Clear();
            txtCreditUnits1.Clear(); txtCreditUnits2.Clear(); txtCreditUnits3.Clear(); txtCreditUnits4.Clear(); txtCreditUnits5.Clear(); txtCreditUnits6.Clear(); txtCreditUnits7.Clear();
            txtTime1.Clear(); txtTime2.Clear(); txtTime3.Clear(); txtTime4.Clear(); txtTime5.Clear(); txtTime6.Clear(); txtTime7.Clear();
            txtDay1.Clear(); txtDay2.Clear(); txtDay3.Clear(); txtDay4.Clear(); txtDay5.Clear(); txtDay6.Clear(); txtDay7.Clear();
            txtRoom1.Clear(); txtRoom2.Clear(); txtRoom3.Clear(); txtRoom4.Clear(); txtRoom5.Clear(); txtRoom6.Clear(); txtRoom7.Clear();

            txtTotalCreditUnits.Clear(); 

            txtTotalTuitionFee.Clear();
            txtTotalMiscellaneousFee.Clear();

            txtComputerLaboratoryFee.Clear(); 
            txtCISCOLaboratoryFee.Clear();
            txtSAPFee.Clear();
            txtExamBookletFee.Clear(); 
         
            txtTOTALTUITIONANDFEES.Clear();
            txtInstallmentCharge.Clear();
            txtDownpayment.Clear(); 
            txt1stInstallment.Clear(); 
            txt2ndInstallment.Clear(); 
            txt3rdInstallment.Clear();

            txtAMOUNTDUE.Clear();
            txtGRANDTOTAL.Clear(); 
            
            txtCourseCode1.Focus();
        }
    }
}
