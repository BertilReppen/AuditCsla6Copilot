using System;
using System.Collections.Generic;

using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using ApUtilsHelpers;

namespace ApConnection
{
    public static class AperturaDbPool
    {
        #region CreateConnection
        private static IDbConnection CreateConnectionByFactory()
        {
            var _connection = dbFactory.CreateConnection();

            _connection.ConnectionString = _connectionString;

            return _connection;
        }
        #endregion

        #region  GetConnectionT

        /// <summary>
        /// Get Connection
        /// </summary>
        /// <param name="T"></param>
        /// <param name="connIdentifier"></param>
        /// <param name="closeImmediately"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static IDbConnection GetConnection(Type T, out int connIdentifier, bool closeImmediately)
        {

            if (T != null && T != _latestConnectionType)
            {
                lock (PadLocks_Connection_Type)
                {
                    if (T != null && T != _latestConnectionType)
                    {
                        _latestConnectionType = T;
                    }
                }
            }

            bool IsFreeConnectionFound = false;
            IDbConnection conn = null;
            int currentIndex = 0;

            var possibleInitialValue = 0;
            bool possibleConnectionHasBeenFound = false;


            List<int> openedConnWithHitsExceeded = new List<int>();
            int totalOpenedConnections = 0;


#if DEBUG
            ApCommon.Logger.LogConnection($"ApDbPool: GetConnection starting ...");

            Dump();


            var timer_Total = CodeExecutionTimer.GetAndStartTimer();
#endif
            //1. try to get first OPENED connnection with hits less the Max Hits const
            for (int i = 0; i < POOL_SIZE; i++)
            {
                if (Connections[i] != null && Connections[i].State == ConnectionState.Open)
                {
                    totalOpenedConnections++;

                    if (Dates[i] != DateTime.MinValue && (DateTime.Now - Dates[i]).TotalMinutes < MAX_IDLE_TIME
                                                      //&& Locks[i] == 0
                                                      && Counters[i] == 0)

                    {
                        if (TotalCount[i] < MAX_HITS_PER_CONNECTION)
                        {
#if DEBUG
                            ApCommon.Logger.LogConnection(
                              $"GetConnection: totalOpenedConnections = {totalOpenedConnections}, openedConnWithHitsExceeded = {openedConnWithHitsExceeded.Count} ");
                            ApCommon.Logger.LogConnection(
                              $"Pool_branch 1: possibleInitialValue has been found = [{i}] , Counters[{i}] = {Counters[i]}, Locks = {Locks[i]}, TotalCount[{i}] = {TotalCount[i]} ");
#endif


                            possibleInitialValue = i;
                            possibleConnectionHasBeenFound = true;
                            break;
                        }
                        else
                        {
                            openedConnWithHitsExceeded.Add(i);
                        }
                    }
                }
            }

#if DEBUG
            ApCommon.Logger.LogConnection(
              $"GetConnection: totalOpenedConnections = {totalOpenedConnections}, openedConnWithHitsExceeded = {openedConnWithHitsExceeded.Count} ");
#endif

            if (openedConnWithHitsExceeded.Count > 0)
            {
                foreach (var connMaxHitId in openedConnWithHitsExceeded)
                {
                    ExecuteCloseConnection(connMaxHitId);
                }
            }


            if (!possibleConnectionHasBeenFound)
            {
                //2. either NO opened connection or all of them exceeded Max Hit per connection limit
                if (totalOpenedConnections > 0)
                {
#if DEBUG
                    ApCommon.Logger.LogConnection($"Pool_branch 2.0, ");
#endif

                    // we will open new connection next to latest opened one
                    if (totalOpenedConnections + 1 <= POOL_SIZE)
                    {
                        possibleConnectionHasBeenFound = true;
                        possibleInitialValue = totalOpenedConnections;

#if DEBUG
                        ApCommon.Logger.LogConnection(
                          $"Pool_branch 2.1, , Counters[{possibleInitialValue}] = {Counters[possibleInitialValue]}, Locks = {Locks[possibleInitialValue]}, TotalCount[{possibleInitialValue}] = {TotalCount[possibleInitialValue]}");
#endif

                    }
                    else if (totalOpenedConnections == openedConnWithHitsExceeded.Count)
                    {
                        if (totalOpenedConnections == POOL_SIZE)
                        {
#if DEBUG
                            ApCommon.Logger.LogConnection($"Pool_branch 2.2: Releasing connections");
#endif

                            ////all opened connections are exceeded max hit
                            //// try to release them
                            //foreach (var connMaxHitId in openedConnWithHitsExceeded)
                            //{
                            //  ExecuteCloseConnection(connMaxHitId);
                            //}
                        }
                        else
                        {
#if DEBUG
                            ApCommon.Logger.LogConnection($"Pool_branch 2.2.1: Empty Pool_branch");
#endif
                        }
                    }
                }
                else
                {
                    //there is no opened connections at all, get first array index as possible one
                    possibleConnectionHasBeenFound = true;
                    possibleInitialValue = 0;

#if DEBUG
                    ApCommon.Logger.LogConnection(
                      $"Pool_branch 2.3: possibleInitialValue has been found = [{possibleInitialValue}]");
#endif
                }
            }

            if (!possibleConnectionHasBeenFound)
            {
                //3. try to get first OPENED connnection
                for (int i = 0; i < POOL_SIZE; i++)
                {
                    if (Dates[i] != DateTime.MinValue && (DateTime.Now - Dates[i]).TotalMinutes < MAX_IDLE_TIME
                                                      && Connections[i] != null
                                                      //&& Locks[i] == 0
                                                      && Counters[i] == 0
                                                      && Connections[i].State == ConnectionState.Open)
                    {
                        possibleInitialValue = i;
                        possibleConnectionHasBeenFound = true;

#if DEBUG
                        ApCommon.Logger.LogConnection(
                          $"Pool_branch 3.0  , Counters[{possibleInitialValue}] = {Counters[possibleInitialValue]}, Locks = {Locks[possibleInitialValue]}, TotalCount[{possibleInitialValue}] = {TotalCount[possibleInitialValue]}");
#endif


                        break;
                    }
                }
            }

            //        if (!possibleConnectionHasBeenFound)
            //        {
            //          //4. try to get first CLOSED connnection
            //          for (int i = 0; i < POOL_SIZE; i++)
            //          {
            //            if (Dates[i] != DateTime.MinValue && (DateTime.Now - Dates[i]).TotalMinutes < MAX_IDLE_TIME
            //                                              && Connections[i] != null && Locks[i] == 0 && Counters[i] == 0)
            //            {
            //              possibleInitialValue = i;
            //              possibleConnectionHasBeenFound = true;

            //#if DEBUG
            //              ApCommon.Logger.LogConnection($"Pool_branch 3.1  , Counters[{possibleInitialValue}] = {Counters[possibleInitialValue]}, Locks = {Locks[possibleInitialValue]}, TotalCount[{possibleInitialValue}] = {TotalCount[possibleInitialValue]}");
            //#endif



            //              break;
            //            }
            //          }
            //        }


            if (!possibleConnectionHasBeenFound)
            {
                //5. it means everybody is in use, so let's just get the first one not expired
                for (int i = 0; i < POOL_SIZE; i++)
                {
                    if (Dates[i] != DateTime.MinValue && (DateTime.Now - Dates[i]).TotalMinutes < MAX_IDLE_TIME
                                                      && Connections[i] != null
                                                      && Connections[i].State == ConnectionState.Open)
                    {
                        possibleInitialValue = i;
                        possibleConnectionHasBeenFound = true;

#if DEBUG
                        ApCommon.Logger.LogConnection(
                          $"Pool_branch 4.0  , Counters[{possibleInitialValue}] = {Counters[possibleInitialValue]}, Locks = {Locks[possibleInitialValue]}, TotalCount[{possibleInitialValue}] = {TotalCount[possibleInitialValue]}");
#endif

                        break;
                    }
                }
            }

            for (int i = possibleInitialValue; i < POOL_SIZE; i++)
            {
                lock (GetPadLock(i))
                {
                    //if (Interlocked.CompareExchange(ref Locks[i], 1, 0) == 0)
                    //if (Locks[i] == 0)
                    //{
                    if (Connections[i] != null)
                    {
                        if (Connections[i].State == ConnectionState.Open)
                        {
#if DEBUG
                            ApCommon.Logger.LogConnection(
                              $"Pool_branch 5.0: ApDbPool: GetConnection: already opened connection has been found. conn Id = [{i}] , counters[{i}] = {Counters[i]}, locks = {Locks[i]}, TotalCount[{i}] = {TotalCount[i]}");
#endif
                            conn = Connections[i];
                        }
                        else
                        {
#if DEBUG
                            ApCommon.Logger.LogConnection(
                              $"Pool_branch 5.1: ApDbPool: GetConnection: already closed connection has been found. conn Id = [{i}], , counters[{i}] = {Counters[i]}, TotalCount[{i}] = {TotalCount[i]} we will re-open it again");
#endif

                            Connections[i].Open();
                            conn = Connections[i];
                        }
                    }
                    else
                    {
                        //we must create a connection because it's null

#if DEBUG
                        ApCommon.Logger.LogConnection(
                          $"Pool_branch 5.2: ApDbPool: GetConnection[{i.ToString()}] , counters[{i}] = {Counters[i]} TotalCount[{i}] = {TotalCount[i]}: before CreateConnection");

                        var timer_CreateConnectionl = CodeExecutionTimer.GetAndStartTimer();
#endif

                        if (Connections[i] == null)
                        {
                            conn = CreateConnection(T);

                            Connections[i] = conn;

                            if (Connections[i] == null)
                            {
                                throw new Exception(
                                  $"Pool_branch 5.2: ApDbPool: GetConnection[{i.ToString()}] , counters[{i}] = {Counters[i]}, the connection is still NULL !!!");
                            }

#if DEBUG
                            var timer_OpenConnectionl = CodeExecutionTimer.GetAndStartTimer();
#endif


                            conn.Open();


#if DEBUG
                            var result_OpenConnectionr = timer_OpenConnectionl.StopAndParseLongFormat_Detailed();
                            ApCommon.Logger.LogConnection(
                              $"CApDbPool: GetConnection[{i}].Open() : = {result_OpenConnectionr.HumanFriendlyElapsed} , Ticks = {result_OpenConnectionr.Elapsed.Ticks.ToString()}");
#endif

                        }

#if DEBUG
                        var result_CreateConnectionr = timer_CreateConnectionl.StopAndParseLongFormat_Detailed();
                        ApCommon.Logger.LogConnection(
                          $"ApDbPool: GetConnection[{i}]: CreateConnection = {result_CreateConnectionr.HumanFriendlyElapsed} , Ticks = {result_CreateConnectionr.Elapsed.Ticks.ToString()}");
                        ApCommon.Logger.LogConnection(
                          $"Pool_branch 5.2: ApDbPool: GetConnection[{i}]: NEW connection has been created, connId = {i}, counters for it = {Counters[i]} , TotalCount[{i}] = {TotalCount[i]}");
#endif

                    }

                    Dates[i] = DateTime.Now;
                    //identifier = i;

                    IncrementCounterForConnection(i);

                    IsFreeConnectionFound = true;

                    currentIndex = i;

                    //Locks[currentIndex] = 1;

                    break;
                    //}
                }// End of lock
            }//end of for..loop

            if (!IsFreeConnectionFound)
            {

#if DEBUG
                ApCommon.Logger.LogConnection(
                  $"Pool_branch 6.0: ApDbPool: GetConnection: there is no free connection to use. I will try to find a connection with lowest users ...");
#endif

                //currentIndex = Array.IndexOf(Counters, Counters.Min());
                var minUsersValue = Int32.MaxValue;
                for (int i = 0; i < POOL_SIZE; i++)
                {

                    if (Dates[i] != DateTime.MinValue && (DateTime.Now - Dates[i]).TotalMinutes < MAX_IDLE_TIME &&
                        Connections[i] != null)
                    {
                        if (Counters[i] < minUsersValue)
                        {
#if DEBUG
                            ApCommon.Logger.LogConnection(
                              $"Pool_branch 6.1, counters[{i}] = {Counters[i]}, locks = {Locks[i]}, TotalCount[{i}] = {TotalCount[i]}");
#endif


                            minUsersValue = Counters[i];
                            currentIndex = i;
                        }
                    }
                }

#if DEBUG
                ApCommon.Logger.LogConnection($"Pool_branch 6.0.1, minUsersValue = {minUsersValue}");
#endif

                if (minUsersValue != Int32.MaxValue)
                {
                    conn = Connections[currentIndex];
                    IncrementCounterForConnection(currentIndex);

                    //Locks[currentIndex] = 1;

#if DEBUG
                    ApCommon.Logger.LogConnection(
                      $"Pool_branch 6.2, counters[{currentIndex}] = {Counters[currentIndex]}, locks = {Locks[currentIndex]}, TotalCount[{currentIndex}] = {TotalCount[currentIndex]}");
#endif
                }
                else
                {
#if DEBUG
                    ApCommon.Logger.LogConnection($"Pool_branch 6.3");
                    Dump();
#endif

                    conn = CreateConnection(T);
                    conn.Open();

                    lock (connLock)
                    {
                        POOL_SIZE++;

                        Array.Resize(ref _connections, POOL_SIZE);
                        Connections[POOL_SIZE - 1] = conn;

                        Array.Resize(ref Dates, POOL_SIZE);
                        Dates[POOL_SIZE - 1] = DateTime.Now;

                        Array.Resize(ref Counters, POOL_SIZE);
                        Counters[POOL_SIZE - 1] = 1;

                        Array.Resize(ref CloseImmediately, POOL_SIZE);
                        CloseImmediately[POOL_SIZE - 1] = 0;

                        Array.Resize(ref TotalCount, POOL_SIZE);
                        TotalCount[POOL_SIZE - 1] = 1;

                        currentIndex = POOL_SIZE - 1;
                    }
                }

#if DEBUG
                ApCommon.Logger.LogConnection(
                  $"ApDbPool: GetConnection: lowest users for connId = {currentIndex}, users = {Counters[currentIndex]}, TotalCount[{currentIndex}] = {TotalCount[currentIndex]}");
#endif
            }// no free connection logic



            connIdentifier = currentIndex;
            CloseImmediately[connIdentifier] = closeImmediately ? 1 : 0;

#if DEBUG
            ApCommon.Logger.LogConnection(
              $"ApDbPool: GetConnection current connection Id = {currentIndex}, count refs =  {Counters[currentIndex]} , TotalCount[{currentIndex}] = {TotalCount[currentIndex]}");

            var result_Total = timer_Total.StopAndParseLongFormat_Detailed();

            ApCommon.Logger.LogConnection(
              $"ApDbPool: GetConnection ENDED:  {result_Total.HumanFriendlyElapsed} , Ticks = {result_Total.Elapsed.Ticks.ToString()}");


#endif



            return conn;
        }

