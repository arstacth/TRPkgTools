using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TRpkgTools
{
    internal static class Program
    {
        [DllImport("kernel32.dll")]
        static extern bool AttachConsole(int dwProcessId);

        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        static extern IntPtr GetStdHandle(int nStdHandle);

        static void EnsureConsole()
        {
            IntPtr stdout = GetStdHandle(-11);
            if (stdout == IntPtr.Zero || stdout == new IntPtr(-1))
            {
                if (!AttachConsole(-1))
                    AllocConsole();
            }
            try
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
                Console.SetError(new StreamWriter(Console.OpenStandardError()) { AutoFlush = true });
            }
            catch
            {
            }
        }

        [STAThread]
        static int Main(string[] args)
        {
            if (args != null && args.Length >= 2)
            {
                try
                {
                    EnsureConsole();
                    if (args[0] == "--unpack")
                    {
                        Console.WriteLine(PkgJobs.Unpack(args[1], PkgJobs.ExeDir(), null));
                        return 0;
                    }
                    if (args[0] == "--repack")
                    {
                        Console.WriteLine(PkgJobs.Repack(args[1], PkgJobs.ExeDir(), null));
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(ex.Message);
                    return 1;
                }
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            return 0;
        }
    }
}
