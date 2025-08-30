using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApCommon
{
    public static class ConfigHelper
    {
        public static bool IsTrue(string configParameterName)
        {
            bool isTrue = false;

            if (string.IsNullOrEmpty(configParameterName))
            {
                throw new Exception("configParameterName can not be Null or Empty");
            }

            var parameterValue = ApConfig.ApConfigurationManager.AppSettings[configParameterName];

            if (string.IsNullOrEmpty(parameterValue))
            {
                return isTrue;
            }

            switch (parameterValue.ToLower())
            {
                case "yes":
                    isTrue = true;
                    break;
                case "true":
                    isTrue = true;
                    break;
                case "no":
                    break; //already set it to false;
                case "false":
                    break; //already set it to false;
                default:
                    throw new Exception($"Unsupported parameter value = '{parameterValue.ToLower()}'");
            }


            return isTrue;
        }

        public static bool IsFalse(string configParameterName)
        {
            return !IsTrue(configParameterName);
        }
    }
}
