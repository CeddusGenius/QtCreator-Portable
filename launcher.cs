using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

class Program
{
    static void Main(string[] args)
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string appExe = Path.Combine(baseDir, @"App\bin\qtcreator.exe");
        string dataDir = Path.Combine(baseDir, "Data");

        string settingsDir = Path.Combine(dataDir, "Settings");
        string roamingDir = Path.Combine(dataDir, "Roaming");
        string localDir = Path.Combine(dataDir, "Local");
        string tempDir = Path.Combine(dataDir, "Temp");

        Directory.CreateDirectory(settingsDir);
        Directory.CreateDirectory(roamingDir);
        Directory.CreateDirectory(localDir);
        Directory.CreateDirectory(tempDir);

        if (!File.Exists(appExe))
        {
            MessageBox.Show("Introuvable : " + appExe, "Qt Creator Portable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        string passedArgs = string.Format("-settingspath \"{0}\"", settingsDir);
        foreach (string arg in args)
        {
            passedArgs += string.Format(" \"{0}\"", arg);
        }

        ProcessStartInfo psi = new ProcessStartInfo(appExe, passedArgs);
        psi.WorkingDirectory = Path.GetDirectoryName(appExe);
        psi.UseShellExecute = false;

        psi.EnvironmentVariables["APPDATA"] = roamingDir;
        psi.EnvironmentVariables["LOCALAPPDATA"] = localDir;
        psi.EnvironmentVariables["XDG_CONFIG_HOME"] = roamingDir;
        psi.EnvironmentVariables["XDG_CACHE_HOME"] = localDir;
        psi.EnvironmentVariables["XDG_DATA_HOME"] = localDir;
        psi.EnvironmentVariables["TEMP"] = tempDir;
        psi.EnvironmentVariables["TMP"] = tempDir;

        Process.Start(psi);
    }
}
