namespace Supercell.Magic.Servers.Core
{
    using System;
    using System.Diagnostics;
    using System.IO;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Titan.Debug;
    using Debugger = Supercell.Magic.Titan.Debug.Debugger;

    public static class Logging
    {
        public static bool SEND_LOGS = false;

        private static readonly object s_fileLock = new object();

        public static void Init()
        {
            Debugger.SetListener(new DebuggerListener());
        }

        [Conditional("DEBUG")]
        public static void Print(string message)
        {
            Debug.WriteLine("[DEBUG] " + message);
        }

        public static void Warning(string message)
        {
            Debug.WriteLine("[WARNING] " + message);
            ServiceLog("Warning", message);

            if (Logging.SEND_LOGS && ServerManager.IsInit() && ServerManager.GetServerCount(0) != 0)
            {
                ServerMessaging.Send(new ServerLogMessage
                {
                    LogType = 0,
                    Message = message
                }, ServerManager.GetSocket(0, 0));
            }

            Logging.WriteToFile(message);
        }

        public static void Error(string message)
        {
            Debug.WriteLine("[ERROR] " + message);
            ServiceLog("Error", message);

            if (Logging.SEND_LOGS && ServerManager.IsInit() && ServerManager.GetServerCount(0) != 0)
            {
                ServerMessaging.Send(new ServerLogMessage
                {
                    LogType = 1,
                    Message = message
                }, ServerManager.GetSocket(0, 0));
            }

            Logging.WriteToFile(message);
        }

        private static void WriteToFile(string message)
        {
            try
            {
                lock (Logging.s_fileLock)
                {
                    File.AppendAllText("logs.txt", message + "\n");
                }
            }
            catch (Exception exception)
            {
                Logging.PrintError("logs.txt: " + exception.Message + "\n" + message);
            }
        }

        internal static void ServiceLog(string severity, string message)
        {
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("MAGIC_LOG_DIR")))
                PrintError($"[{DateTime.UtcNow:HH:mm:ss} UTC] [{severity}] {message}");
        }

        private static void PrintError(string message)
        {
            try
            {
                Console.Error.WriteLine(message);
            }
            catch (Exception)
            {
            }
        }

        public static void Assert(bool condition, string assertionFailed)
        {
            if (!condition)
            {
                Logging.Error(assertionFailed);
            }
        }
    }

    public class DebuggerListener : IDebuggerListener
    {
        // The warning listener is process-wide.
        [ThreadStatic] public static Action<string> CalendarDiagnostic;

        public void HudPrint(string message)
        {
        }

        public void Print(string message)
        {
#if DEBUG
            Debug.WriteLine("[LOGIC] " + message);
#endif
        }

        public void Warning(string message)
        {
            if (CalendarDiagnostic != null)
            {
                CalendarDiagnostic(message);
                return;
            }
            Debug.WriteLine("[LOGIC] " + message);

            if (Logging.SEND_LOGS && ServerManager.IsInit() && ServerManager.GetServerCount(0) != 0)
            {
                ServerMessaging.Send(new GameLogMessage
                {
                    LogType = 0,
                    Message = message
                }, ServerManager.GetSocket(0, 0));
            }
        }

        public void Error(string message)
        {
            Debug.WriteLine("[LOGIC] " + message);

            if (Logging.SEND_LOGS && ServerManager.IsInit() && ServerManager.GetServerCount(0) != 0)
            {
                ServerMessaging.Send(new GameLogMessage
                {
                    LogType = 1,
                    Message = message
                }, ServerManager.GetSocket(0, 0));
            }
        }
    }
}