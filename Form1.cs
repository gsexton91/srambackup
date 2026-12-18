using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Linq;
using System.Threading;


namespace SRAMBackup
{
    partial class Form1 : Form
    {
        private Button button1 = new Button();

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());


        }

        public Form1()
        {
            button1.Location = new Point(10, 10);
            button1.TabIndex = 0;
            button1.Text = "Backup SRAM";
            button1.AutoSize = true;
            button1.Click += new EventHandler(button1_Click);

            this.DoubleClick += new EventHandler(Form1_DoubleClick);
            this.Controls.Add(button1);
        }



        // Get a handle to an application window.
        [DllImport("USER32.DLL", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName,
            string lpWindowName);

        // Activate an application window.
        [DllImport("USER32.DLL")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

       // [DllImport("USER32.DLL")]
        //public static extern bool WaitForInputIdle();

        // Send a series of key presses to the BOP application.
        public void CNCBackup(string dateFolder)
        {
            Thread.Sleep(5000);
            SendKeys.SendWait("{F11}");
            Thread.Sleep(500);
            SendKeys.SendWait("{F1}");
            Thread.Sleep(500);
            SendKeys.SendWait("{F11}");
            Thread.Sleep(500);
            SendKeys.SendWait("{F4}");
            Thread.Sleep(500);
            SendKeys.SendWait("{F4}");
            Thread.Sleep(500);
            //Save OFFSET
            SendKeys.SendWait("{F3}");
            Thread.Sleep(1000);
            SendKeys.SendWait(dateFolder + "OFFSET");
            Thread.Sleep(1000);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(7000);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            //Save MACRO variables
            SendKeys.SendWait("{F3}");
            Thread.Sleep(1000);
            SendKeys.SendWait(dateFolder + "MACRO");
            Thread.Sleep(1000);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(7000);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            //Save PARAMETER
            SendKeys.SendWait("{F3}");
            Thread.Sleep(1000);
            SendKeys.SendWait(dateFolder + "PARAMETER");
            Thread.Sleep(1000);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(15000);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            //Save PITCH ERROR
            SendKeys.SendWait("{F3}");
            Thread.Sleep(1000);
            SendKeys.SendWait(dateFolder + "PITCH");
            Thread.Sleep(1000);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{DOWN}");
            Thread.Sleep(500);
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(7000);
            SendKeys.SendWait("{ENTER}");
        }
        private bool BOPStatus()
        {                                
            int j = 3;
            for (int i = 0; i < 3; i++)
            {
                Process p = Process.GetProcessesByName("WinBOP32").FirstOrDefault();
                if (p == null)
                {
                    j--;
                    try 
                    { 
                    Process.Start("C:\\Program Files\\Basic Operation Package 1\\WinBOP32.exe");
                    Thread.Sleep(1000);
                    SendKeys.SendWait("{ENTER}");
                    Thread.Sleep(5000);
                    Debug.WriteLine("Against the wind {0}", i);
                    Console.WriteLine("Against the wind {0}", i);
                    }
                    catch (Exception e)
                    {
                    Debug.WriteLine("Error {0}", e);
                    Console.WriteLine("Error {0}", e);
                        j = 0;
                        break;                       
                    }
                }
                else
                    break;
            }
            if (j == 0)
                return false;
            else
                return true;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool status = BOPStatus();
            //Process p = Process.GetProcessesByName("WinBOP32").FirstOrDefault();
            if (status==true)
            {
                Process p = Process.GetProcessesByName("WinBOP32").FirstOrDefault();
                IntPtr h = p.MainWindowHandle;                
                
                
                DateTime localDate = DateTime.Now;
                //("MM-dd-yyyy_hh-mm-ss-tt")
                string dateFolder = String.Format("C:\\CNCBackup\\{0}\\", localDate.ToString("MM-dd-yyyy_hh-mm-ss-tt"));
                System.IO.Directory.CreateDirectory(dateFolder);

                Thread.Sleep(500);
                //p.WaitForInputIdle(10000);
        
                SetForegroundWindow(h);
                CNCBackup(dateFolder);
            }

            // Get a handle to the BOP application. The window class
            // and window name were obtained using the Spy++ tool. 
            
        else
            {                
                Debug.WriteLine("Could not start BOP");
                Console.WriteLine("Could not start BOP");
            }            
        }   

           // IntPtr BOPHandle = FindWindow("CalcFrame", "Calculator");

            // Verify that Calculator is a running process.
         //   if (calculatorHandle == IntPtr.Zero)
         //   {
          //      MessageBox.Show("Calculator is not running.");
          //      return;
         //   }

            // Make Calculator the foreground application and send it 
            // a set of calculations.
        //    SetForegroundWindow(calculatorHandle);
        //    SendKeys.SendWait("111");
        //    SendKeys.SendWait("*");
        //    SendKeys.SendWait("11");
         //   SendKeys.SendWait("=");
        
        

        // Send a key to the button when the user double-clicks anywhere 
        // on the form.
        private void Form1_DoubleClick(object sender, EventArgs e)
        {
            // Send the enter key to the button, which raises the click 
            // event for the button. This works because the tab stop of 
            // the button is 0.
            SendKeys.Send("{ENTER}");
        }
    }
}