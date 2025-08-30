using System;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using System.Globalization;


namespace Apertura.Utilities
{
	/// <summary>
	/// Summary description for XslEyeTransformer.
	/// </summary>
	public class XslEyeTransformer
	{
		XslTransform m_XslTransform=null;
		XsltArgumentList m_Args=null;
		DateTimeUtil m_utilObj = new DateTimeUtil();
		SCAtoText m_scaObj = new SCAtoText();


		public XslEyeTransformer (string xslSrcStr)
		{
			Init(xslSrcStr);
		}
		public string xslSrcString
		{
			set
			{
				Init(value);
			}
		}
		public string Transform(string xmlSrcStr)
		{
			System.IO.StringReader xmlSrcReader=new System.IO.StringReader(xmlSrcStr);
			XPathDocument myDoc = new XPathDocument(xmlSrcReader);
			System.IO.StringWriter strWrOutput = new System.IO.StringWriter(); 

			m_XslTransform.Transform(myDoc, m_Args, strWrOutput);
			string ProducedString = strWrOutput.ToString();
			return ProducedString;
		}

		public string Transform(XPathDocument myDoc)
		{
			System.IO.StringWriter strWrOutput = new System.IO.StringWriter(); 
			m_XslTransform.Transform(myDoc, m_Args, strWrOutput);
			string ProducedString = strWrOutput.ToString();
			return ProducedString;
		}
		private void Init (string xslSrcStr)
		{
			System.IO.StringReader xslSrcReader=new System.IO.StringReader(xslSrcStr);
			XPathDocument aXPathDocument = new XPathDocument(xslSrcReader);
			m_XslTransform = new XslTransform();
			m_XslTransform.Load(aXPathDocument, null);	
			m_Args = new XsltArgumentList();	
			m_Args.AddExtensionObject("urn:objs", m_utilObj);
			m_Args.AddExtensionObject("urn:objsSca", m_scaObj);
		}
	}
}
