using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;

namespace ValineOS.Setup.Services
{
    public sealed class CommandResult
    {
        public int ExitCode;
        public string Output = "";
        public string Error = "";
        public bool TimedOut;

        public bool Ok { get { return !TimedOut && ExitCode == 0; } }
        public string All { get { return (Output + Environment.NewLine + Error).Trim(); } }
    }

    public static class Cmd
    {
        public static Encoding ConsoleEncoding
        {
            get
            {
                try { return Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage); }
                catch { return Encoding.Default; }
            }
        }

        public static CommandResult Run(string file, string args, int timeoutMs)
        {
            CommandResult result = new CommandResult();
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = file;
                psi.Arguments = args;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = ConsoleEncoding;
                psi.StandardErrorEncoding = ConsoleEncoding;
                psi.EnvironmentVariables["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
                psi.EnvironmentVariables["NO_COLOR"] = "1";

                using (Process p = new Process())
                {
                    p.StartInfo = psi;
                    p.Start();
                    Task<string> outTask = p.StandardOutput.ReadToEndAsync();
                    Task<string> errTask = p.StandardError.ReadToEndAsync();
                    if (timeoutMs > 0)
                    {
                        if (!p.WaitForExit(timeoutMs))
                        {
                            result.TimedOut = true;
                            try { p.Kill(); } catch { }
                            p.WaitForExit(5000);
                        }
                    }
                    else
                    {
                        p.WaitForExit();
                    }
                    try { result.Output = outTask.Result; } catch { }
                    try { result.Error = errTask.Result; } catch { }
                    try { result.ExitCode = p.ExitCode; } catch { result.ExitCode = -1; }
                }
            }
            catch (Exception ex)
            {
                result.ExitCode = -1;
                result.Error = ex.Message;
            }
            return result;
        }

        public static CommandResult RunCmd(string command, int timeoutMs)
        {
            return Run("cmd.exe", "/d /s /c \"" + command + "\"", timeoutMs);
        }

        public static Process Start(string file, string args, Action<string> onOut, Action<string> onErr)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = file;
            psi.Arguments = args;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.RedirectStandardInput = true;
            psi.StandardOutputEncoding = ConsoleEncoding;
            psi.StandardErrorEncoding = ConsoleEncoding;
            psi.EnvironmentVariables["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
            psi.EnvironmentVariables["NO_COLOR"] = "1";

            Process p = new Process();
            p.StartInfo = psi;
            p.EnableRaisingEvents = true;
            if (onOut != null) p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) onOut(e.Data); };
            if (onErr != null) p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) onErr(e.Data); };
            p.Start();
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            return p;
        }
    }
}
