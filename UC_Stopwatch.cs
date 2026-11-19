using System;
using System.Windows.Forms;

namespace Timer
{
    public partial class UC_Stopwatch : UserControl
    {
        public event EventHandler OnBackRequeted;
        public UC_Stopwatch()
        {
            InitializeComponent();

        }

        byte Second = 0;
        byte Minute = 0;
        byte Hour = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            Second++;
            if (Second == 60)
            {
                Second = 0;
                Minute++;
            }
            if (Minute == 60)
            {
                Minute = 0;
                Hour++;
            }

            lblSecond.Text = Second.ToString();
            lblMinute.Text = Minute.ToString();
            lblHour.Text = Hour.ToString();

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            Second = 0;
            Minute = 0;
            Hour = 0;

            lblSecond.Text = "0 ";
            lblMinute.Text = "0 ";
            lblHour.Text = "0 ";
        }
    }
}