        private static void Dump()
        {
            StringBuilder dumpBuilder = new StringBuilder();

            for (int i = 0; i < POOL_SIZE; i++)
            {
                if (null != Connections[i])
                {
                    dumpBuilder.AppendLine(
                      $"ApDbPool: Dump: Connection[{i}], State={Connections[i].State} , counters = {Counters[i]},  date = {Dates[i]}, lock = {Locks[i]} , TotalCount[{i}] = {TotalCount[i]}");
                }
                else
                {
                    dumpBuilder.AppendLine(
                      $"ApDbPool: Dump: Connection[{i}] is NULL");
                }

            }

            ApCommon.Logger.LogConnection(dumpBuilder.ToString());
        }

        private static IDbConnection CreateConnection()
        {
            IDbConnection conn;
            if (dbFactory != null)
            {
                conn = CreateConnectionByFactory();
            }
            else if (null != _latestConnectionType)
            {
                conn = (IDbConnection)Activator.CreateInstance(_latestConnectionType);
            }
            else
            {
                throw new Exception("have no idea how to create a connection...");
            }

            conn.ConnectionString = _connectionString;
            return conn;
        }

        private static IDbConnection CreateConnection(Type T)
        {
            IDbConnection conn;
            if (dbFactory != null)
            {
                conn = CreateConnectionByFactory();
            }
            else if (T != null)
            {
                conn = (IDbConnection)Activator.CreateInstance(T);
            }
            else
            {
                throw new Exception("have no idea how to create a connection...");
            }

            conn.ConnectionString = _connectionString;
            return conn;
        }

