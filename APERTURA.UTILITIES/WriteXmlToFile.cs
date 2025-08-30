using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.IO;
using ApInterfaces;

namespace Apertura.Utilities
{

        public class WriteXmlToFile : IWriteXmlToFile
        {
            //private XmlDocument _xmlDocument = null;
            private StringReader _stringReader = null;
            string _fileName = string.Empty;

            public WriteXmlToFile(string xmlString, string fileLocation)
            {
                //_xmlDocument = new XmlDocument( );
                _stringReader = new StringReader(xmlString);
                var headerString =  Guid.NewGuid().ToString();

                if (fileLocation.EndsWith(@"\") == false)
                    _fileName = string.Format("{0}\\{1}.xml", fileLocation, headerString);
                else
                    _fileName = string.Format("{0}{1}.xml", fileLocation, headerString);

            }

            //public void WriteXmlToFileByFileName(string xmlString, string fileName)
            //{
            //    _xmlDocument = new XmlDocument();
            //    _stringReader = new StringReader(xmlString);
            // //   long headerLong = System.DateTime.Now.ToFileTime();
            // //   string headerString = System.Convert.ToString(headerLong);
            //    _fileName = fileName;
            //}

            public void Write()
            {
                //if ( _stringReader != null && _fileName != string.Empty )
                //{
                //    _xmlDocument.Load( _stringReader );
                //    _xmlDocument.Save( _fileName );
                //}

                try
                {
                    XmlDocument _xmlDocument = new XmlDocument();
                    _xmlDocument.PreserveWhitespace = true;
                    _xmlDocument.Load(_stringReader);
                    _xmlDocument.Save(_fileName);
                }
                catch (Exception ex)
                {
                    throw new Exception("Unable to write to file: " + _fileName, ex);
                }

            }
        }
    }

    //public class WriteXmlToFile : IWriteXmlToFile
    //{
    //    //private XmlDocument _xmlDocument = null;
    //    private StringReader _stringReader = null;
    //    string _fileName = string.Empty;

    //    public WriteXmlToFile(string xmlString, string fileLocation)
    //    {

    //        string copystr = xmlString;
    //        //long headerLong = System.DateTime.Now.ToFileTime();
    //        //string headerString = System.Convert.ToString(headerLong);

    //        string headerString = Convert.ToString(System.Guid.NewGuid());

    //        string fileName = fileLocation + headerString + "2.xml";

    //        System.IO.StreamWriter aS = new System.IO.StreamWriter(fileName);
    //        aS.Write(xmlString);
    //        aS.Close();


         

    //        //_xmlDocument = new XmlDocument( );
    //        _stringReader = new StringReader(xmlString);
         
    //        _fileName = fileLocation + headerString + ".xml";

            
    //    }

    //    //public void WriteXmlToFileByFileName(string xmlString, string fileName)
    //    //{
    //    //    _xmlDocument = new XmlDocument();
    //    //    _stringReader = new StringReader(xmlString);
    //    // //   long headerLong = System.DateTime.Now.ToFileTime();
    //    // //   string headerString = System.Convert.ToString(headerLong);
    //    //    _fileName = fileName;
    //    //}

    //    public void Write()
    //    {
    //        //if ( _stringReader != null && _fileName != string.Empty )
    //        //{
    //        //    _xmlDocument.Load( _stringReader );
    //        //    _xmlDocument.Save( _fileName );
    //        //}
    //        XmlDocument _xmlDocument = new XmlDocument();
    //        _xmlDocument.Load(_stringReader);
    //        _xmlDocument.Save(_fileName);


    //    }
//    }
//}
