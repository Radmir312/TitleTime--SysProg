using System;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;

namespace ConsoleApp1
{
    internal class Program
    {
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool SetWindowText(IntPtr hwnd, string lpString);

        private static Process proc;

        static void Main(string[] args)
        {
            proc = new Process();
            proc.StartInfo.FileName = "notepad.exe";
            proc.Start();

            Thread.Sleep(1000);

            Thread updateThread = new Thread(UpdateWindowTitle);
            updateThread.Start();

        }
        static void UpdateWindowTitle()
        {
            while (true)
            {
            
                if (proc != null && !proc.HasExited && proc.MainWindowHandle != IntPtr.Zero)
                {
                    string currentTime = DateTime.Now.ToString("HH:mm:ss");
                    string newTitle = $"Блокнот - Текущее время: {currentTime}";

                    SetWindowText(proc.MainWindowHandle, newTitle);
                }
                Thread.Sleep(1000);
            }
        }
    }
}