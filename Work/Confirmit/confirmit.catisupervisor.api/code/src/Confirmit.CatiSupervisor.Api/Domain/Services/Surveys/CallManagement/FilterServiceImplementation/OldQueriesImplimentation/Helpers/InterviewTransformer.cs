using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    public static class InterviewDataConverter
    {
        private static DateTime? SafeConvertToDateTime(object value)
        {
            try
            {
                if (value == null || value is DBNull)
                    return null;

                if (value is DateTime dateTimeValue)
                    return dateTimeValue;

                if (value is string stringValue && !string.IsNullOrWhiteSpace(stringValue))
                {
                    if (DateTime.TryParse(stringValue, out DateTime result))
                        return result;
                }

                return Convert.ToDateTime(value);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        
        private static DateTimeOffset? SafeConvertToDateTimeOffset(object value)
        {
            try
            {
                var utcTime = SafeConvertToDateTime(value);
                if (utcTime == null)
                    return null;

                return new DateTimeOffset(utcTime.Value, TimeSpan.Zero);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private static object SafeConvertToEnum(Type enumType, object value, bool useNullAsDefault = false)
        {
            try
            {
                if (value == null || !enumType.IsEnum)
                    throw new ArgumentException("Invalid enum conversion.");

                var underlyingType = Enum.GetUnderlyingType(enumType);
                var convertedValue = Convert.ChangeType(value, underlyingType);

                if (Enum.IsDefined(enumType, convertedValue))
                {
                    return Enum.ToObject(enumType, convertedValue);
                }
                else
                {
                    return useNullAsDefault ? null : Enum.GetValues(enumType).GetValue(0);
                }
            }
            catch
            {
                return useNullAsDefault ? null : Enum.GetValues(enumType).GetValue(0);
            }
        }

        public static List<CallManagementInterviewsListItem> ConvertDataTableToInterviews(
            this DataTable dataTable
        )
        {
            List<CallManagementInterviewsListItem> result = new List<CallManagementInterviewsListItem>();

            var properties = typeof(InterviewsListItem)
                .GetProperties()
                .Where(p => p.Name != "Links")
                .ToDictionary(p => p.Name, p => p.PropertyType);

            foreach (DataRow row in dataTable.Rows)
            {
                var interview = new CallManagementInterviewsListItem
                {
                    Links = new NetCore.Rest.Resource.Links(),
                };

                foreach (DataColumn column in dataTable.Columns)
                {
                    string columnName = column.ColumnName;
                    object value = row[columnName];

                    if (value is DBNull)
                    {
                        value = null;
                    }

                    if (properties.ContainsKey(columnName))
                    {
                        var propType = properties[columnName];
                        var propInfo = typeof(CallManagementInterviewsListItem).GetProperty(columnName);

                        if (
                            propType.IsGenericType
                            && propType.GetGenericTypeDefinition() == typeof(Nullable<>)
                        )
                        {
                            if (value == null)
                            {
                                propInfo.SetValue(interview, null);
                            }
                            else
                            {
                                Type underlyingType = Nullable.GetUnderlyingType(propType);

                                if (underlyingType.IsEnum)
                                {
                                    propInfo.SetValue(
                                        interview,
                                        SafeConvertToEnum(underlyingType, value, true)
                                    );
                                }
                                else if (underlyingType == typeof(DateTime))
                                {
                                    propInfo.SetValue(interview, SafeConvertToDateTime(value));
                                }
                                else if (underlyingType == typeof(DateTimeOffset))
                                {
                                    propInfo.SetValue(interview, SafeConvertToDateTimeOffset(value));
                                }
                                else
                                {
                                    try
                                    {
                                        propInfo.SetValue(interview, Convert.ChangeType(value, underlyingType));
                                    }
                                    catch (Exception ex)
                                    {
                                        propInfo.SetValue(interview, null);
                                    }
                                }
                            }
                        }
                        else if (propType.IsEnum && value != null)
                        {
                            propInfo.SetValue(interview, SafeConvertToEnum(propType, value, false));
                        }
                        else if (value != null)
                        {
                            propInfo.SetValue(interview, Convert.ChangeType(value, propType));
                        }
                    }
                    else if(ConfirmitVariablesHelper.IsComfirmitVariableAlias(columnName))
                    {
                        var columnKey = ConfirmitVariablesHelper.ExtractNameFromConfirmitVariableAlias(columnName);
                        interview.Links[columnKey] = value;
                    }
                }
                result.Add(interview);
            }
            return result;
        }
    }
}
