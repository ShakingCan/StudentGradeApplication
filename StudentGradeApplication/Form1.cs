using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication
{
    public partial class frmStudentGradeProgram : Form
    {
        public frmStudentGradeProgram()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String name = nametb.Text;
            double filgrade = engtb.Text != "" ? double.Parse(engtb.Text) : 0;
            double mathgrade = mathtb.Text != "" ? double.Parse(mathtb.Text) : 0;
            double scigrade = sciencetb.Text != "" ? double.Parse(sciencetb.Text) : 0;
            double enggrade = engtb.Text != "" ? double.Parse(engtb.Text) : 0;
            double histgrade = historytb.Text != "" ? double.Parse(historytb.Text) : 0;

            double average = (filgrade + mathgrade + scigrade + enggrade + histgrade) / 5.00;

            if (average >= 75)
            {
                outputLabel.Visible = true;
                outputLabel.Text = "The student passed. \nThe general average of " + name + " is " + average;

            }
            else
            {
                outputLabel.Visible = true;
                outputLabel.Text = "The student failed. \nThe general average of " + name + " is " + average;
            }
        }

        private void outputLabel_Click(object sender, EventArgs e)
        {

        }

        private void filipinotb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}