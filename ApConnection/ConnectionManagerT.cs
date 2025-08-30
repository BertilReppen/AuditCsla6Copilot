using System;

using System.Data;
using System.Threading;
using ApUtilsHelpers;

namespace ApConnection
{
  /// <summary>
  /// Provides an automated way to reuse open
  /// database connections within the context
  /// of a single data portal operation.
  /// </summary>
  /// <typeparam name="C">
  /// Type of database connection object to use.
  /// </typeparam>
  /// <remarks>
  /// This type stores the open database connection
  /// in <see cref="Csla.ApplicationContext.LocalContext" />
  /// and uses reference counting through
  /// <see cref="IDisposable" /> to keep the connection
  /// open for reuse by child objects, and to automatically
  /// dispose the connection when the last consumer
  /// has called Dispose."
  /// </remarks>
  public class ConnectionManager<C> : IDisposable where C : IDbConnection, new()
  {
    private static object _lock = new object();
    private C _connection;
    private string _connectionString;
    private string _label;

    /// <summary>
    /// Gets the ConnectionManager object for the 
    /// specified database.
    /// </summary>
    /// <param name="database">
    /// Database name as shown in the config file.
    /// </param>
    public static ConnectionManager<C> GetManager(string database)
    {
      return GetManager(database, true);
    }

    /// <summary>
    /// Gets the ConnectionManager object for the 
    /// specified database.
    /// </summary>
    /// <param name="database">
    /// Database name as shown in the config file.
    /// </param>
    /// <param name="label">Label for this connection.</param>
    public static ConnectionManager<C> GetManager(string database, string label)
    {
      return GetManager(database, true, label);
    }

    /// <summary>
    /// Gets the ConnectionManager object for the 
    /// specified database.
    /// </summary>
    /// <param name="database">
    /// The database name or connection string.
    /// </param>
    /// <param name="isDatabaseName">
    /// True to indicate that the connection string
    /// should be retrieved from the config file. If
    /// False, the database parameter is directly 
    /// used as a connection string.
    /// </param>
    /// <param name="closeImmediately">Close Immediately after using</param>
    /// <returns>ConnectionManager object for the name.</returns>
    public static ConnectionManager<C> GetManager(string database, bool isDatabaseName, bool closeImmediately = false)
    {
      return GetManager(database, isDatabaseName, "default", closeImmediately);
    }

    /// <summary>
    /// Gets the ConnectionManager object for the 
    /// specified database.
    /// </summary>
    /// <param name="database">
    /// The database name or connection string.
    /// </param>
    /// <param name="isDatabaseName">
    /// True to indicate that the connection string
    /// should be retrieved from the config file. If
    /// False, the database parameter is directly 
    /// used as a connection string.
    /// </param>
    /// <param name="label">Label for this connection.</param>
    /// <param name="closeImmediately">Close Immediately after using</param>
    /// <returns>ConnectionManager object for the name.</returns>
    public static ConnectionManager<C> GetManager(string database, bool isDatabaseName, string label,
      bool closeImmediately = false)
    {
      if (isDatabaseName)
      {
#if NETSTANDARD2_0 || NET5_0
        throw new NotSupportedException("isDatabaseName==true");
#else
        var conn = ConnHelper.GetConnString(database); ;
        if (string.IsNullOrEmpty(conn))
          throw new Exception(String.Format("DatabaseNameNotFound",
            database));
        database = conn;
#endif
      }

      ConnectionManager<C> mgr = null;
      //var ctxName = GetContextName(database, label);
      //lock (_lock)
      //{
      //var cached = ApplicationContext.LocalContext.GetValueOrNull(ctxName);
      //if (cached != null)
      //{
      //  mgr = (ConnectionManager<C>)cached;
      //  mgr.AddRef();
      //}


      //if (mgr == null)
      //{
      mgr = new ConnectionManager<C>(database, label, closeImmediately);
      //lock (_lock)
      //{
      //ApplicationContext.LocalContext[ctxName] = mgr;
      mgr.AddRef(false);
      //}
      //}
      //}

      return mgr;
    }

    private static bool CheckConnectionLoad(ConnectionManager<C> mgr)
    {
      if (mgr.ConnectionUsers > 0)
      {
        return false;
      }

      return true;
    }

    private int _connectionPoolId = 0;
    private ConnectionManager(string connectionString, string label, bool closeImmediately)
    {
      _label = label;
      _connectionString = connectionString;

      if (_connection != null && _connection.State == ConnectionState.Open)
      {

        return;
      }

      // open connection

      _closeImmediately = closeImmediately;

      //if (_connection == null)
      //{
        PopulateConnection();
      //}


    }

    //private static object _padlock_conn = new object();
    private void PopulateConnection()
    {



      int connId = 0;
      
      //lock (_padlock_conn)
      //{
        var conRaw = AperturaDbPool.GetConnection(typeof(C), out connId, _closeImmediately);
        _connection = (C)conRaw;

        _connectionPoolId = connId;

        //_refCount = ConnectionUsers;
     // }



    }

    private bool VerifyConnectionHealth()
    {
      bool connectionHealth = false;

      //lock (_padlock_conn)
      //{
        connectionHealth = AperturaDbPool.VerifyConnectionHealth(typeof(C),  _connectionPoolId, _closeImmediately);
      //}

      return connectionHealth;
    }



    private static string GetContextName(string connectionString, string label)
    {
      return "__db:" + label + "-" + connectionString;
    }

    /// <summary>
    /// Gets the open database connection object.
    /// </summary>
    public C Connection
    {
      get
      {
        //if (null != _connection)
        //{
        //  if (!VerifyConnectionHealth())
        //  {
        //    PopulateConnection();
        //  }
        //}


        return _connection;
      }
    }



    private int _refCount;
    private bool _closeImmediately;

    /// <summary>
    /// Gets the current reference count for this
    /// object.
    /// </summary>
    public int RefCount
    {
      get { return _refCount; }
    }

    public int ConnectionPoolId => _connectionPoolId;

    private void AddRef(bool addRefPool)
    {


      //lock (_padlock_conn)
      //{
        Interlocked.Increment(ref _refCount);

        //_refCount++;
      //}

      if (addRefPool)
      {
        AperturaDbPool.IncrementCounterForConnection(_connectionPoolId);
      }
      //_refCount++;


    }

    private void AddRef()
    {
      AddRef(true);
    }

    private void DeRef()
    {

      //lock (_padlock_conn)
      //{
      _refCount = Interlocked.Decrement(ref _refCount);
      //_refCount = _refCount - 1;
      //}
      //_refCount--;



      AperturaDbPool.ReleaseConnection(_connectionPoolId);

      if (_refCount == 0)
      {


        //        if (_refCount == 0)
        //        {
        //          // _connection.Close();
        //          // _connection.Dispose();
        //lock (_lock)
        //{
        //  ApplicationContext.LocalContext.Remove(GetContextName(_connectionString, _label));
        //}
      }



    }

    /// <summary>
    /// Dispose object, dereferencing or
    /// disposing the connection it is
    /// managing.
    /// </summary>
    public void Dispose()
    {



      DeRef();
    }

    public int ConnectionUsers
    {
      get
      {
        return AperturaDbPool.GetUsersForConnection(ConnectionPoolId);
      }
    }

    public int ConnectionLock
    {
      get
      {
        return AperturaDbPool.GetLocksForConnection(ConnectionPoolId);
      }
    }
  }
}
