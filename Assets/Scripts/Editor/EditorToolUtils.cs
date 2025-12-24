using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace GameEditor
{
    public class EditorToolUtils
    {
        public static void RunBatchScript(string scriptPath, string arguments)
        {
            var psi = new ProcessStartInfo(scriptPath, arguments);
            psi.CreateNoWindow = true;
            psi.UseShellExecute = true;

            var process = new Process();
            process.StartInfo = psi;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.OutputDataReceived += (sender, args) =>
            {
                if (!string.IsNullOrEmpty(args.Data))
                {
                    Debug.Log("<Batch Output> " + args.Data);
                }
            };
            process.ErrorDataReceived += (sender, args) =>
            {
                if (!string.IsNullOrEmpty(args.Data))
                {
                    Debug.LogError("<Batch Error> " + args.Data);
                }
            };
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();
            process.Close();
        }

        public static void RunShellScript(string scriptPath, string arguments)
        {
            Process process = new Process();
            process.StartInfo.FileName = "/bin/bash";
            process.StartInfo.Arguments = $"-c \"{scriptPath} {arguments} 2>&1\""; // Redirect stderr to stdout
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.OutputDataReceived += (sender, args) =>
            {
                if (!string.IsNullOrEmpty(args.Data))
                {
                    Debug.Log("<Shell Output> " + args.Data);
                }
            };

            process.Start();
            process.BeginOutputReadLine();
            process.WaitForExit();
        }
    }
}