#region Copyright

// 
// DotNetNuke® - http://www.dotnetnuke.com
// Copyright (c) 2002-2011
// by DotNetNuke Corporation
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated 
// documentation files (the "Software"), to deal in the Software without restriction, including without limitation 
// the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and 
// to permit persons to whom the Software is furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all copies or substantial portions 
// of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED 
// TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL 
// THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF 
// CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER 
// DEALINGS IN THE SOFTWARE.

#endregion

#region Usings

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

//using DotNetNuke.Entities;
//using DotNetNuke.Entities.Host;
//using DotNetNuke.Entities.Modules;
//using DotNetNuke.Services.Exceptions;
//using DotNetNuke.Services.Scheduling;

#endregion

namespace DataAcess
//   namespace DotNetNuke.Common.Utilities
{
    public class Null
    {
        public static short NullShort
        {
            get
            {
                return -1;
            }
        }

        public static int NullInteger
        {
            get
            {
                return -1;
            }
        }

        public static byte NullByte
        {
            get
            {
                return 255;
            }
        }

        public static float NullSingle
        {
            get
            {
                return float.MinValue;
            }
        }

        public static double NullDouble
        {
            get
            {
                return double.MinValue;
            }
        }

        public static decimal NullDecimal
        {
            get
            {
                return decimal.MinValue;
            }
        }

        public static DateTime NullDate
        {
            get
            {
                return DateTime.MinValue;
            }
        }

        public static string NullString
        {
            get
            {
                return "";
            }
        }

        public static bool NullBoolean
        {
            get
            {
                return false;
            }
        }

        public static Guid NullGuid
        {
            get
            {
                return Guid.Empty;
            }
        }

        //sets a field to an application encoded null value ( used in BLL layer )
        public static object SetNull(object objValue, object objField)
        {
            object returnValue = null;
            if (objValue == DBNull.Value)
            {
                if (objField is short)
                {
                    returnValue = NullShort;
                }
                else if (objField is byte)
                {
                    returnValue = NullByte;
                }
                else if (objField is int)
                {
                    returnValue = NullInteger;
                }
                else if (objField is float)
                {
                    returnValue = NullSingle;
                }
                else if (objField is double)
                {
                    returnValue = NullDouble;
                }
                else if (objField is decimal)
                {
                    returnValue = NullDecimal;
                }
                else if (objField is DateTime)
                {
                    returnValue = NullDate;
                }
                else if (objField is string)
                {
                    returnValue = NullString;
                }
                else if (objField is bool)
                {
                    returnValue = NullBoolean;
                }
                else if (objField is Guid)
                {
                    returnValue = NullGuid;
                }
                else //complex object
                {
                    returnValue = null;
                }
            }
            else //return value
            {
                returnValue = objValue;
            }
            return returnValue;
        }

        //sets a field to an application encoded null value ( used in BLL layer )
        public static object SetNull(PropertyInfo objPropertyInfo)
        {
            object returnValue = null;
            switch (objPropertyInfo.PropertyType.ToString())
            {
                case "System.Int16":
                    returnValue = NullShort;
                    break;
                case "System.Int32":
                case "System.Int64":
                    returnValue = NullInteger;
                    break;
                case "system.Byte":
                    returnValue = NullByte;
                    break;
                case "System.Single":
                    returnValue = NullSingle;
                    break;
                case "System.Double":
                    returnValue = NullDouble;
                    break;
                case "System.Decimal":
                    returnValue = NullDecimal;
                    break;
                case "System.DateTime":
                    returnValue = NullDate;
                    break;
                case "System.String":
                case "System.Char":
                    returnValue = NullString;
                    break;
                case "System.Boolean":
                    returnValue = NullBoolean;
                    break;
                case "System.Guid":
                    returnValue = NullGuid;
                    break;
                default:
                    //Enumerations default to the first entry
                    Type pType = objPropertyInfo.PropertyType;
                    if (pType.BaseType.Equals(typeof(Enum)))
                    {
                        Array objEnumValues = Enum.GetValues(pType);
                        Array.Sort(objEnumValues);
                        returnValue = Enum.ToObject(pType, objEnumValues.GetValue(0));
                    }
                    else //complex object
                    {
                        returnValue = null;
                    }
                    break;
            }
            return returnValue;
        }

        public static bool SetNullBoolean(object objValue)
        {
            bool retValue = NullBoolean;
            if (objValue != DBNull.Value)
            {
                retValue = Convert.ToBoolean(objValue);
            }
            return retValue;
        }

        public static DateTime SetNullDateTime(object objValue)
        {
            DateTime retValue = NullDate;
            if (objValue != DBNull.Value)
            {
                retValue = Convert.ToDateTime(objValue);
            }
            return retValue;
        }

        public static int SetNullInteger(object objValue)
        {
            int retValue = NullInteger;
            if (objValue != DBNull.Value)
            {
                retValue = Convert.ToInt32(objValue);
            }
            return retValue;
        }

        public static float SetNullSingle(object objValue)
        {
            float retValue = NullSingle;
            if (objValue != DBNull.Value)
            {
                retValue = Convert.ToSingle(objValue);
            }
            return retValue;
        }

        public static string SetNullString(object objValue)
        {
            string retValue = NullString;
            if (objValue != DBNull.Value)
            {
                retValue = Convert.ToString(objValue);
            }
            return retValue;
        }

        public static Guid SetNullGuid(object objValue)
        {
            Guid retValue = Guid.Empty;
            if ((!(objValue == DBNull.Value)) && !string.IsNullOrEmpty(objValue.ToString()))
            {
                retValue = new Guid(objValue.ToString());
            }
            return retValue;
        }

        //convert an application encoded null value to a database null value ( used in DAL )
        public static object GetNull(object objField, object objDBNull)
        {
            object returnValue = objField;
            if (objField == null)
            {
                returnValue = objDBNull;
            }
            else if (objField is byte)
            {
                if (Convert.ToByte(objField) == NullByte)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is short)
            {
                if (Convert.ToInt16(objField) == NullShort)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is int)
            {
                if (Convert.ToInt32(objField) == NullInteger)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is float)
            {
                if (Convert.ToSingle(objField) == NullSingle)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is double)
            {
                if (Convert.ToDouble(objField) == NullDouble)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is decimal)
            {
                if (Convert.ToDecimal(objField) == NullDecimal)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is DateTime)
            {
                //compare the Date part of the DateTime with the DatePart of the NullDate ( this avoids subtle time differences )
                if (Convert.ToDateTime(objField).Date == NullDate.Date)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is string)
            {
                if (objField == null)
                {
                    returnValue = objDBNull;
                }
                else
                {
                    if (objField.ToString() == NullString)
                    {
                        returnValue = objDBNull;
                    }
                }
            }
            else if (objField is bool)
            {
                if (Convert.ToBoolean(objField) == NullBoolean)
                {
                    returnValue = objDBNull;
                }
            }
            else if (objField is Guid)
            {
                if (((Guid)objField).Equals(NullGuid))
                {
                    returnValue = objDBNull;
                }
            }
            return returnValue;
        }

        //checks if a field contains an application encoded null value
        public static bool IsNull(object objField)
        {
            bool isNull = false;
            if (objField != null)
            {
                if (objField is int)
                {
                    isNull = objField.Equals(NullInteger);
                }
                else if (objField is short)
                {
                    isNull = objField.Equals(NullShort);
                }
                else if (objField is byte)
                {
                    isNull = objField.Equals(NullByte);
                }
                else if (objField is float)
                {
                    isNull = objField.Equals(NullSingle);
                }
                else if (objField is double)
                {
                    isNull = objField.Equals(NullDouble);
                }
                else if (objField is decimal)
                {
                    isNull = objField.Equals(NullDecimal);
                }
                else if (objField is DateTime)
                {
                    var objDate = (DateTime)objField;
                    isNull = objDate.Date.Equals(NullDate.Date);
                }
                else if (objField is string)
                {
                    isNull = objField.Equals(NullString);
                }
                else if (objField is bool)
                {
                    isNull = objField.Equals(NullBoolean);
                }
                else if (objField is Guid)
                {
                    isNull = objField.Equals(NullGuid);
                }
                else //complex object
                {
                    isNull = false;
                }
            }
            else
            {
                isNull = true;
            }
            return isNull;
        }
    }

    public class ObjectMappingInfo
    {
        public ObjectMappingInfo()
        {

        }

        //public ObjectMappingInfo();

        public string CacheByProperty { get; set; }
        //public string CacheKey { get; }
        public int CacheTimeOutMultiplier { get; set; }
        public Dictionary<string, string> ColumnNames { get; set; }
        public string ObjectType { get; set; }
        public string PrimaryKey { get; set; }
        public Dictionary<string, PropertyInfo> Properties { get; set; }
        public string TableName { get; set; }
    }
    public interface IHydratable
    {
        int KeyID { get; set; }

        void Fill(IDataReader dr);
    }

    
    public class CBO
    {
		#region "Private Constants"
		
        private const string defaultCacheByProperty = "ModuleID";
        private const int defaultCacheTimeOut = 20;
        private const string defaultPrimaryKey = "ItemID";

        private const string objectMapCacheKey = "ObjectMap_";
        private const string schemaCacheKey = "Schema_";

		#endregion

		
        private static object CreateObjectFromReader(Type objType, IDataReader dr, bool closeReader)
        {
            object objObject = null;
            bool isSuccess = Null.NullBoolean;
            bool canRead = true;

            if (closeReader)
            {
                canRead = false;
                //read datareader
                if (dr.Read())
                {
                    canRead = true;
                }
            }
            try
            {
                if (canRead)
                {
					//Create the Object
                    objObject = CreateObject(objType, false);

                    //hydrate the custom business object
                    FillObjectFromReader(objObject, dr);
                }
                isSuccess = true;
            }
            finally
            {
				//Ensure DataReader is closed
                if ((!isSuccess))
                {
                    closeReader = true;
                }
                CloseDataReader(dr, closeReader);
            }
            return objObject;
        }
        private static IDictionary<TKey, TValue> FillDictionaryFromReader<TKey, TValue>(string keyField, IDataReader dr, IDictionary<TKey, TValue> objDictionary)
        {
            TValue objObject;
            TKey keyValue = default(TKey);
            try
            {
                //iterate datareader
                while (dr.Read())
                {
					//Create the Object
                    objObject = (TValue) CreateObjectFromReader(typeof (TValue), dr, false);
                    if (keyField == "KeyID" && objObject is IHydratable)
                    {
						//Get the value of the key field from the KeyID
                        keyValue = (TKey) Null.SetNull(((IHydratable) objObject).KeyID, keyValue);
                    }
                    else
                    {
						//Get the value of the key field from the DataReader
                        if (typeof (TKey).Name == "Int32" && dr[keyField].GetType().Name == "Decimal")
                        {
                            keyValue = (TKey) Null.SetNull(dr[keyField], keyValue);
                        }
                        else if (typeof (TKey).Name.ToLower() == "string" && dr[keyField].GetType().Name.ToLower() == "dbnull")
                        {
                            keyValue = (TKey) Null.SetNull(dr[keyField], "");
                        }
                        else
                        {
                            keyValue = (TKey) Null.SetNull(dr[keyField], keyValue);
                        }
                    }
					//add to dictionary
                    if (objObject != null)
                    {
                        objDictionary[keyValue] = objObject;
                    }
                }
            }
            finally
            {
				//Ensure DataReader is closed
                CloseDataReader(dr, true);
            }
			
            //Return the dictionary
            return objDictionary;
        }

     
        private static IList FillListFromReader(Type objType, IDataReader dr, IList objList, bool closeReader)
        {
            object objObject;
            bool isSuccess = Null.NullBoolean;
            try
            {
                //iterate datareader
                while (dr.Read())
                {
					//Create the Object
                    objObject = CreateObjectFromReader(objType, dr, false);
					//add to collection
                    objList.Add(objObject);
                }
                isSuccess = true;
            }
            finally
            {
				//Ensure DataReader is closed
                if ((!isSuccess))
                {
                    closeReader = true;
                }
                CloseDataReader(dr, closeReader);
            }
            return objList;
        }

		/// -----------------------------------------------------------------------------
		/// <summary>
		/// FillListFromReader fills a list of objects of a specified type
		/// from a DataReader
		/// </summary>
		/// <param name="dr">The IDataReader to use to fill the objects</param>
		/// <param name="objList">The List to Fill</param>
		/// <param name="closeReader">A flag that indicates whether the DataReader should be closed</param>
		/// <returns>A List of objects (TItem)</returns>
		/// <remarks></remarks>
		/// <history>
		/// 	[cnurse]	11/30/2007	Created
		/// </history>
		/// -----------------------------------------------------------------------------
        private static IList<TItem> FillListFromReader<TItem>(IDataReader dr, IList<TItem> objList, bool closeReader)
        {
            TItem objObject;
            bool isSuccess = Null.NullBoolean;
            try
            {
				//iterate datareader
                while (dr.Read())
                {
					//Create the Object
                    objObject = (TItem) CreateObjectFromReader(typeof (TItem), dr, false);
					//add to collection
                    objList.Add(objObject);
                }
                isSuccess = true;
            }
            finally
            {
				//Ensure DataReader is closed
                if ((!isSuccess))
                {
                    closeReader = true;
                }
                CloseDataReader(dr, closeReader);
            }
            return objList;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillObjectFromReader fills an object from the provided DataReader.  If the object 
        /// implements the IHydratable interface it will use the object's IHydratable.Fill() method.
        /// Otherwise, it will use reflection to fill the object.
        /// </summary>
        /// <param name="objObject">The object to fill</param>
        /// <param name="dr">The DataReader</param>
        /// <history>
        /// 	[cnurse]	11/30/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static void FillObjectFromReader(object objObject, IDataReader dr)
        {
            try
            {
				//Determine if object is IHydratable
                if (objObject is IHydratable)
                {
					//Use IHydratable's Fill
                    var objHydratable = objObject as IHydratable;
                    if (objHydratable != null)
                    {
                        objHydratable.Fill(dr);
                    }
                }
                else
                {
					//Use Reflection
                    HydrateObject(objObject, dr);
                }
            }
            catch (IndexOutOfRangeException iex)
            {
                ////Call to GetOrdinal is being made with a bad column name
                //if (Host.ThrowCBOExceptions)
                //{
                //    throw new ObjectHydrationException("Error Reading DataReader", iex, objObject.GetType(), dr);
                //}
                //else
                //{
                //    Exceptions.LogException(iex);
                //}
            }
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// HydrateObject uses reflection to hydrate an object.
        /// </summary>
        /// <param name="hydratedObject">The object to Hydrate</param>
        /// <param name="dr">The IDataReader that contains the columns of data for the object</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static void HydrateObject(object hydratedObject, IDataReader dr)
        {
            PropertyInfo objPropertyInfo = null;
            Type propType = null;
            object coloumnValue;
            Type objDataType;
            int intIndex;
            //get cached object mapping for type
            ObjectMappingInfo objMappingInfo = GetObjectMapping(hydratedObject.GetType());
            //if (hydratedObject is BaseEntityInfo && !(hydratedObject is ScheduleItem))
            //{
            //    //Call the base classes fill method to populate base class properties
            //    ((BaseEntityInfo) hydratedObject).FillBaseProperties(dr);
            //}
            //fill object with values from datareader
            for (intIndex = 0; intIndex <= dr.FieldCount - 1; intIndex++)
            {
				//If the Column matches a Property in the Object Map's PropertyInfo Dictionary
                if (objMappingInfo.Properties.TryGetValue(dr.GetName(intIndex).ToUpperInvariant(), out objPropertyInfo))
                {
					//Get its type
                    propType = objPropertyInfo.PropertyType;
                    //If property can be set
                    if (objPropertyInfo.CanWrite)
                    {
						//Get the Data Value from the data reader
                        coloumnValue = dr.GetValue(intIndex);
                        //Get the Data Value's type
                        objDataType = coloumnValue.GetType();
                        if (coloumnValue == null || coloumnValue == DBNull.Value)
                        {
                            //set property value to Null
                            objPropertyInfo.SetValue(hydratedObject, Null.SetNull(objPropertyInfo), null);
                        }
                        else if (propType.Equals(objDataType))
                        {
							//Property and data objects are the same type
                            objPropertyInfo.SetValue(hydratedObject, coloumnValue, null);
                        }
                        else
                        {
							//business object info class member data type does not match datareader member data type
							//need to handle enumeration conversions differently than other base types
                            if (propType.BaseType.Equals(typeof (Enum)))
                            {
								//check if value is numeric and if not convert to integer ( supports databases like Oracle )
                                if (Regex.IsMatch(coloumnValue.ToString(), "^\\d+$"))
                                {
                                    objPropertyInfo.SetValue(hydratedObject, Enum.ToObject(propType, Convert.ToInt32(coloumnValue)), null);
                                }
                                else
                                {
                                    objPropertyInfo.SetValue(hydratedObject, Enum.ToObject(propType, coloumnValue), null);
                                }
                            }
                            else if (propType == typeof (Guid))
                            {
								//guid is not a datatype common across all databases ( ie. Oracle )
                                objPropertyInfo.SetValue(hydratedObject, Convert.ChangeType(new Guid(coloumnValue.ToString()), propType), null);
                            }
                            else if (propType == typeof (Version))
                            {
                                objPropertyInfo.SetValue(hydratedObject, new Version(coloumnValue.ToString()), null);
                            }
                            else if (coloumnValue is IConvertible)
                            {
                                objPropertyInfo.SetValue(hydratedObject, Convert.ChangeType(coloumnValue, propType), null);
                            }
                            else
                            {
                                // try explicit conversion
                                objPropertyInfo.SetValue(hydratedObject, coloumnValue, null);
                            }
                        }
                    }
                }
            }
        }

		
		#region "Object Mapping Helper Methods"

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetCacheByProperty gets the name of the Property that the object is cached by.
        /// For most modules this would be the "ModuleID".  In the core Tabs are cached 
        /// by "PortalID" and Modules are cached by "TabID".
        /// </summary>
        /// <param name="objType">The type of the business object</param>
        /// <returns>The name of the Property</returns>
        /// <history>
        /// 	[cnurse]	11/30/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static string GetCacheByProperty(Type objType)
        {
            string cacheProperty = defaultCacheByProperty;
            return cacheProperty;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetCacheTimeOutMultiplier gets the multiplier to use in the sliding cache 
        /// expiration.  This value is multiplier by the Host Performance setting, which
        /// in turn can be set by the Host Account.
        /// </summary>
        /// <param name="objType">The type of the business object</param>
        /// <returns>The timeout expiry multiplier</returns>
        /// <history>
        /// 	[cnurse]	12/01/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static int GetCacheTimeOutMultiplier(Type objType)
        {
            int cacheTimeOut = defaultCacheTimeOut;
            return cacheTimeOut;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetColumnName gets the name of the Database Column that maps to the property.
        /// </summary>
        /// <param name="objProperty">The proeprty of the business object</param>
        /// <returns>The name of the Database Column</returns>
        /// <history>
        /// 	[cnurse]	12/02/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static string GetColumnName(PropertyInfo objProperty)
        {
            string columnName = objProperty.Name;
            return columnName;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetObjectMapping gets an instance of the ObjectMappingInfo class for the type.
        /// This is cached using a high priority as reflection is expensive.
        /// </summary>
        /// <param name="objType">The type of the business object</param>
        /// <returns>An ObjectMappingInfo object representing the mapping for the object</returns>
        /// <history>
        /// 	[cnurse]	12/01/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static ObjectMappingInfo GetObjectMapping(Type objType)
        {
            //string cacheKey = objectMapCacheKey + objType.FullName;
            //var objMap = (ObjectMappingInfo) DataCache.GetCache(cacheKey);
            //if (objMap == null)
            //{
            //    //Create an ObjectMappingInfo instance
            //    objMap = new ObjectMappingInfo();
            //    objMap.ObjectType = objType.FullName;
            //    //Reflect on class to create Object Map
            //    objMap.PrimaryKey = GetPrimaryKey(objType);
            //    objMap.TableName = GetTableName(objType);
            //    //Iterate through the objects properties and add each one to the ObjectMappingInfo's Properties Dictionary 
            //    foreach (PropertyInfo objProperty in objType.GetProperties())
            //    {
            //        objMap.Properties.Add(objProperty.Name.ToUpperInvariant(), objProperty);
            //        objMap.ColumnNames.Add(objProperty.Name.ToUpperInvariant(), GetColumnName(objProperty));
            //    }
            //    //Persist to Cache
            //    DataCache.SetCache(cacheKey, objMap);
            //}
			
            //Return Object Map

            var objMap = new ObjectMappingInfo();
            objMap.ObjectType = objType.FullName;
            objMap.CacheByProperty = "abc";
            objMap.Properties = new Dictionary<string, PropertyInfo>();
            objMap.ColumnNames = new Dictionary<string, string>();
            //Reflect on class to create Object Map
            objMap.PrimaryKey = GetPrimaryKey(objType);
            objMap.TableName = GetTableName(objType);
            //Iterate through the objects properties and add each one to the ObjectMappingInfo's Properties Dictionary 
            foreach (PropertyInfo objProperty in objType.GetProperties())
            {
                objMap.Properties.Add(objProperty.Name.ToUpperInvariant(), objProperty);
                objMap.ColumnNames.Add(objProperty.Name.ToUpperInvariant(), GetColumnName(objProperty));
            }
            //Persist to Cache
            //DataCache.SetCache(cacheKey, objMap);

            return objMap;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetPrimaryKey gets the Primary Key property
        /// </summary>
        /// <param name="objType">The type of the business object</param>
        /// <returns>The name of the Primary Key property</returns>
        /// <history>
        /// 	[cnurse]	12/01/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static string GetPrimaryKey(Type objType)
        {
            string primaryKey = defaultPrimaryKey;
            return primaryKey;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetTableName gets the name of the Database Table that maps to the object.
        /// </summary>
        /// <param name="objType">The type of the business object</param>
        /// <returns>The name of the Database Table</returns>
        /// <history>
        /// 	[cnurse]	11/30/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        private static string GetTableName(Type objType)
        {
            string tableName = string.Empty;
            //If no attrubute then use Type Name
            if (string.IsNullOrEmpty(tableName))
            {
                tableName = objType.Name;
                if (tableName.EndsWith("Info"))
                {
					//Remove Info ending
                    tableName.Replace("Info", string.Empty);
                }
            }
            //Check if there is an object qualifier
            //if (!string.IsNullOrEmpty(Config.GetSetting("ObjectQualifier")))
            //{
            //    tableName = Config.GetSetting("ObjectQualifier") + tableName;
            //}
            return tableName;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// CloneObject clones an object
        /// </summary>
        /// <param name="objObject">The Object to Clone</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object CloneObject(object objObject)
        {
            try
            {
                Type objType = objObject.GetType();
                object objNewObject = Activator.CreateInstance(objType);
                //get cached object mapping for type
                ObjectMappingInfo objMappingInfo = GetObjectMapping(objType);
                foreach (KeyValuePair<string, PropertyInfo> kvp in objMappingInfo.Properties)
                {
                    PropertyInfo objProperty = kvp.Value;
                    if (objProperty.CanWrite)
                    {
                        //Check if property is ICloneable
                        var objPropertyClone = objProperty.GetValue(objObject, null) as ICloneable;
                        if (objPropertyClone == null)
                        {
                            objProperty.SetValue(objNewObject, objProperty.GetValue(objObject, null), null);
                        }
                        else
                        {
                            objProperty.SetValue(objNewObject, objPropertyClone.Clone(), null);
                        }
                        //Check if Property is IEnumerable
                        var enumerable = objProperty.GetValue(objObject, null) as IEnumerable;
                        if (enumerable != null)
                        {
                            var list = objProperty.GetValue(objNewObject, null) as IList;
                            if (list != null)
                            {
                                foreach (object obj in enumerable)
                                {
                                    list.Add(CloneObject(obj));
                                }
                            }
                            var dic = objProperty.GetValue(objNewObject, null) as IDictionary;
                            if (dic != null)
                            {
                                foreach (DictionaryEntry de in enumerable)
                                {
                                    dic.Add(de.Key, CloneObject(de.Value));
                                }
                            }
                        }
                    }
                }
                return objNewObject;
            }
            catch (Exception exc)
            {
                //Exceptions.LogException(exc);
                return null;
            }
        }

		#endregion

		#region "CloseDataReader"

        public static void CloseDataReader(IDataReader dr, bool closeReader)
        {
			//close datareader
            if (dr != null && closeReader)
            {
                dr.Close();
            }
        }

		#endregion

		#region "Create Object"

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// CreateObject creates a new object of Type TObject.
        /// </summary>
        /// <typeparam name="TObject">The type of object to create.</typeparam>
        /// <remarks>This overload does not initialise the object</remarks>
        /// <history>
        /// 	[cnurse]	11/30/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static TObject CreateObject<TObject>()
        {
            return (TObject) CreateObject(typeof (TObject), false);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// CreateObject creates a new object of Type TObject.
        /// </summary>
        /// <typeparam name="TObject">The type of object to create.</typeparam>
        /// <param name="initialise">A flag that indicates whether to initialise the
        /// object.</param>
        /// <history>
        /// 	[cnurse]	11/30/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static TObject CreateObject<TObject>(bool initialise)
        {
            return (TObject) CreateObject(typeof (TObject), initialise);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// CreateObject creates a new object.
        /// </summary>
        /// <param name="objType">The type of object to create.</param>
        /// <param name="initialise">A flag that indicates whether to initialise the
        /// object.</param>
        /// <history>
        /// 	[cnurse]	11/30/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object CreateObject(Type objType, bool initialise)
        {
            object objObject = Activator.CreateInstance(objType);

            if (initialise)
            {
                InitializeObject(objObject);
            }
            return objObject;
        }
		
		#endregion

		#region "DeserializeObject"

        public static TObject DeserializeObject<TObject>(string fileName)
        {
            return DeserializeObject<TObject>(XmlReader.Create(new FileStream(fileName, FileMode.Open, FileAccess.Read)));
        }

        public static TObject DeserializeObject<TObject>(XmlDocument document)
        {
            return DeserializeObject<TObject>(XmlReader.Create(new StringReader(document.OuterXml)));
        }

        public static TObject DeserializeObject<TObject>(Stream stream)
        {
            return DeserializeObject<TObject>(XmlReader.Create(stream));
        }

        public static TObject DeserializeObject<TObject>(TextReader reader)
        {
            return DeserializeObject<TObject>(XmlReader.Create(reader));
        }

        public static TObject DeserializeObject<TObject>(XmlReader reader)
        {
			//First Create the Object
            var objObject = CreateObject<TObject>(true);
            //Try to cast the Object as IXmlSerializable
            var xmlSerializableObject = objObject as IXmlSerializable;
            if (xmlSerializableObject == null)
            {
				//Use XmlSerializer
                var serializer = new XmlSerializer(objObject.GetType());
                objObject = (TObject) serializer.Deserialize(reader);
            }
            else
            {
				//Use XmlReader
                xmlSerializableObject.ReadXml(reader);
            }
            return objObject;
        }
		
		#endregion

		#region "FillCollection"

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillCollection fills a Collection of objects from a DataReader
        /// </summary>
        /// <param name="dr">The Data Reader</param>
        /// <param name="objType">The type of the Object</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static ArrayList FillCollection(IDataReader dr, Type objType)
        {
            return (ArrayList) FillListFromReader(objType, dr, new ArrayList(), true);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillCollection fills a Collection of objects from a DataReader
        /// </summary>
        /// <param name="dr">The Data Reader</param>
        /// <param name="objType">The type of the Object</param>
        /// <param name="closeReader">Flag that indicates whether the Data Reader should be closed.</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static ArrayList FillCollection(IDataReader dr, Type objType, bool closeReader)
        {
            return (ArrayList) FillListFromReader(objType, dr, new ArrayList(), closeReader);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillCollection fills a Collection of objects from a DataReader
        /// </summary>
        /// <param name="dr">The Data Reader</param>
        /// <param name="objType">The type of the Object</param>
        /// <param name="objToFill">An IList to fill</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static IList FillCollection(IDataReader dr, Type objType, ref IList objToFill)
        {
            return FillListFromReader(objType, dr, objToFill, true);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillCollection fills a Collection of objects from a DataReader
        /// </summary>
        /// <typeparam name="TItem">The type of object</typeparam>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static List<TItem> FillCollection<TItem>(IDataReader dr)
        {
            return (List<TItem>) FillListFromReader(dr, new List<TItem>(), true);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillCollection fills a Collection of objects from a DataReader
        /// </summary>
        /// <typeparam name="TItem">The type of object</typeparam>
        /// <param name="objToFill">The List to fill</param>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static IList<TItem> FillCollection<TItem>(IDataReader dr, ref IList<TItem> objToFill)
        {
            return FillListFromReader(dr, objToFill, true);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillCollection fills a List of objects from a DataReader
        /// </summary>
        /// <typeparam name="TItem">The type of the Object</typeparam>
        /// <param name="objToFill">The List to fill</param>
        /// <param name="dr">The Data Reader</param>
        /// <param name="closeReader">A flag that indicates whether the DataReader should be closed</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static IList<TItem> FillCollection<TItem>(IDataReader dr, IList<TItem> objToFill, bool closeReader)
        {
            return FillListFromReader(dr, objToFill, closeReader);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Generic version of FillCollection fills a List custom business object of a specified type 
        /// from the supplied DataReader
        /// </summary>
        /// <param name="dr">The IDataReader to use to fill the object</param>
        /// <param name="objType">The type of the Object</param>
        /// <param name="totalRecords">The total No of records</param>
        /// <returns>A List of custom business objects</returns>
        /// <remarks></remarks>
        /// <history>
        /// 	[cnurse]	01/28/2008	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static ArrayList FillCollection(IDataReader dr, ref Type objType, ref int totalRecords)
        {
            var objFillCollection = (ArrayList) FillListFromReader(objType, dr, new ArrayList(), false);
            //try
            //{
            //    if (dr.NextResult())
            //    {
            //        //Get the total no of records from the second result
            //        totalRecords = Globals.GetTotalRecords(ref dr);
            //    }
            //}
            //catch (Exception exc)
            //{
            //    //Exceptions.LogException(exc);
            //}
            //finally
            //{
            //    //Ensure DataReader is closed
            //    CloseDataReader(dr, true);
            //}
            return objFillCollection;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// Generic version of FillCollection fills a List custom business object of a specified type 
        /// from the supplied DataReader
        /// </summary>
        /// <typeparam name="T">The type of the business object</typeparam>
        /// <param name="dr">The IDataReader to use to fill the object</param>
        /// <param name="totalRecords"></param>
        /// <returns>A List of custom business objects</returns>
        /// <remarks></remarks>
        /// <history>
        /// 	[cnurse]	10/10/2005	Created
        /// </history>
        /// -----------------------------------------------------------------------------
   #endregion

		#region "FillDictionary"

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillDictionary fills a Dictionary of objects from a DataReader
        /// </summary>
        /// <typeparam name="TItem">The value for the Dictionary Item</typeparam>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static IDictionary<int, TItem> FillDictionary<TItem>(IDataReader dr) where TItem : IHydratable
        {
            return FillDictionaryFromReader("KeyID", dr, new Dictionary<int, TItem>());
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillDictionary fills a Dictionary of objects from a DataReader
        /// </summary>
        /// <typeparam name="TItem">The value for the Dictionary Item</typeparam>
        /// <param name="objToFill">The Dictionary to fill</param>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static IDictionary<int, TItem> FillDictionary<TItem>(IDataReader dr, ref IDictionary<int, TItem> objToFill) where TItem : IHydratable
        {
            return FillDictionaryFromReader("KeyID", dr, objToFill);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillDictionary fills a Dictionary of objects from a DataReader
        /// </summary>
        /// <typeparam name="TKey">The key for the Dictionary</typeparam>
        /// <typeparam name="TValue">The value for the Dictionary Item</typeparam>
        /// <param name="keyField">The key field used for the Key</param>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static Dictionary<TKey, TValue> FillDictionary<TKey, TValue>(string keyField, IDataReader dr)
        {
            return (Dictionary<TKey, TValue>) FillDictionaryFromReader(keyField, dr, new Dictionary<TKey, TValue>());
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillDictionary fills a Dictionary of objects from a DataReader
        /// </summary>
        /// <typeparam name="TKey">The key for the Dictionary</typeparam>
        /// <typeparam name="TValue">The value for the Dictionary Item</typeparam>
        /// <param name="keyField">The key field used for the Key</param>
        /// <param name="objDictionary">The Dictionary to fill</param>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static Dictionary<TKey, TValue> FillDictionary<TKey, TValue>(string keyField, IDataReader dr, IDictionary<TKey, TValue> objDictionary)
        {
            return (Dictionary<TKey, TValue>) FillDictionaryFromReader(keyField, dr, objDictionary);
        }
		
		#endregion

		#region "FillObject"

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillObject fills an object from a DataReader
        /// </summary>
        /// <typeparam name="TObject">The type of the object</typeparam>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static TObject FillObject<TObject>(IDataReader dr)
        {
            return (TObject) CreateObjectFromReader(typeof (TObject), dr, true);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillObject fills an object from a DataReader
        /// </summary>
        /// <typeparam name="TObject">The type of the object</typeparam>
        /// <param name="dr">The Data Reader</param>
        /// <param name="closeReader">A flag that indicates the reader should be closed</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static TObject FillObject<TObject>(IDataReader dr, bool closeReader)
        {
            return (TObject) CreateObjectFromReader(typeof (TObject), dr, closeReader);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillObject fills an object from a DataReader
        /// </summary>
        /// <param name="dr">The Data Reader</param>
        /// <param name="objType">The type of the object</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object FillObject(IDataReader dr, Type objType)
        {
            return CreateObjectFromReader(objType, dr, true);
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillObject fills an object from a DataReader
        /// </summary>
        /// <param name="dr">The Data Reader</param>
        /// <param name="objType">The type of the object</param>
        /// <param name="closeReader">A flag that indicates the reader should be closed</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Documented
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object FillObject(IDataReader dr, Type objType, bool closeReader)
        {
            return CreateObjectFromReader(objType, dr, closeReader);
        }
		
		#endregion

        public static IQueryable<TItem> FillQueryable<TItem>(IDataReader dr)
        {
            return FillListFromReader(dr, new List<TItem>(), true).AsQueryable();
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// FillSortedList fills a SortedList of objects from a DataReader
        /// </summary>
        /// <typeparam name="TKey">The key for the SortedList</typeparam>
        /// <typeparam name="TValue">The value for the SortedList Item</typeparam>
        /// <param name="keyField">The key field used for the Key</param>
        /// <param name="dr">The Data Reader</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static SortedList<TKey, TValue> FillSortedList<TKey, TValue>(string keyField, IDataReader dr)
        {
            return (SortedList<TKey, TValue>) FillDictionaryFromReader(keyField, dr, new SortedList<TKey, TValue>());
        }
		


        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetCachedObject gets an object from the Cache
        /// </summary>
        /// <typeparam name="TObject">The type of th object to fetch</typeparam>
        /// <param name="cacheItemArgs">A CacheItemArgs object that provides parameters to manage the
        /// cache AND to fetch the item if the cache has expired</param>
        /// <param name="cacheItemExpired">A CacheItemExpiredCallback delegate that is used to repopulate
        /// the cache if the item has expired</param>
        /// <history>
        /// 	[cnurse]	01/13/2008	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        //public static TObject GetCachedObject<TObject>(CacheItemArgs cacheItemArgs, CacheItemExpiredCallback cacheItemExpired)
        //{
        //    return DataCache.GetCachedData<TObject>(cacheItemArgs, cacheItemExpired);
        //}

        //public static TObject GetCachedObject<TObject>(CacheItemArgs cacheItemArgs, CacheItemExpiredCallback cacheItemExpired, bool saveInDictionary)
        //{
        //    return DataCache.GetCachedData<TObject>(cacheItemArgs, cacheItemExpired);//, saveInDictionary);
        //}
	
		#region "GetProperties"

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetProperties gets a Dictionary of the Properties for an object
        /// </summary>
        /// <typeparam name="TObject">The type of the object</typeparam>
        /// <history>
        /// 	[cnurse]	01/17/2008	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static Dictionary<string, PropertyInfo> GetProperties<TObject>()
        {
            return GetObjectMapping(typeof (TObject)).Properties;
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// GetProperties gets a Dictionary of the Properties for an object
        /// </summary>
        /// <param name="objType">The type of the object</param>
        /// <history>
        /// 	[cnurse]	01/17/2008	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static Dictionary<string, PropertyInfo> GetProperties(Type objType)
        {
            return GetObjectMapping(objType).Properties;
        }
		
		#endregion

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// InitializeObject initialises all the properties of an object to their 
        /// Null Values.
        /// </summary>
        /// <param name="objObject">The object to Initialise</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static void InitializeObject(object objObject)
        {
			//initialize properties
            foreach (PropertyInfo objPropertyInfo in GetObjectMapping(objObject.GetType()).Properties.Values)
            {
                if (objPropertyInfo.CanWrite)
                {
                    objPropertyInfo.SetValue(objObject, Null.SetNull(objPropertyInfo), null);
                }
            }
        }

        /// -----------------------------------------------------------------------------
        /// <summary>
        /// InitializeObject initialises all the properties of an object to their 
        /// Null Values.
        /// </summary>
        /// <param name="objObject">The object to Initialise</param>
        /// <param name="objType">The type of the object</param>
        /// <history>
        /// 	[cnurse]	11/29/2007	Created
        /// </history>
        /// -----------------------------------------------------------------------------
        public static object InitializeObject(object objObject, Type objType)
        {
			//initialize properties
            foreach (PropertyInfo objPropertyInfo in GetObjectMapping(objType).Properties.Values)
            {
                if (objPropertyInfo.CanWrite)
                {
                    objPropertyInfo.SetValue(objObject, Null.SetNull(objPropertyInfo), null);
                }
            }
            return objObject;
        }

	

        [Obsolete("Obsolete in DotNetNuke 5.0.  Replaced by GetProperties(Of TObject)() ")]
        public static ArrayList GetPropertyInfo(Type objType)
        {
            var arrProperties = new ArrayList();

            //get cached object mapping for type
            ObjectMappingInfo objMappingInfo = GetObjectMapping(objType);

            arrProperties.AddRange(objMappingInfo.Properties.Values);

            return arrProperties;
        }

      
	
    }
}
