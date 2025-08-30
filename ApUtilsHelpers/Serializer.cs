using System;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace ApUtilsHelpers
{
    public class Serializer
    {
        public static OType ObjectFromBinaryArray<OType>(byte[] byteArray)
        {
            using (MemoryStream serializationStream = new MemoryStream(byteArray))
            {
                var serializer = new DataContractSerializer(typeof(OType));
                return (OType)serializer.ReadObject(serializationStream);
            }
        }

        public static byte[] ObjectToBinaryArray<OType>(OType data)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                var serializer = new DataContractSerializer(typeof(OType));
                serializer.WriteObject(memoryStream, data);
                return memoryStream.ToArray();
            }
        }

        public static TType ObjectFromStringASCII<TType>(string input)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(input);
            using (MemoryStream serializationStream = new MemoryStream(bytes))
            {
                var serializer = new DataContractSerializer(typeof(TType));
                return (TType)serializer.ReadObject(serializationStream);
            }
        }

        public static TType ObjectFromStringUTF8<TType>(string input)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            using (MemoryStream serializationStream = new MemoryStream(bytes))
            {
                var serializer = new DataContractSerializer(typeof(TType));
                return (TType)serializer.ReadObject(serializationStream);
            }
        }

        public static string ObjectToASCIIString<TType>(TType data)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                var serializer = new DataContractSerializer(typeof(TType));
                serializer.WriteObject(memoryStream, data);
                return Encoding.ASCII.GetString(memoryStream.ToArray());
            }
        }

        public static string ObjectToUTF8String<TType>(TType data)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                var serializer = new DataContractSerializer(typeof(TType));
                serializer.WriteObject(memoryStream, data);
                return Encoding.UTF8.GetString(memoryStream.ToArray());
            }
        }

        public static byte[] GetBytes(string str)
        {
            byte[] array = new byte[str.Length * 2];
            Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
            return array;
        }

        public static string GetString(byte[] bytes)
        {
            char[] array = new char[bytes.Length / 2];
            Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
            return new string(array);
        }

        public static string SerializeObjectToXmlString<T>(T item, bool useNamespaces = true)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            MemoryStream memoryStream = new MemoryStream();
            XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
            xmlTextWriter.Formatting = Formatting.Indented;
            if (useNamespaces)
            {
                XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
                xmlSerializerNamespaces.Add("", "");
                xmlSerializer.Serialize(xmlTextWriter, item, xmlSerializerNamespaces);
            }
            else
            {
                xmlSerializer.Serialize(xmlTextWriter, item);
            }
            string text = Encoding.UTF8.GetString(memoryStream.ToArray());
            string @string = Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble());
            if (text.StartsWith(@string))
            {
                text = text.Remove(0, @string.Length);
            }
            return text;
        }

        public static void SerializeToXmlFile<T>(T item, string filename, bool useNamespaces = true)
        {
            File.WriteAllText(filename, SerializeObjectToXmlString(item, useNamespaces));
        }

        public static void SerializeToXmlFileFormatted<T>(T item, string filename, bool useNamespaces = true)
        {
            string xml = SerializeObjectToXmlString(item, useNamespaces);
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xml);
            xmlDocument.Save(filename);
        }

        public static T DeserializeObjectFromXmlString<T>(string xml) where T : new()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            StringReader textReader = new StringReader(xml);
            return (T)xmlSerializer.Deserialize(textReader);
        }

        public static T DeserializeObjectFromXmlFile<T>(string filename) where T : new()
        {
            if (!File.Exists(filename))
            {
                throw new FileNotFoundException();
            }
            return DeserializeObjectFromXmlString<T>(File.ReadAllText(filename));
        }
    }
}

