using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApUtilsHelpers
{
    public static class CodeExecutionTimer
    {
        public static Stopwatch GetAndStartTimer()
        {
            var timer = new Stopwatch();
            timer.Start();

            return timer;
        }

        public static string StopAndParseShotFormat(this Stopwatch timer)
        {
            timer.Stop();

            TimeSpan ts = timer.Elapsed;

            string elapsedTimeParsed = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                                               ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds);

            return elapsedTimeParsed;
        }

        public static string StopAndParseLongFormat(this Stopwatch timer)
        {
            timer.Stop();

            TimeSpan ts = timer.Elapsed;

            string elapsedTimeParsed = String.Format("{0:00} Hours: {1:00} Minutes: {2:00} Seconds: {3:00} Milliseconds",
                                               ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds);

            return elapsedTimeParsed;
        }

        public static CodeExecDto StopAndParseShotFormat_Detailed(this Stopwatch timer)
        {
            timer.Stop();

            TimeSpan ts = timer.Elapsed;

            string elapsedTimeParsed = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds);

            var output = new CodeExecDto();
            output.Elapsed = ts;
            output.HumanFriendlyElapsed = elapsedTimeParsed;

            return output;
        }

        public static CodeExecDto StopAndParseLongFormat_Detailed(this Stopwatch timer)
        {
            timer.Stop();

            TimeSpan ts = timer.Elapsed;

            string elapsedTimeParsed = String.Format("{0:00} Hours: {1:00} Minutes: {2:00} Seconds: {3:00} Milliseconds",
                ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds);

            var output = new CodeExecDto();
            output.Elapsed = ts;
            output.HumanFriendlyElapsed = elapsedTimeParsed;

            return output;
        }
    }


    public class CodeExecDto
    {
        public TimeSpan Elapsed { get; set; }
        public string HumanFriendlyElapsed { get; set; }
    }
    
}