        #endregion

        #region GetConnection
        /// <summary>
        /// Get Connection
        /// </summary>
        /// <param name="connIdentifier"></param>
        /// <returns></returns>
        public static IDbConnection GetConnection(out int connIdentifier)
        {
            return GetConnection(null, out connIdentifier, false);
        }
        #endregion

        #region IncrementCounterForConnection()
        /// <summary>
        /// Increment the Counter For the Connection
        /// </summary>
        /// <param name="connectionId"></param>
        public static void IncrementCounterForConnection(int connectionId)
        {
#if DEBUG
            ApCommon.Logger.LogConnection(
              $"ApDbPool: IncrementCounterForConnection: BEFORE Connection[{connectionId}], Locks[{connectionId}] = {Locks[connectionId]} , Counters = {Counters[connectionId]} , TotalCount[{connectionId}] = {TotalCount[connectionId]}");
#endif

            Interlocked.Increment(ref Counters[connectionId]);
            Interlocked.Increment(ref TotalCount[connectionId]);

            if (TotalCount[connectionId] >= Int32.MaxValue - 20)
            {
                Interlocked.Exchange(ref TotalCount[connectionId], Counters[connectionId]);
            }

#if DEBUG
            ApCommon.Logger.LogConnection(
              $"ApDbPool: IncrementCounterForConnection: AFTER Connection[{connectionId}], Locks[{connectionId}] = {Locks[connectionId]}, Counters = {Counters[connectionId]} , TotalCount[{connectionId}] = {TotalCount[connectionId]}");
#endif
        }

