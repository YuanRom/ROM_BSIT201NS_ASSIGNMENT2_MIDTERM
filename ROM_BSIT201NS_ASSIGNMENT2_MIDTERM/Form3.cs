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
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtHabitName.Text))
            {
                lstHabits.Items.Add(txtHabitName.Text);
                txtHabitName.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a habit name.");
            }
        }

        private void btnMarkDone_Click(object sender, EventArgs e)
        {
            if (lstHabits.SelectedIndex != -1)
            {
                string completedHabit = lstHabits.SelectedItem.ToString() + " (Done!)";
                lstHabits.Items[lstHabits.SelectedIndex] = completedHabit;
            }
        }

        private void lstHabits_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtHabitName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
