using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SleepyTime
{
    public partial class Form1 : Form
    {
        private int Hours, Minutes, Seconds;
        private TimeSpan remainingTime;

        private bool Dragging = false;

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public Form1()
        {
            InitializeComponent();

            btnAbort.Enabled = false;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtHr.Text, out int Hours) &&
                int.TryParse(txtMin.Text, out int Minutes) &&
                int.TryParse(txtSec.Text, out int Seconds))
            {
                txtHr.Enabled = false;
                txtMin.Enabled = false;
                txtSec.Enabled = false;

                btnStart.Enabled = false;
                btnAbort.Enabled = true;

                TimeSpan time = new TimeSpan(Hours, Minutes, Seconds);
                remainingTime = time;
                countDownTimer.Start();
            }
            else
            {
                MessageBox.Show("Please enter a valid time");
            }
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Would you like to stop the countdown?", "Stop Countdown", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                countDownTimer.Stop();

                txtHr.Text = "00";
                txtMin.Text = "00";
                txtSec.Text = "00";

                txtHr.Enabled = true;
                txtMin.Enabled = true;
                txtSec.Enabled = true;

                btnStart.Enabled = true;
                btnAbort.Enabled = false;
            }
            else if (dialogResult == DialogResult.No)
            {
                //lol
            }
        }

        private void label1_MouseDown(object sender, MouseEventArgs e)
        {
            Dragging = true;
        }

        private void label1_MouseMove(object sender, MouseEventArgs e)
        {
            if (Dragging)
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
                }
            }
        }

        private void label1_MouseUp(object sender, MouseEventArgs e)
        {
            Dragging = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Would you like to exit SleepyTime?", "Exit", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (dialogResult == DialogResult.No)
            {
                //lol
            }
        }

        private void countDownTimer_Tick(object sender, EventArgs e)
        {
            if (remainingTime.TotalSeconds > 0)
            {
                remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));

                txtHr.Text = remainingTime.Hours.ToString("00");
                txtMin.Text = remainingTime.Minutes.ToString("00");
                txtSec.Text = remainingTime.Seconds.ToString("00");
            }
            else
            {
                countDownTimer.Stop();
                System.Diagnostics.Process.Start("shutdown", "/s /t 0");
            }
        }
    }
}
