using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace ApUtilsHelpers
{
    public class ApTimer
    {
        #region AddTimer

        public static void AddTimer(string keyName, double interval, Action action)
        {
            if (!string.IsNullOrEmpty(keyName))
            {

                System.Timers.Timer timer;
                if (Timers.TryGetValue(keyName, out timer))
                {
                    // timer with key  exists

                    if (timer.Interval != interval)
                    {
                        timer.Interval = interval;
                    }
                }
                else
                {
                    timer = new System.Timers.Timer(interval);

                    timer.Elapsed += delegate (object sender, ElapsedEventArgs args)
                    {
                        if (null != action)
                        {
                            action();
                        }
                    };

                    timer.Interval = interval;
                    timer.AutoReset = true;
                    timer.Enabled = true;

                    GC.KeepAlive(timer);

                    timer.Start();

                    Timers.Add(keyName, timer);
                }

                if (!timer.Enabled)
                {
                    timer.Start();
                }
            }
        }

        #endregion

        #region StartTimer

        public static void StartTimer(string keyName, double interval, Action action)
        {
            System.Timers.Timer timer;
            if (Timers.TryGetValue(keyName, out timer))
            {
                if (timer.Interval != interval)
                {
                    timer.Interval = interval;
                }

                if (!timer.Enabled)
                {
                    timer.Start();
                }
            }
            else
            {
                AddTimer(keyName, interval, action);
            }
        }

        public static void StartTimer(string keyName, double interval)
        {
            System.Timers.Timer timer;
            if (Timers.TryGetValue(keyName, out timer))
            {
                if (timer.Interval != interval)
                {
                    timer.Interval = interval;
                }


                if (!timer.Enabled)
                {
                    timer.Start();
                }
            }
            else
            {
                throw new Exception($"Timer does not exist, key name = {keyName}");
            }
        }


        public static void StartTimer(string keyName)
        {
            System.Timers.Timer timer;
            if (Timers.TryGetValue(keyName, out timer))
            {
                if (!timer.Enabled)
                {
                    timer.Start();
                }
            }
            else
            {
                throw new Exception($"Timer does not exist, key name = {keyName}");
            }
        }

        #endregion


        #region StopTimer

        public static void StopTimer(string keyName)
        {
            System.Timers.Timer timer;
            if (Timers.TryGetValue(keyName, out timer))
            {
                // timer with key  exists


                timer.Stop();
            }
            else
            {
                // timer with key  does not exist
            }
        }

        #endregion

        #region RemoveTimer

        public static void RemoveTimer(string keyName)
        {
            System.Timers.Timer timer;
            if (Timers.TryGetValue(keyName, out timer))
            {
                // timer with key  exists

                if (timer.Enabled)
                {
                    timer.Stop();
                }

                Timers.Remove(keyName);
            }
            else
            {
                // timer with key  does not exist
            }
        }

        #endregion

        private static Dictionary<string, System.Timers.Timer> _timers;

        public static Dictionary<string, System.Timers.Timer> Timers
        {
            get
            {
                if (null == _timers)
                {
                    _timers = new Dictionary<string, Timer>();
                }

                return _timers;
            }
        }
    }
}
