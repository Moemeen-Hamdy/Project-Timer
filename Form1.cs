using System;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {

        private UC_Timer PageTimer;
        private UC_Stopwatch PageStopwatch;


        public Form1()
        {
            InitializeComponent();
            PageTimer = new UC_Timer();
            PageStopwatch = new UC_Stopwatch();
     
        }
        private void ShowPage(UserControl Page)
        {
            pnlMain.Controls.Clear();
            Page.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(Page);
            Page.BringToFront();

        }

        private void btnStopwatch_Click(object sender, EventArgs e)
        {
            ShowPage(PageStopwatch);
        }

        private void btnTimer_Click(object sender, EventArgs e)
        {
            ShowPage(PageTimer);
        }

    }
}
