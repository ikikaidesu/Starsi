using MS.WindowsAPICodePack.Internal;
using steamParser.entities;
using steamParser.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.utilities
{
    public static class csvService
    {
        private static HashSet<Type> defaultTypes = new HashSet<Type>() { typeof(string), typeof(String), typeof(int), 
                                                                          typeof(enumSteamType), typeof(DateTime), typeof(bool), 
                                                                          typeof(int[]), typeof(string[]) };
        public static string serialize(object obj, bool isChildObject = false)
        {
            string result = "";

            PropertyInfo[] objProperties = new PropertyInfo[] { };


            Type objType1 = obj.GetType();
            if (objType1.IsArray)
            {
                Array objArray = (Array)obj;
                Type arrayObj = objArray.GetType().GetElementType();
                objProperties = arrayObj.GetProperties();

                foreach (var objElement in objArray)
                {
                    result += getStringData(objElement, objProperties);
                }

            }
            else
            {
                objProperties = obj.GetType().GetProperties();
                result += getStringData(obj, objProperties);
            }


            // удаляем последнюю не нужную точку с запятой
            if (isChildObject == false)
            {
                result = result.Remove(result.Length - 1, 1);
            }

            return result;
        }

        private static string getStringData(object obj, PropertyInfo[] objProperties)
        {
            string result = "";

            foreach (var property in objProperties)
            {
                string csvRow = "";
                Type objType = property.PropertyType;
                object objValue = property.GetValue(obj, null);
                if (defaultTypes.Contains(objType))
                {
                    if (objType.IsArray)
                    {
                        csvRow = getStringDataFromArray(objValue);
                    }
                    else
                    {
                        csvRow = objValue.ToString() + ";";
                    }
                }
                else
                {
                    if (objType.IsArray)
                    {
                        Type arrayObjType = objValue.GetType().GetElementType();
                        objProperties = arrayObjType.GetProperties();
                        foreach (var arrayObj in (Array)objValue)
                        {
                            csvRow += getStringData(objValue, objProperties);
                        }
                    }
                    else
                    {
                        csvRow += serialize(objValue, true);
                    }
                }

                result += csvRow;
            }
            return result;
        }

        private static string getStringDataFromArray(object objValue)
        {
            string csvRow = "";

            foreach (var arrayObj in (Array)objValue)
            {
                csvRow += arrayObj.ToString() + ",";
            }
            // удаляем запятую не нужную
            csvRow = csvRow.Remove(csvRow.Length - 1, 1);
            csvRow += ";";

            return csvRow;
        }
    }
}
