using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APConstants.DTO
{
    public class BgThreadReportDto
    {
        public bool IsError { get; set; }
        public string Message { get; set; }
        public double? PercentProgress { get; set; }        
        public string TechnicalDetails { get; set; }

        public double? CurrentProgress { get; set; }
        public double? TotalItems {get; set;    }

        public BgThreadReportDto()
        {
        }

        public override string ToString()
        {
            string result = string.Empty;

            if ((null == PercentProgress || !PercentProgress.HasValue)
                && null != CurrentProgress && CurrentProgress.HasValue
                && null != TotalItems && TotalItems.HasValue)
            {
                PercentProgress = CurrentProgress / TotalItems * 100;
            }


            if (null != PercentProgress && PercentProgress.HasValue)
            {
                //result = $"Framgang={Math.Round(PercentProgress.Value, 2).ToString()}%, ";
                result = $"{Math.Round(PercentProgress.Value, 2).ToString()}%, ";
            }

            if (!string.IsNullOrEmpty(Message)) {
                result += Message;
            }

            return result;
        }

        public string ToHtmlString()
        {            
            var sResult = this.ToString();

            if (!IsError)
            { 
                return htmlTemplate.Replace("{{text}}", sResult);
            }

            return htmlTemplateError.Replace("{{text}}", sResult);
        }

        static string htmlTemplate = "<p>{{text}}</p>";
        static string htmlTemplateError = "<p style=\"color:red;\">{{text}}</p>";
    }
}