        #endregion


        #region ReleaseConnection

        /// <summary>
        /// Release Connection
        /// </summary>
        /// <param name="identifier"></param>
        /// <exception cref="Exception"></exception>
        public static void ReleaseConnection(int identifier)
        {
#if DEBUG
            ApCommon.Logger.LogConnection(
              $"ApDbPool: ReleaseConnection: BEFORE release: connId = [{identifier}], Counters = {Counters[identifier]} , TotalCount[{identifier}] = {TotalCount[identifier]}");

            var timer_l = CodeExecutionTimer.GetAndStartTimer();
#endif

            if (identifier < 0 || identifier >= POOL_SIZE)
            {
                ApCommon.Logger.LogConnection(
                  $"ApDbPool: ReleaseConnection: There is a logical bug for identifier = {identifier}");

                return;
            }

            Interlocked.Decrement(ref Counters[identifier]);


            if (Counters[identifier] < 0)
            {
                throw new Exception("There is a logical bug, Counter could not be less then zero");
            }

            if (Counters[identifier] == 0)
            {
                if (CloseImmediately[identifier] == 1)
                {
                    ExecuteCloseConnection(identifier);
                }
            }


#if DEBUG
            ApCommon.Logger.LogConnection(
              $"ApDbPool: ReleaseConnection: AFTER release: connId = [{identifier}], Counters = {Counters[identifier]} , TotalCount[{identifier}] = {TotalCount[identifier]}");
            var result_1 = timer_l.StopAndParseLongFormat_Detailed();
            ApCommon.Logger.LogConnection(
              $"ApDbPool: ReleaseConnection: connId = [{identifier}] , Counters = {Counters[identifier]}, {result_1.HumanFriendlyElapsed} , Ticks = {result_1.Elapsed.Ticks.ToString()}");
#endif
        }
        #endregion

