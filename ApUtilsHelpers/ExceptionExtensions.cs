using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace ApUtilsHelpers
{
    public static class ExceptionExtensions
    {

        #region DetailedException
        public static string DetailedException(this Exception exception)
        {
            var detailedExeptionBuilder = new StringBuilder();

            if (null != exception)
            {
                detailedExeptionBuilder.AppendLine("standard error message:");
                detailedExeptionBuilder.AppendLine(exception.ToString());
                detailedExeptionBuilder.AppendLine("Detailed exception:");
            }

            while (exception != null)
            {
                detailedExeptionBuilder.AppendLine(exception.GetExceptionFootprints());

                detailedExeptionBuilder.AppendLine(exception.Message);
                detailedExeptionBuilder.AppendLine(exception.StackTrace);

                exception = exception.InnerException;
            }

            return detailedExeptionBuilder.ToString();
        }
        #endregion

        #region GetExceptionFootprints
        public static string GetExceptionFootprints(this Exception exception)
        {
            StackTrace stackTrace = new StackTrace(exception, true);
            StackFrame[] frames = stackTrace.GetFrames();

            if (ReferenceEquals(frames, null))
            {
                return string.Empty;
            }

            var traceStringBuilder = new StringBuilder();

            for (var i = 0; i < frames.Length; i++)
            {
                StackFrame frame = frames[i];

                if (frame.GetFileLineNumber() < 1)
                    continue;

                traceStringBuilder.Append($"File: {frame.GetFileName()}");
                traceStringBuilder.Append($"Method: {frame.GetMethod().Name}");
                traceStringBuilder.Append($"LineNumber: {frame.GetFileLineNumber()}");
                traceStringBuilder.AppendLine("================================");

                if (i == frames.Length - 1)
                    break;
            }

            string stackTraceFootprints = traceStringBuilder.ToString();

            if (string.IsNullOrWhiteSpace(stackTraceFootprints))
                return string.Empty;

            return stackTraceFootprints;
        }
        #endregion
    }
}
