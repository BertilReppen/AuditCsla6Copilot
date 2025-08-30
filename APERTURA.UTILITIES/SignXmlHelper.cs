using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

#if NET48
using System.Security.Permissions;
#endif
using System.Security.Cryptography.X509Certificates;


namespace Apertura.Utilities
{
    public class SignXmlHelper
    {
        public string SignMessage(string xmlInn, string KeyName)
        {
            ApCommon.Logger.LogInfo("SignXmlHelper: SignMessage starting ...");

            string ret = string.Empty;

#if NET48
            // Legacy .NET Framework code path
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = KeyName;

            X509Certificate2 myCert = GetX509Certificate2NonRepudiation(KeyName);
            RSACryptoServiceProvider rsaKey = myCert.PrivateKey as RSACryptoServiceProvider;
#else
            // .NET 9 code path
            X509Certificate2 myCert = GetX509Certificate2NonRepudiation(KeyName);
            RSA rsaKey = myCert.GetRSAPrivateKey();
            if (rsaKey == null)
            {
                throw new InvalidOperationException("Unable to access RSA private key from certificate");
            }
#endif

            // Create a new XML document.
            XmlDocument xmlDoc = new XmlDocument();

            // Load an XML file into the XmlDocument object.
            xmlDoc.PreserveWhitespace = true;
            xmlDoc.LoadXml(xmlInn);

            SignXmlX509(xmlDoc, rsaKey, myCert);

            ret = xmlDoc.OuterXml;

            ApCommon.Logger.LogInfo("SignXmlHelper: SignMessage ENDED");

            return ret;
        }

        public static void SignXmlX509(XmlDocument Doc, RSA Key, X509Certificate2 myCert)
        {
            // Check arguments.
            if (Doc == null)
                throw new ArgumentException("Doc");
            if (Key == null)
                throw new ArgumentException("Key");

            // Create a SignedXml object.
            SignedXml signedXml = new SignedXml(Doc);

            // Add the key to the SignedXml document.
            signedXml.SigningKey = Key;

            // Create a reference to be signed.
            Reference reference = new Reference();
            reference.Uri = "";

            // Add an enveloped transformation to the reference.
            XmlDsigEnvelopedSignatureTransform env = new XmlDsigEnvelopedSignatureTransform();
            reference.AddTransform(env);

            XmlDsigC14NTransform env2 = new XmlDsigC14NTransform();
            reference.AddTransform(env2);

            // Add the reference to the SignedXml object.
            signedXml.AddReference(reference);

            KeyInfo ki = new KeyInfo();
            ki.AddClause(new RSAKeyValue(Key));

            // Load the certificate into a KeyInfoX509Data object
            // and add it to the KeyInfo object.
            ki.AddClause(new KeyInfoX509Data(myCert));

            signedXml.KeyInfo = ki;

            // Compute the signature.
            signedXml.ComputeSignature();

            // Get the XML representation of the signature and save
            // it to an XmlElement object.
            XmlElement xmlDigitalSignature = signedXml.GetXml();

            // Append the element to the XML document.
            Doc.DocumentElement.AppendChild(Doc.ImportNode(xmlDigitalSignature, true));
        }

        public static void SignXml(XmlDocument Doc, RSA Key)
        {
            // Check arguments.
            if (Doc == null)
                throw new ArgumentException("Doc");
            if (Key == null)
                throw new ArgumentException("Key");

            // Create a SignedXml object.
            SignedXml signedXml = new SignedXml(Doc);

            // Add the key to the SignedXml document.
            signedXml.SigningKey = Key;

            // Create a reference to be signed.
            Reference reference = new Reference();
            reference.Uri = "";

            // Add an enveloped transformation to the reference.
            XmlDsigEnvelopedSignatureTransform env = new XmlDsigEnvelopedSignatureTransform();
            reference.AddTransform(env);

            // Add the reference to the SignedXml object.
            signedXml.AddReference(reference);

            // Compute the signature.
            signedXml.ComputeSignature();

            // Get the XML representation of the signature and save
            // it to an XmlElement object.
            XmlElement xmlDigitalSignature = signedXml.GetXml();

            // Append the element to the XML document.
            Doc.DocumentElement.AppendChild(Doc.ImportNode(xmlDigitalSignature, true));
        }

        private X509Certificate2 GetX509Certificate2NonRepudiation(string CN)
        {
            X509Certificate2 rsa = null;
#if NET48
            X509Store store = new X509Store("MY", StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
#else
            // Modern API pattern in .NET 9
            X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
#endif
            X509Certificate2Collection collection = (X509Certificate2Collection)store.Certificates;
            X509Certificate2Collection fcollection = (X509Certificate2Collection)collection.Find(X509FindType.FindByTimeValid, DateTime.Now, false);

            foreach (X509Certificate2 x509 in fcollection)
            {
                if (x509.Subject.Contains(CN))
                {
                    byte[] rawdata = x509.RawData;

                    foreach (var ext in x509.Extensions)
                    {
                        if (ext is X509KeyUsageExtension)
                        {
                            X509KeyUsageExtension keyExt = ext as X509KeyUsageExtension;

                            if ((keyExt.KeyUsages & X509KeyUsageFlags.NonRepudiation) == X509KeyUsageFlags.NonRepudiation)
                            {
                                rsa = x509;
                            }
                        }
                    }
                }
            }

            if (rsa == null && ApCommon.Logger.IsDebugGuiEnabled)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Available certificates:");

                foreach (X509Certificate2 x509 in fcollection)
                {
                    sb.AppendLine(x509.Subject);
                }

                ApCommon.Logger.DebugInfoGui(sb.ToString());
            }

            store.Dispose(); // Ensure proper disposal of store

            return rsa;
        }