        #region StartTimerForExpiredConnections
        private static System.Timers.Timer expConnTimer;

        /// <summary>
        /// Start a timer for checking expired connections
        /// </summary>
        public static void StartTimerForExpiredConnections()
        {
            var interval = 1000 * 60 * MAX_IDLE_TIME;
            // Create a timer .
            expConnTimer = new System.Timers.Timer(interval);

            expConnTimer.Elapsed += CheckExpiredConnections;

            expConnTimer.Interval = interval;
            expConnTimer.AutoReset = true;
            expConnTimer.Enabled = true;

            GC.KeepAlive(expConnTimer);

            expConnTimer.Start();
        }

        #endregion

        #region StartTimerForNewConnection
        private static System.Timers.Timer newConnTimer;

        /// <summary>
        /// Start a timer to keep alive at least one connection
        /// </summary>
        public static void StartTimerForNewConnection()
        {
            var interval = 1000 * 60 * MAX_IDLE_TIME * 1.7;
            // Create a timer .
            newConnTimer = new System.Timers.Timer(interval);

            newConnTimer.Elapsed += OpenNewConnection;

            newConnTimer.Interval = interval;
            newConnTimer.AutoReset = true;
            newConnTimer.Enabled = true;

            GC.KeepAlive(newConnTimer);

            newConnTimer.Start();
        }

        #endregion

