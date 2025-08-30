using System;
using System.Collections.Generic;
#if DEBUG
using System.Diagnostics;
#endif
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ApUtilsHelpers;
using static System.Net.Mime.MediaTypeNames;

namespace ApCommon
{
    public  static class Logger
    {
        private static NLog.ILogger _onternalLogger;


        #region DebugGuiEnabled
        private static bool _isDebugGuiEnabled = false;

        public static bool IsDebugGuiEnabled
        {
            get {
                return _isDebugGuiEnabled;
            }
        }
        #endregion

        #region DebugGuiEnabled
        private static bool _isDebugConnectionEnabled = false;

        public static bool IsDebugConnectionEnabled
        {
            get
            {
                return _isDebugConnectionEnabled;
            }
        }
        #endregion

        private static readonly bool _isDebugInstrumentsEnabled = false;
        private static readonly bool _isDebugInstrumentsSeparateLogFileEnabled = false;
        private static readonly string _debugInstrumentsSeparateLogFile = "_Eye_Instruments_{D}.log";
        private static readonly string _debugSqlQueries = "eye_SqlQueries_{D}.log";
        private static readonly string _debugConnection = "eye_Connection_{D}.log";

        [DllImport("Kernel32", EntryPoint = "GetCurrentThreadId", ExactSpelling = true)]
        public static extern Int32 GetCurrentWin32ThreadId();

        static Logger()
        {
           _onternalLogger = NLog.LogManager.GetCurrentClassLogger();

            if (ConfigHelper.IsTrue("LOGG_DEBUG_GUI"))
            {
                _isDebugGuiEnabled = true;
            }

            if (ConfigHelper.IsTrue("LOGG_DEBUG_CONNECTION"))
            {
                _isDebugConnectionEnabled = true;
            }

            var now = DateTime.Now;

            if (ConfigHelper.IsTrue("LOGG_REFRAKSJON"))
            {
                _isDebugInstrumentsEnabled = true;

                if (ConfigHelper.IsTrue("LOGG_REFRAKSJON_SEPARATE_LOG_FILE"))
                {
                    _isDebugInstrumentsSeparateLogFileEnabled = true;

                    

                    _debugInstrumentsSeparateLogFile = _debugInstrumentsSeparateLogFile.Replace("{D}", 
                                                         $"{now.Year}_{now.Month}_{now.Day}_{now.Hour}_{now.Minute}");
                }

            }

            _debugSqlQueries = _debugSqlQueries.Replace("{D}", $"{now.Year}_{now.Month}_{now.Day}");

            _debugConnection = _debugConnection.Replace("{D}", $"{now.Year}_{now.Month}_{now.Day}");
        }


        public static void LogInfo(object source, string message)
        {
            _onternalLogger.Info($"{GetSourceName(source)}: {message}");

#if DEBUG
            Debug.WriteLine($"{GetSourceName(source)}: {message}");
#endif
        }

        public static void LogInfo(string message)
        {
            _onternalLogger.Info(message);

#if DEBUG
            Debug.WriteLine(message);
#endif
        }

        public static void LogInfoWithThreadId(string message)
        {
            var managedThreadId = Thread.CurrentThread.ManagedThreadId.ToString();

            var nativeThreadId = GetCurrentWin32ThreadId().ToString();

            var isBackGround = Thread.CurrentThread.IsBackground.ToString();

            var isThreadPoolThread = Thread.CurrentThread.IsThreadPoolThread.ToString();

            var constructedMessage = $"ClrId={managedThreadId}, NtvId={nativeThreadId}, IsB='{isBackGround}', IsT = {isThreadPoolThread}, message='{message}'";

            _onternalLogger.Info(message);

#if DEBUG
            Debug.WriteLine(message);
#endif
        }

        public static void LogInfoEnabledByConfig(string configParameterName, string message)
        {
            if (ConfigHelper.IsTrue(configParameterName))
            {
                _onternalLogger.Info(message);
            }
        }

        public static void LogInstrument(string message)
        {
            if (_isDebugInstrumentsEnabled)
            {
                if (_isDebugInstrumentsSeparateLogFileEnabled)
                {
                    System.IO.File.AppendAllLines($"C:\\Temp\\{_debugInstrumentsSeparateLogFile}",
                                                    new string[1] { message});
                }
                else
                {
                    _onternalLogger.Info(message);
                }
            }
        }

        private static object _padlock_connection = new object();
        public static void LogConnection(string connInfo)
        {
            if (IsDebugConnectionEnabled)
            {
                lock (_padlock_connection)
                {
                    System.IO.File.AppendAllLines($"C:\\Temp\\{_debugConnection}",
                        new string[1] { connInfo });
                }
            }
        }

        public static void LogSqlQuery(string query)
        {

            System.IO.File.AppendAllLines($"C:\\Temp\\{_debugSqlQueries}",
                new string[1] { query });

        }

        public static void LogSqlQuery(string source, string query)
        {
            System.IO.File.AppendAllLines($"C:\\Temp\\{_debugSqlQueries}",
                new string[3] { $" ***** Source: {source} ****", query, String.Empty});

        }

        public static void LogInfo(object source, Exception ex)
        {
            var sourceName = GetSourceName(source);


            if (null != ex)
            {
                var exStr = ex.ToString();

                if (exStr.Contains("System.NullReferenceException") ||
                    exStr.Contains("Objektreferanse er ikke satt til en objektforekomst"))
                {
                    _onternalLogger.Error($"{sourceName}: {ex.DetailedException()}");
                }
                else
                {
                    _onternalLogger.Error($"{sourceName}: {exStr}");
                }

#if DEBUG
                Debug.WriteLine(ex.ToString());
#endif
            }
            else
            {
                _onternalLogger.Error($"{sourceName}: trying to log an exception that is NULL");
            }
        }

