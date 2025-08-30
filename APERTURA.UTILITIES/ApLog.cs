using System;

namespace Apertura.Utilities
{
	/// <summary>
	/// Summary description for ApLog.
	/// </summary>


	public class ApLog
	{
 
		private static string m_EventLogName="log";
		private static bool   m_EnableEventlogging=false;
		private static bool   m_EnableFilelogging=false;
		private static System.IO.FileStream m_DiskLogFile=null;
		private static  SimpleEventLog  evlog=null;

		private string strError;
		private bool bError = false;

		/// <summary>
		/// get or set the error string
		/// </summary>
		public string Error
		{
			get
			{
				return strError;
			}
			set
			{
				strError = value;
			}
		}

		/// <summary>
		/// check if there has been an error
		/// </summary>
		public bool IsError
		{
			get
			{
				return bError;
			}
			set
			{
				bError = value;
			}
		}

		static public bool WriteInformation( string information )
		{
			if ( m_EnableEventlogging == true && m_EventLogName.Length > 0 )
			{
				if ( evlog == null )
				   evlog = new  SimpleEventLog(m_EventLogName);
				evlog.WriteInformation(information);
			}
			bool retDisk= writeToDiskFile(information, 0); // info
			return true;
		}
		static public bool WriteWarning( string warning )
		{
			if ( m_EnableEventlogging == true && m_EventLogName.Length > 0 )
			{
				if ( evlog == null )
                   evlog = new  SimpleEventLog(m_EventLogName);
				evlog.WriteWarning(warning);
			}
			writeToDiskFile(warning, 1); // warning
			return true;
		}
		static public bool WriteError( string error )
		{
			if ( m_EnableEventlogging == true && m_EventLogName.Length > 0 )
			{
				if ( evlog == null )
				       evlog = new SimpleEventLog(m_EventLogName);
				evlog.WriteError(error);
			}
			writeToDiskFile(error, 2); // Error
			return true;
		}
		static public bool WriteException( string InfoStr , Exception exp )
		{
			return WriteError ( InfoStr + exp.ToString() );
			
		}
		static public bool WriteException(  Exception exp )
		{
			return WriteError ( exp.ToString() );
			
		}
		static public bool WriteFatalError( string error )
		{
			if ( m_EnableEventlogging == true && m_EventLogName.Length > 0 )
			{
				if ( evlog == null )
					evlog = new SimpleEventLog(m_EventLogName);
				evlog.WriteError(error);
			}
			writeToDiskFile(error, 3); // Error
			return true;
		}
		static public string EventLogName
		{
			get
			{
				return m_EventLogName;
			}
			set
			{
				m_EventLogName=value;
			}
		}

		static public bool EnableEventlogging
		{
			get
			{
				return m_EnableEventlogging;
			}
			set
			{
				m_EnableEventlogging=value;
			}
		}

		static public bool EnableFilelogging
		{
			get
			{
				return m_EnableFilelogging;
			}
			set
			{
			//	m_EnableFilelogging=value;
				if ( value == true )
				{
					if ( m_EnableFilelogging == false ) // false -> true, open a file and add to the trace listeners collction
					{
						//System.Diagnostics.Trace.Listeners.Remove(
						m_EnableFilelogging=true;
					}
				}
				else
				{
					if ( m_EnableFilelogging == true )	// true -> false, close the file
					{
						//System.Diagnostics.Trace.Listeners.Remove(
						m_DiskLogFile.Close();
						m_EnableFilelogging=false;
						m_DiskLogFile=null;
					}
				}
			}
		}

		static private bool writeToDiskFile ( string ErrMsg, int errType )
		{

			try
			{
				if ( m_EnableFilelogging == true )
				{
					// Create a log file if not already done
					if ( m_DiskLogFile == null )
						if ( OpenLogFile() == false )
							return false;

					// errType == 0 , information
					// errType == 1 , warning
					// errType == 2 , error

					System.DateTime dt= DateTime.Now;

					//		dt=System::DateTime::Date;
					string errTypeStr="Information:";
					if ( errType == 1 )
						errTypeStr="Warning:"; 
					else if ( errType == 2 )
						errTypeStr="Error:";
					else if ( errType == 3 )
						errTypeStr="FATAL Error:";
					errTypeStr+=dt.ToString();
					System.Diagnostics.Trace.WriteLine(errTypeStr);
					System.Diagnostics.Trace.WriteLine( ErrMsg) ;
					System.Diagnostics.Trace.WriteLine(" ");
				}
			}
			catch ( Exception exp)
			{
				string strError=exp.ToString();;
				return false;
			}

			return true;
		}
		static private string MakeFileName()
		{
			string LogFile=m_EventLogName;
			System.DateTime dt= DateTime.Now;
			LogFile+=dt.ToString("dd-MM-yyyy");
			LogFile+=".txt";
			return LogFile;
		}

		static private bool OpenLogFile()
		{
			try
			{
				string fn = MakeFileName();
				m_DiskLogFile=new  System.IO.FileStream (fn,System.IO.FileMode.Append);
				System.Diagnostics.Trace.Listeners.Add(new System.Diagnostics.TextWriterTraceListener(m_DiskLogFile));
				System.Diagnostics.Trace.AutoFlush=true; 
			}
			catch ( Exception exp)
			{
				string strError=exp.ToString();;
				return false;
			}
			return true;
		}
		static void MyAppExitEventHandler( Object sender, UnhandledExceptionEventArgs args)
		{
			string s=args.ExceptionObject.ToString();
			Apertura.Utilities.ApLog.WriteFatalError(s);
			string sMsgUser="FATAL FEIL i " + m_EventLogName + ", applikasjon avsluttes." + '\n';
			sMsgUser+="Feilen er: ";
			sMsgUser+= '\n';
			sMsgUser+=s;

			ApCommon.Logger.LogError(sMsgUser);

			System.Windows.Forms.MessageBox.Show(sMsgUser, m_EventLogName + " Fatal error",
								System.Windows.Forms.MessageBoxButtons.OK,
								System.Windows.Forms.MessageBoxIcon.Stop);

		}

		static public void RegisterMyExitEventHandler()
		{
			System.Threading.Thread.GetDomain().UnhandledException +=
				new UnhandledExceptionEventHandler(MyAppExitEventHandler);
		}
}


}