        private RSA GetCertificateNonRepudiation(string CN)
        {
#if NET48
            RSACryptoServiceProvider rsa = null;
#else
            RSA rsa = null;
#endif
            X509Store store = new X509Store("MY", StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

            try
            {
                X509Certificate2Collection collection = (X509Certificate2Collection)store.Certificates;
                X509Certificate2Collection fcollection = (X509Certificate2Collection)collection.Find(X509FindType.FindByTimeValid, DateTime.Now, false);

                foreach (X509Certificate2 x509 in fcollection)
                {
                    if (x509.Subject.Contains(CN))
                    {
                        byte[] rawdata = x509.RawData;

                        foreach (var ext in x509.Extensions)
                        {
                            if (ext is X509KeyUsageExtension)
                            {
                                X509KeyUsageExtension keyExt = ext as X509KeyUsageExtension;

                                if ((keyExt.KeyUsages & X509KeyUsageFlags.NonRepudiation) == X509KeyUsageFlags.NonRepudiation)
                                {
#if NET48
                                    rsa = x509.PrivateKey as RSACryptoServiceProvider;
#else
                                    rsa = x509.GetRSAPrivateKey();
#endif
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                store.Dispose();
            }

            return rsa;
        }

        public bool ExistCertificateNonRepudiation(string CN)
        {
            ApCommon.Logger.DebugMessageWithThreadId($"ExistCertificateNonRepudiation starting for : '{CN}'");

            bool ret = false;
#if NET48
            RSACryptoServiceProvider rsa = null;
#else
            RSA rsa = null;
#endif
            X509Store store = new X509Store("MY", StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

            try
            {
                X509Certificate2Collection collection = (X509Certificate2Collection)store.Certificates;
                X509Certificate2Collection fcollection = (X509Certificate2Collection)collection.Find(X509FindType.FindByTimeValid, DateTime.Now, false);

                foreach (X509Certificate2 x509 in fcollection)
                {
                    if (x509.Subject.Contains(CN))
                    {
                        byte[] rawdata = x509.RawData;

                        foreach (var ext in x509.Extensions)
                        {
                            if (ext is X509KeyUsageExtension)
                            {
                                X509KeyUsageExtension keyExt = ext as X509KeyUsageExtension;

                                if ((keyExt.KeyUsages & X509KeyUsageFlags.NonRepudiation) == X509KeyUsageFlags.NonRepudiation)
                                {
#if NET48
                                    rsa = x509.PrivateKey as RSACryptoServiceProvider;
#else
                                    rsa = x509.GetRSAPrivateKey();
#endif
                                    ret = true;
                                }
                            }
                        }
                    }
                }

                if (!ret && ApCommon.Logger.IsDebugGuiEnabled)
                {
                    ApCommon.Logger.LogError($"Certificate has NOT been found for CN = {CN}");

                    if (null != collection)
                    {
                        ApCommon.Logger.LogInfo($"collection Count = {collection.Count}");
                    }
                    else
                    {
                        ApCommon.Logger.LogError("collection is NULL !!!");
                    }

                    if (null != fcollection)
                    {
                        ApCommon.Logger.LogInfo($"fcollection Count = {fcollection.Count}");

                        foreach (X509Certificate2 x509 in fcollection)
                        {
                            ApCommon.Logger.LogInfo($"x509.Subject = {x509.Subject}");

                            foreach (var ext in x509.Extensions)
                            {
                                if (ext is X509KeyUsageExtension)
                                {
                                    X509KeyUsageExtension keyExt = ext as X509KeyUsageExtension;

                                    ApCommon.Logger.LogInfo($"repudiation = '{(keyExt.KeyUsages & X509KeyUsageFlags.NonRepudiation).ToString()}'");
                                }
                            }

                            ApCommon.Logger.LogInfo("----------------------------");
                        }
                    }
                    else
                    {
                        ApCommon.Logger.LogError("fcollection is NULL !!!");
                    }
                }
            }
            finally
            {
                store.Dispose();
            }

            ApCommon.Logger.DebugMessageWithThreadId($"ExistCertificateNonRepudiation ended for : '{CN}' with result = '{ret}'");

            return ret;
        }

        public bool CheckCertificate(string keyName)
        {
            bool ret = false;

            try
            {
                X509Certificate2 myCert = GetX509Certificate2NonRepudiation(keyName);

                if (null == myCert)
                {
                    ApCommon.Logger.LogError($"not able to certificate for key name = '{keyName}'");
                    return false;
                }

#if NET48
                var privateKey = myCert.PrivateKey;
                RSACryptoServiceProvider rsaKey = myCert.PrivateKey as RSACryptoServiceProvider;
#else
                var privateKey = myCert.GetRSAPrivateKey();
                RSA rsaKey = privateKey;
#endif

                if (null == rsaKey)
                {
                    return false;
                }

                ret = true;
            }
            catch (Exception ex)
            {
                ApCommon.Logger.LogError(ex);
            }

            return ret;
        }
    }
}
