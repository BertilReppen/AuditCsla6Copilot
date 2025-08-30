using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApUtilsHelpers
{
    public class SqlDebug
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        public static void CommandInfo(DbCommand command)
        {
            Debug.WriteLine("CommandType: {0}", command.CommandType);
            Debug.WriteLine("CommandText: {0}", command.CommandText);

            if (null != Logger)
            {
                Logger.Info("CommandType: {0}", command.CommandType);
                Logger.Info("CommandText: {0}", command.CommandText);
            }

            foreach (DbParameter parameter in command.Parameters)
            {

                var paramValueType = parameter.Value != null ? parameter.Value.GetType().Name : "";

                var paramInfo = $"Parameter: {parameter.ParameterName}, DbType: {parameter.DbType}:  Value: \"{parameter.Value}\" CSharpType:{paramValueType} Direction: {parameter.Direction}";

                Debug.WriteLine(paramInfo);

                if (null != Logger)
                {
                    Logger.Info(paramInfo);
                }
            }
        }
    }
}
