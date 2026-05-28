using laborator11;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laborator11
{

    public partial class Form1 : Form
    {
        private IntPtr hSemaphore;

        private const int MAX_WINDOWS = 6;
        private const string SEMAPHORE_NAME = "WindowSemaphore";

        private const uint SYNCHRONIZE = 0x00100000; //drept de acces necesar pentru WaitForSingleObject
        //pentru a astepta/ folosi semaforul
        private const uint SEMAPHORE_MODIFY_STATE = 0x0002; //drept de acces necesar pentru ReleaseSemaphore
        //pentru a elibera/ modifica starea semaforului

        public Form1()
        {
            InitializeComponent();
            InitializeSemaphore();
        }

        private void InitializeSemaphore()
        {
            hSemaphore = WinApiClass.OpenSemaphore(
                SYNCHRONIZE | SEMAPHORE_MODIFY_STATE,
                false,
                SEMAPHORE_NAME
            );

            if (hSemaphore == IntPtr.Zero)
            {
                WinApiClass.SECURITY_ATTRIBUTES secAttr = new WinApiClass.SECURITY_ATTRIBUTES(); 

                secAttr.nLength = Marshal.SizeOf(typeof(WinApiClass.SECURITY_ATTRIBUTES));
                secAttr.lpSecurityDescriptor = IntPtr.Zero;
                secAttr.bInheritHandle = 0;

                hSemaphore = WinApiClass.CreateSemaphore(
                    ref secAttr,
                    MAX_WINDOWS,
                    MAX_WINDOWS,
                    SEMAPHORE_NAME
                );
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            uint rezultat = WinApiClass.WaitForSingleObject(hSemaphore, 0);

            if (rezultat == WinApiClass.WAIT_OBJECT_0)
            {
                Form fereastra = new Form();

                fereastra.Text = "Fereastră copil";
                fereastra.Width = 350;
                fereastra.Height = 200;
                fereastra.StartPosition = FormStartPosition.CenterScreen;

                Label label = new Label();
                label.Text = "Această fereastră ocupă o resursă din semafor.";
                label.AutoSize = true;
                label.Left = 30;
                label.Top = 50;

                fereastra.Controls.Add(label);

                fereastra.FormClosed += (s, args) =>
                {
                    WinApiClass.ReleaseSemaphore(hSemaphore, 1, IntPtr.Zero);//eliberăm o resursă în semafor când fereastra este închisă
                };

                fereastra.Show();
            }
            else if (rezultat == WinApiClass.WAIT_TIMEOUT)
            {
                MessageBox.Show("Nu mai sunt resurse disponibile. Pot fi deschise maxim 6 ferestre.");
            }
        }
    }
}