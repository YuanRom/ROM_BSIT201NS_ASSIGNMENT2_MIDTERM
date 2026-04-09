using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ROM_BSIT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class FocusTimerForm : Form
    {
        private int totalSeconds;
        public FocusTimerForm()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (totalSeconds > 0)
            {
                totalSeconds--;
                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;
                lblTimeDisplay.Text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
            else
            {
                timerFocus.Stop();
                MessageBox.Show("Time is up!");
            }
        }

        private void FocusTimerForm_Load(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMinutes.Text)) return;

                totalSeconds = int.Parse(txtMinutes.Text) * 60;
                timerFocus.Start();
            }
            catch
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerFocus.Stop();
        }

        private void txtMinutes_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
