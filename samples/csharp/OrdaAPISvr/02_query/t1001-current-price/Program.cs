using System;
using System.IO;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm(args));
    }

    internal static string FindSdkBin(string[] args)
    {
        if (args.Length == 1)
        {
            string path = Path.GetFullPath(args[0]);
            if (HasSdk(path))
                return path;
        }
        else if (args.Length == 0)
        {
            for (var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                 dir != null; dir = dir.Parent)
            {
                string path = Path.Combine(dir.FullName, "sdk", "bin");
                if (HasSdk(path))
                    return path;
            }
        }

        throw new InvalidOperationException("SDK bin 디렉터리를 찾을 수 없습니다. 실행 인자로 지정하세요.");
    }

    private static bool HasSdk(string path)
    {
        return File.Exists(Path.Combine(path, "OrdaAPISvr.dll")) &&
               File.Exists(Path.Combine(path, "OrdaAPI.dll")) &&
               File.Exists(Path.Combine(path, "sys", "system.ini"));
    }
}