        /// <summary>
        /// Verify Connection Health
        /// </summary>
        /// <param name="type"></param>
        /// <param name="connectionPoolId"></param>
        /// <param name="closeImmediately"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static bool VerifyConnectionHealth(Type type, int connectionPoolId, bool closeImmediately)
        {
            if (Connections[connectionPoolId] == null)
            {
                return false;
            }

            if (Dates[connectionPoolId] != DateTime.MinValue && (DateTime.Now - Dates[connectionPoolId]).TotalMinutes < MAX_IDLE_TIME
                                                             && Locks[connectionPoolId] == 0
                                                             && Counters[connectionPoolId] == 0
                                                             && TotalCount[connectionPoolId] < MAX_HITS_PER_CONNECTION)
            {
                return true;
            }

            return false;
        }

        #region Warm_Up Connections
        /// <summary>
        /// mostly using first time when applications starts...
        /// </summary>
        public static void WarmUpConnections()
        {
            ThreadPool.QueueUserWorkItem(new WaitCallback(OpenNewConnection));
        }
        #endregion

        #region OpenNewConnection
        /// <summary>
        /// Open new connection if there is no opened one
        /// </summary>
        /// <param name="state"></param>
        public static void OpenNewConnection(object state)
        {
            OpenNewConnection(null, null);
        }


        /// <summary>
        /// Open new connection if there is no opened one
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public static void OpenNewConnection(object sender, ElapsedEventArgs e)
        {
#if DEBUG
            if (e != null)
            {
                ApCommon.Logger.LogConnection(
                  $"ApDbPool: OpenNewConnection: starting, SignalTime = {e.SignalTime}");
            }
            else
            {
                ApCommon.Logger.LogConnection(
                  $"ApDbPool: OpenNewConnection: starting, Time = {DateTime.Now}");
            }

            Dump();
#endif

            try
            {
                bool openConnection = false;

                byte counterOpenedConnections = 0;

                for (int i = POOL_SIZE - 1; i >= 0; i--)
                {
#if DEBUG
                    ApCommon.Logger.LogConnection(
                      $"ApDbPool: OpenNewConnection: Connection: index = [{i}], counters = {Counters[i]},  date = {Dates[i]}, lock = {Locks[i]} , TotalCount[{i}] = {TotalCount[i]}");
#endif


                    if (Counters[i] == 0 && Connections[i] == null)
                    {
                        lock (GetPadLock(i))
                        {
                            if (Counters[i] == 0 && Connections[i] == null)
                            {
                                Connections[i] = CreateConnection();

                                Connections[i].Open();

                                openConnection = true;

                                counterOpenedConnections++;
                            }
                        }
                    }

                    if (openConnection && counterOpenedConnections > NUMBER_CONNECTIONS_KEPT_ALIVE)
                    {
                        break;
                    }
                }

            }
            catch (Exception exp)
            {
                ApCommon.Logger.LogConnection($"ApDbPool: OpenNewConnection: {exp.ToString()}");
            }

#if DEBUG
            ApCommon.Logger.LogConnection($"ApDbPool: OpenNewConnection: ENDED");
#endif
        }
        #endregion


        #region CheckExpiredConnections

        /// <summary>
        /// Checkfor Expired Connections
        /// </summary>
        /// <param name="sender">Sender</param>
        /// <param name="e">params</param>
        public static void CheckExpiredConnections(object sender, ElapsedEventArgs e)
        {
#if DEBUG
            ApCommon.Logger.LogConnection(
              $"ApDbPool: CheckExpiredConnections: starting, SignalTime = {e.SignalTime}");

            Dump();
#endif

            try
            {
                for (int i = 0; i < POOL_SIZE; i++)
                {
#if DEBUG
                    ApCommon.Logger.LogConnection(
                      $"ApDbPool: CheckExpiredConnections: Connection: index = [{i}], counters = {Counters[i]},  date = {Dates[i]}, lock = {Locks[i]} , TotalCount[{i}] = {TotalCount[i]}");
#endif


                    //if (Interlocked.CompareExchange(ref Locks[i], 1, 0) == 0)
                    if (Locks[i] == 0 && Counters[i] == 0)
                    {
                        if (null != Connections[i])
                        {
                            if (Dates[i] != DateTime.MinValue && (DateTime.Now - Dates[i]).TotalMinutes >= MAX_IDLE_TIME)
                            {
                                ExecuteCloseConnection(i);
                            }
                        }
                        else
                        {
#if DEBUG
                            ApCommon.Logger.LogConnection(
                              $"ApDbPool: CheckExpiredConnections: Connection[{i}] is null. There is nothing to dispose , TotalCount[{i}] = {TotalCount[i]} ");
#endif
                        }
                    }
                }

                ThreadPool.QueueUserWorkItem(new WaitCallback(OpenNewConnection));

            }
            catch (Exception exp)
            {
                ApCommon.Logger.LogConnection($"ApDbPool: CheckExpiredConnections: {exp.ToString()}");
            }

#if DEBUG
            ApCommon.Logger.LogConnection($"ApDbPool: CheckExpiredConnections: ENDED");
#endif
        }

