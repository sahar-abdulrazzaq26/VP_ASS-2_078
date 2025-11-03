using System;
using System.Windows.Forms;

namespace VP_ASS_2_078.Program4_SimpleCalculator
{
    public partial class LoginForm4 : Form
    {
        public LoginForm4()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "sahar" && txtPass.Text == "1234")
            {
                CalculatorForm calc = new CalculatorForm();
                calc.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!");
            }
        }
    }
}