        public static void LogError(Exception ex)
        {
            if (null != ex)
            {
                var exStr = ex.ToString();

                if (exStr.Contains("System.NullReferenceException") ||
                    exStr.Contains("Objektreferanse er ikke satt til en objektforekomst"))
                {
                    _onternalLogger.Error(ex.DetailedException());
                }
                else
                {
                    _onternalLogger.Error(exStr);
                }

#if DEBUG
                Debug.WriteLine(ex.ToString());
#endif
            }
            else
            {
                _onternalLogger.Error($"trying to log an exception that is NULL");
            }
        }

        public static void LogError(Exception ex, string  message)
        {
            _onternalLogger.Error(ex, message);

#if DEBUG
            Debug.WriteLine(message);
#endif
        }

        public static void LogError(object source, Exception ex, string message)
        {
            var sourceName = GetSourceName(source);

            _onternalLogger.Error(ex, $"{sourceName}: {message}");

#if DEBUG
            Debug.WriteLine(message);
#endif
        }


        public static void LogError(string message)
        {
            _onternalLogger.Error(message);

#if DEBUG
            Debug.WriteLine(message);
#endif
        }

        public static void LogError(object source, string message)
        {
            _onternalLogger.Error($"{GetSourceName(source)}: {message}");

#if DEBUG
            Debug.WriteLine($"{GetSourceName(source)}: {message}");
#endif
        }

#if DEBUG
        public static NLog.ILogger CurrentLogger()
        {
            return _onternalLogger;
        }
#endif
        /// <summary>
        /// make sure there is a parameter "LOGG_DEBUG_GUI" and it equals "Yes"
        /// </summary>
        /// <param name="message"></param>
        public static void DebugInfoGui(string message)
        {
            if (_isDebugGuiEnabled)
            {
                _onternalLogger.Info(message);
            }

#if DEBUG
            Debug.WriteLine(message);
#endif
        }


        /// <summary>
        /// make sure there is a parameter "LOGG_DEBUG_GUI" and it equals "Yes"
        /// </summary>
        /// <param name="ex"></param>
        public static void DebugInfoGui(Exception ex)
        {
            if (null != ex)
            {
                DebugInfoGui(ex.ToString());

#if DEBUG
                Debug.WriteLine(ex.ToString());
#endif
            }
        }

        public static void DebugMessageWithThreadId(string message)
        {
            if (_isDebugGuiEnabled)
            {
                var managedThreadId = Thread.CurrentThread.ManagedThreadId.ToString();

                var nativeThreadId = GetCurrentWin32ThreadId().ToString();

                var isBackGround = Thread.CurrentThread.IsBackground.ToString();

                var isThreadPoolThread = Thread.CurrentThread.IsThreadPoolThread.ToString();

                //int workerThreads;
                //int completionPortThreads;
                //ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);

                //var constructedMessage = $"ClrId={managedThreadId}, NtvId={nativeThreadId},  message='{message}', IsB='{isBackGround}', IsT = {isThreadPoolThread}, workerThreads={workerThreads.ToString()}, completionPortThreads = {completionPortThreads.ToString()}";
                var constructedMessage = $"ClrId={managedThreadId}, NtvId={nativeThreadId}, IsB='{isBackGround}', IsT = {isThreadPoolThread},  message='{message}'";

                _onternalLogger.Info(constructedMessage);
            }
        }


        public static void DebugInfoThreadId()
        {
            if (_isDebugGuiEnabled)
            {
                LogThreadId();
            }
        }

        public static void LogThreadId()
        {
            var managedThreadId = Thread.CurrentThread.ManagedThreadId.ToString();

            var nativeThreadId = GetCurrentWin32ThreadId().ToString();

            var isBackGround = Thread.CurrentThread.IsBackground.ToString();

            var isThreadPoolThread = Thread.CurrentThread.IsThreadPoolThread.ToString();

            //int workerThreads;
            //int completionPortThreads;
            //ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);

            //var message = $"Managed thread id = {managedThreadId} , Native TheadId 1 = {nativeThreadId} ,  Thread Name = '{Thread.CurrentThread.Name}' , IsBackground = '{isBackGround}' , IsT = {isThreadPoolThread}, workerThreads={workerThreads.ToString()}, completionPortThreads = {completionPortThreads.ToString()},";
            var message = $"Managed thread id = {managedThreadId} , Native TheadId 1 = {nativeThreadId} ,  Thread Name = '{Thread.CurrentThread.Name}' , IsBackground = '{isBackGround}' , IsT = {isThreadPoolThread}";

            _onternalLogger.Info(message);

#if DEBUG
            Debug.WriteLine(message);
#endif
        }

        static string GetSourceName(object source)
        {
            string sourceName = string.Empty;

            if (null != source)
            {
                sourceName = source.GetType().Name;
            }

            return sourceName;
        }

        /// <summary>
        /// Check Sql Query for specific ORA messages and log the whole SQL query if any
        /// </summary>
        /// <param name="ex">Exception itself</param>
        /// <param name="sqlQuery">problematic SQL query</param>
        /// <returns>if specific ORA message(-es) has been found</returns>
        public static bool CheckAndLogSqlQuery(Exception ex, string sqlQuery)
        {
            bool result = false;

            if (null == ex || string.IsNullOrEmpty(sqlQuery))
            {
                return  false;
            }

            if (!string.IsNullOrEmpty(ex.Message))
            {
                if (ex.Message.Contains("ORA-01756"))
                {
                    ApCommon.Logger.LogError(sqlQuery);

                    result = true;
                }
            }

            return result;
        }
    }
}