        private static void CloseDisposeConnection(int i)
        {
            try
            {

#if DEBUG
                ApCommon.Logger.LogConnection(
                  $"ApDbPool: CloseDisposeConnection: starting for id = {i} , TotalCount[{i}] = {TotalCount[i]}");
#endif

                //lock (connLock)
                //{
                ExecuteCloseConnection(i);
                //}


#if DEBUG
                ApCommon.Logger.LogConnection(
                  $"ApDbPool: CloseDisposeConnection: ENDED for id = {i} , TotalCount[{i}] = {TotalCount[i]}");
#endif


            }
            catch (Exception e)
            {
                ApCommon.Logger.LogConnection(e.ToString());
            }
        }

        private static void ExecuteCloseConnection(int i)
        {
            if (null != Connections[i] && Locks[i] == 0 && Counters[i] == 0)
            {
                lock (GetPadLock(i))
                {
                    if (null != Connections[i]
                        //&& Locks[i] == 0 
                        && Counters[i] == 0)
                    {

#if DEBUG
                        ApCommon.Logger.LogConnection(
                          $"ExecuteCloseConnection: The connection has been found: index = {i}, counters = {Counters[i]},  date = {Dates[i]} , lock status = '{Locks[i].ToString()}' , TotalCount[{i}] = {TotalCount[i]} ");
#endif

                        Connections[i].Close();
                        Connections[i].Dispose();
                        Connections[i] = null;
                        Counters[i] = 0;
                        //Locks[i] = 0;
                        Dates[i] = DateTime.MinValue;
                        CloseImmediately[i] = 0;
                        TotalCount[i] = 0;

                        //Connections[i] = CreateConnection();

#if DEBUG
                        ApCommon.Logger.LogConnection(
                          $"ExecuteCloseConnection: The connection has been CLOSED: index = {i}");
#endif

                    }
                }
            }
        }

        #endregion

        #region GetUsersForConnection
        /// <summary>
        /// Get USers for Connection
        /// </summary>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        public static int GetUsersForConnection(int connectionId)
        {
            if (connectionId < 0 || connectionId > POOL_SIZE - 1)
            {
                ApCommon.Logger.LogConnection($"GetUsersForConnection: incorrect connectionId = {connectionId}");

                return Int32.MinValue;
            }

            return Counters[connectionId];
        }
        #endregion

        #region GetLocksForConnection
        /// <summary>
        /// Get Locks for connection
        /// </summary>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        public static int GetLocksForConnection(int connectionId)
        {
            if (connectionId < 0 || connectionId > POOL_SIZE - 1)
            {
                ApCommon.Logger.LogConnection($"GetLocksForConnection: incorrect connectionId = {connectionId}");

                return Int32.MinValue;
            }

            return Locks[connectionId];
        }
        #endregion


