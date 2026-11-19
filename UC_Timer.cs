using System;
using System.Windows.Forms;

namespace Timer
{
    public partial class UC_Timer : UserControl
    {
        public UC_Timer()
        {
            InitializeComponent();
        }

        byte Second;
        byte Minute;
        byte Hour;

        void PrintLabel()
        {
            lblSecond.Text = Second.ToString();
            lblMinute.Text = Minute.ToString();
            lblHour.Text = Hour.ToString();
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            Second = (byte)nupSecond.Value;
            Minute = (byte)nupMinute.Value;
            Hour = (byte)nupHour.Value;

            PrintLabel();

        }
               
        private void timer1_Tick(object sender, EventArgs e)
        {

            if (Second == 0)
            {
                if (Minute == 0)
                {
                    if (Hour > 0)
                    {
                        Minute = 60;
                        Hour--;
                    }
                }
                if (Minute > 0)
                {
                    Second = 60;
                    Minute--;
                }
            }
            Second--;
            PrintLabel();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (Second == 0 && Minute == 0 && Hour == 0)
            {
                MessageBox.Show("Enter Time", "Eror", MessageBoxButtons.OK);
                timer1.Stop();
            }
            else
            timer1.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
