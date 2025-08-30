using System;
using System.Collections.Generic;
using System.Text;

namespace APConstants
{
    public class AcknowledgementDetail
    {

        public AcknowledgementDetail()
        {


        }
        private string _CodeCode = string.Empty;

        public string CodeCode
        {
            get { return _CodeCode; }
            set { _CodeCode = value; }
        }


        private string _CodeDisplayname = string.Empty;
        public string CodeDisplayname
        {
            get { return _CodeDisplayname; }
            set { _CodeDisplayname = value; }
        }



        private string _Type = string.Empty;

        public string Type
        {
            get { return _Type; }
            set { _Type = value; }
        }
        private string _Text = string.Empty;

        public string Text
        {
            get { return _Text; }
            set { _Text = value; }
        }
        private string _Location = string.Empty;

        public string Location
        {
            get { return _Location; }
            set { _Location = value; }
        }

        private string _Source = string.Empty;
        public string Source
        {
            get { return _Source; }
            set { _Source = value; }
        }
    }


}