        #region Ctor
        static AperturaDbPool()
        {
            POOL_SIZE = 10;

#if DEBUG
            MAX_IDLE_TIME = 4;
#else
      MAX_IDLE_TIME = 2;
#endif

            MAX_HITS_PER_CONNECTION = 20;

#if DEBUG
            NUMBER_CONNECTIONS_KEPT_ALIVE = 4;
#else
       NUMBER_CONNECTIONS_KEPT_ALIVE = 4;
#endif


            try
            {
                var poolSizeConfig = ApConfig.ApConfigurationManager.AppSettings["Csla_ConnectionPoolSize"];

                if (!string.IsNullOrEmpty(poolSizeConfig))
                {
                    POOL_SIZE = int.Parse(poolSizeConfig);
                }

                var connExpConfigg = ApConfig.ApConfigurationManager.AppSettings["Csla_ConnectionExpireIntervalMins"];

                if (!string.IsNullOrEmpty(connExpConfigg))
                {
                    MAX_IDLE_TIME = int.Parse(connExpConfigg);
                }

                var connMaxHits = ApConfig.ApConfigurationManager.AppSettings["Csla_MaxHitsPerConnection"];

                if (!string.IsNullOrEmpty(connMaxHits))
                {
                    MAX_HITS_PER_CONNECTION = int.Parse(connMaxHits);
                }

                var numberOfConnKeptAlive = ApConfig.ApConfigurationManager.AppSettings["Csla_numberOfConnKeptAlive"];

                if (!string.IsNullOrEmpty(connMaxHits))
                {
                    NUMBER_CONNECTIONS_KEPT_ALIVE = int.Parse(numberOfConnKeptAlive);
                }
            }
            catch (Exception e)
            {
                ApCommon.Logger.LogConnection($"ApDbPool: ctor: {e.ToString()}");
            }

            _connectionString = ApConnection.ConnHelper.GetDefaultConnString();

            _connections = new IDbConnection[POOL_SIZE];
            Locks = new int[POOL_SIZE];
            Counters = new int[POOL_SIZE];
            Dates = new DateTime[POOL_SIZE];
            CloseImmediately = new int[POOL_SIZE];
            TotalCount = new int[POOL_SIZE];

            string dbProvider = ApConfig.ApConfigurationManager.AppSettings["CslaDbProvider"];

            if (!string.IsNullOrEmpty(dbProvider))
            {
                dbFactory = DbProviderFactories.GetFactory(dbProvider);
            }

            StartTimerForExpiredConnections();
            StartTimerForNewConnection();
        }
        #endregion


        #region GetPadLock

        private static object GetPadLock(int connId)
        {
            if (connId == 0)
            {
                return PadLocks_Connection_0;
            }

            if (connId == 1)
            {
                return PadLocks_Connection_1;
            }

            if (connId == 2)
            {
                return PadLocks_Connection_2;
            }

            if (connId == 3)
            {
                return PadLocks_Connection_3;
            }

            if (connId == 4)
            {
                return PadLocks_Connection_4;
            }

            if (connId == 5)
            {
                return PadLocks_Connection_5;
            }

            if (connId == 6)
            {
                return PadLocks_Connection_6;
            }

            if (connId == 7)
            {
                return PadLocks_Connection_7;
            }

            if (connId == 8)
            {
                return PadLocks_Connection_8;
            }

            if (connId == 9)
            {
                return PadLocks_Connection_9;
            }

            if (connId % 2 == 0)
            {
                return PadLocks_Connection_2;
            }

            if (connId % 3 == 0)
            {
                return PadLocks_Connection_3;
            }

            if (connId % 5 == 0)
            {
                return PadLocks_Connection_5;
            }

            return PadLocks_Connection_common;
        }

        #endregion



        #region Properties & Fields
        private static Type _latestConnectionType = null;


        private static DbProviderFactory dbFactory = null;
        private static object connLock = new object();
        private static string _connectionString;
        private static IDbConnection[] _connections;
        public static IDbConnection[] Connections { get { return _connections; } }
        public static int POOL_SIZE { get; private set; }
        public static int MAX_IDLE_TIME { get; private set; }
        public static int MAX_HITS_PER_CONNECTION { get; private set; }
        public static int NUMBER_CONNECTIONS_KEPT_ALIVE { get; private set; }
        private static int[] Locks;
        private static DateTime[] Dates;
        private static int[] Counters;
        private static int[] CloseImmediately;
        private static int[] TotalCount;
        //private static object[] PadLocks_Connection;

        private static object PadLocks_Connection_0 = new object();
        private static object PadLocks_Connection_1 = new object();
        private static object PadLocks_Connection_2 = new object();
        private static object PadLocks_Connection_3 = new object();
        private static object PadLocks_Connection_4 = new object();
        private static object PadLocks_Connection_5 = new object();
        private static object PadLocks_Connection_6 = new object();
        private static object PadLocks_Connection_7 = new object();
        private static object PadLocks_Connection_8 = new object();
        private static object PadLocks_Connection_9 = new object();
        private static object PadLocks_Connection_common = new object();
        private static object PadLocks_Connection_Type = new object();
        #endregion



    }
}
