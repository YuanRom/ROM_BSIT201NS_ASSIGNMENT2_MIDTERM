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
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() == childForm.GetType())
                {
                    openForm.Activate();
                    return;
                }
            }
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tsbtnPlanner_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DailyPlannerForm());
        }

        private void MDIProductivityDashboard_Load(object sender, EventArgs e)
        {

        }

        private void tsbtnNotes_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NotesForm());
        }

        private void tsbtnHabitTrack_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HabitTrackerForm());
        }

        private void tsbtnTimer_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FocusTimerForm());
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AboutForm());
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
