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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTaskName.Text) || cmbPriority.SelectedIndex == -1)
                {
                    MessageBox.Show("Please enter a task name and select a priority.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string taskEntry = string.Format("[{0}] {1}", cmbPriority.SelectedItem, txtTaskName.Text);
                lstTasks.Items.Add(taskEntry);

                txtTaskName.Clear();
                cmbPriority.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
    }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstTasks.Items.Clear();
        }
    }
}
