using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.OData.UriParser;
using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using SqlDataType = ManagementMultimodeInstance.SqlDataType;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    /// <summary>
    /// Simple OData filter converter for interview data queries
    /// </summary>
    public class ODataFilterConverter : ODataConverterBase
    {
        /// <summary>
        /// Converts ODataQueryOptions filter to a list of SqlCondition objects
        /// </summary>
        public static List<SqlCondition> ConvertODataFilterToSqlConditions(ODataQueryOptions options, List<SelectedSearchableField> selectedSearchablefields = null)
        {
            AddFieldsMapping(selectedSearchablefields);

            var conditions = new List<SqlCondition>();

            if (options?.Filter?.FilterClause?.Expression != null)
            {
                ProcessFilterExpression(options.Filter.FilterClause.Expression, conditions);
            }

            return conditions;
        }

        private static void AddFieldsMapping(List<SelectedSearchableField> searchablefields)
        {
            if (searchablefields == null)
                return;

            foreach (var field in searchablefields)
            {
                var fieldtype = GetSearchTypeFromDataType((SqlDataType)field.Type);
                AddMapping(field.Name, field.Name, TableTypes.CFVariables, fieldtype);
            }
        }

        private static void ProcessFilterExpression(SingleValueNode expression, List<SqlCondition> conditions)
        {
            if (expression == null)
                return;

            switch (expression)
            {
                case BinaryOperatorNode binaryOperator:
                    if (binaryOperator.OperatorKind == BinaryOperatorKind.And || binaryOperator.OperatorKind == BinaryOperatorKind.Or)
                    {
                        ProcessFilterExpression(binaryOperator.Left, conditions);
                        ProcessFilterExpression(binaryOperator.Right, conditions);
                    }
                    else if (binaryOperator.Left.Kind == QueryNodeKind.In)
                    {
                        var condition = CreateConditionForOperator(binaryOperator.Left, FilterOperator.NotIn);
                        if (condition != null)
                            conditions.Add(condition);
                    }
                    else
                    {
                        var condition = CreateConditionFromBinaryOperator(binaryOperator);
                        if (condition != null)
                            conditions.Add(condition);
                    }
                    break;
                case SingleValueFunctionCallNode functionCall:
                    var funcCondition = CreateConditionFromFunctionCall(functionCall);
                    if (funcCondition != null)
                        conditions.Add(funcCondition);
                    break;

                default:
                    if (expression.Kind == QueryNodeKind.In)
                    {
                        var condition = CreateConditionForOperator(expression, FilterOperator.In);
                        if (condition != null)
                            conditions.Add(condition);
                    }
                    if (expression.Kind == QueryNodeKind.Convert)
                    {
                        var convertNode = (ConvertNode)expression;

                        ProcessFilterExpression(convertNode.Source, conditions);
                    }
                    break;
            }
        }

        private static SqlCondition CreateConditionForOperator(SingleValueNode expression, FilterOperator filterOperator)
        {
            var propertyName = ExtractPropertyName(expression);
            var valuesString = ExtractValues(expression);

            return !string.IsNullOrEmpty(propertyName) && !string.IsNullOrEmpty(valuesString)
                ? CreateSqlCondition(propertyName, filterOperator, valuesString)
                : null;
        }

        private static string ExtractPropertyName(QueryNode node)
        {
            if (node == null)
                return null;

            switch (node.Kind)
            {
                case QueryNodeKind.SingleValueOpenPropertyAccess:
                    var openPropNode = (SingleValueOpenPropertyAccessNode)node;
                    return openPropNode.Name;
                case QueryNodeKind.SingleValuePropertyAccess:
                    var propNode = (SingleValuePropertyAccessNode)node;
                    return propNode.Property?.Name;
                case QueryNodeKind.Convert:
                    var convertNode = (ConvertNode)node;
                    return ExtractPropertyName(convertNode.Source);
                case QueryNodeKind.BinaryOperator:
                    var binaryNode = (BinaryOperatorNode)node;
                    return ExtractPropertyName(binaryNode.Left);
                case QueryNodeKind.In:
                    var inNode = (InNode)node;
                    return ExtractPropertyName(inNode.Left);
                case QueryNodeKind.SingleValueFunctionCall:
                    var valueCastNode = (SingleValueFunctionCallNode)node;
                    return ExtractPropertyName(valueCastNode.Parameters.FirstOrDefault());
                // Add more cases as needed depending on the types you expect
                default:
                    return null;
            }
        }

        private static string ExtractValues(SingleValueNode expression)
        {
            switch (expression.Kind)
            {
                case QueryNodeKind.BinaryOperator:
                    var binaryNode = (BinaryOperatorNode)expression;
                    return ExtractValuesFromRight(binaryNode.Right);

                case QueryNodeKind.Convert:
                    var convertNode = (ConvertNode)expression;
                    return ExtractValues(convertNode.Source);

                case QueryNodeKind.In:
                    var inNode = (InNode)expression;
                    return ExtractValuesFromRight(inNode.Right);
                default:
                    return null;
            }
        }

        private static string ExtractValuesFromRight(QueryNode node)
        {
            switch (node.Kind)
            {
                case QueryNodeKind.CollectionConstant:
                    return ExtractValuesFromCollection(node);

                case QueryNodeKind.Constant:
                case QueryNodeKind.SingleValuePropertyAccess:
                case QueryNodeKind.Convert:
                    return ExtractValuesFromNode(node);

                default:
                    return node?.ToString();
            }
        }

        /// <summary>
        /// Creates a SqlCondition from a binary operator expression
        /// </summary>
        private static SqlCondition CreateConditionFromBinaryOperator(BinaryOperatorNode binaryOperator)
        {
            var propertyName = ExtractPropertyName(binaryOperator.Left);

            if (string.IsNullOrEmpty(propertyName))
                return null;

            FilterOperator filterOperator = binaryOperator.OperatorKind switch
            {
                BinaryOperatorKind.Equal => IsCollectionValue(binaryOperator.Right)
                    ? FilterOperator.In
                    : IsNullConstant(binaryOperator.Right)
                        ? FilterOperator.IsNullOrEmpty
                        : FilterOperator.Equal,

                BinaryOperatorKind.NotEqual => IsCollectionValue(binaryOperator.Right)
                    ? FilterOperator.NotIn
                    : FilterOperator.NotEqual,

                BinaryOperatorKind.GreaterThan => FilterOperator.Bigger,
                BinaryOperatorKind.GreaterThanOrEqual => FilterOperator.BiggerEqual,
                BinaryOperatorKind.LessThan => FilterOperator.Less,
                BinaryOperatorKind.LessThanOrEqual => FilterOperator.LessEqual,
                BinaryOperatorKind.Has => FilterOperator.Equal, // Optional: customize for enums
                _ => default
            };

            if (filterOperator == default)
                return null;

            string value = ExtractValuesFromNode(binaryOperator.Right);
            if (value == null && IsNullConstant(binaryOperator.Right))
                value = string.Empty;

            return value != null
                ? CreateSqlCondition(propertyName, filterOperator, value)
                : null;
        }

        private static bool IsNullConstant(QueryNode node)
        {
            if (node is ConstantNode constantNode)
            {
                return constantNode.Value == null;
            }

            if (node is ConvertNode convertNode && convertNode.Source is ConstantNode innerConstant)
            {
                return innerConstant.Value == null;
            }

            return false;
        }

        private static SqlCondition CreateConditionFromFunctionCall(SingleValueFunctionCallNode functionCall)
        {
            if (functionCall == null || functionCall.Parameters.Count() != 2)
                return null;

            var parameters = functionCall.Parameters.ToArray();

            var propertyName = ExtractPropertyName(parameters[0]);
            var value = ExtractValuesFromNode(parameters[1]);

            if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(value))
                return null;

            var functionName = functionCall.Name.ToLowerInvariant();

            return functionName switch
            {
                "contains" => CreateSqlCondition(propertyName, FilterOperator.Like, $"%{value}%"),
                "startswith" => CreateSqlCondition(propertyName, FilterOperator.Like, $"{value}%"),
                "endswith" => CreateSqlCondition(propertyName, FilterOperator.Like, $"%{value}"),
                _ => null
            };
        }

        private static string ExtractValuesFromNode(QueryNode node)
        {
            if (node == null)
                return null;

            switch (node.Kind)
            {
                case QueryNodeKind.CollectionConstant:
                    if (node is CollectionConstantNode collectionConstant)
                    {
                        return string.Join(",", collectionConstant.Collection.Select(c => FormatValue(c?.Value)));
                    }
                    break;

                case QueryNodeKind.Constant:
                    if (node is ConstantNode constant)
                    {
                        return FormatValue(constant.Value);
                    }
                    break;

                case QueryNodeKind.Convert:
                    if (node is ConvertNode convert)
                    {
                        return ExtractValuesFromNode(convert.Source);
                    }
                    break;

                case QueryNodeKind.SingleValueFunctionCall:
                    if (node is SingleValueFunctionCallNode functionCall)
                    {
                        return string.Join(",", functionCall.Parameters
                            .OfType<SingleValueNode>()
                            .Select(p => ExtractValuesFromNode(p)));
                    }
                    break;

                case QueryNodeKind.In:
                    if (node is InNode inNode)
                    {
                        return ExtractValuesFromNode(inNode.Right);
                    }
                    break;
            }

            return null;
        }

        private static string FormatValue(object value)
        {
            if (value is string str)
            {
                return $"{str}";
            }

            if (value is DateTime dt)
            {
                return $"{dt:yyyy-MM-ddTHH:mm:ssZ}";
            }

            if (value is DateTimeOffset dto)
            {
                return $"{dto:yyyy-MM-ddTHH:mm:ssZ}";
            }

            return value?.ToString();
        }

        private static bool IsCollectionValue(QueryNode node)
        {
            if (node is CollectionNode)
                return true;

            if (node is ConstantNode constantNode &&
                constantNode.Value is System.Collections.IEnumerable &&
                !(constantNode.Value is string))
                return true;

            string typeName = node?.GetType().Name;
            if (!string.IsNullOrEmpty(typeName) &&
                (typeName.Contains("Collection") || typeName == "InNode"))
                return true;

            return false;
        }

        private static string ExtractValuesFromCollection(QueryNode node)
        {
            var collectionNode = (CollectionConstantNode)node;

            if (collectionNode == null)
                return string.Empty;

            var items = collectionNode.Collection;

            if (items == null)
                return string.Empty;

            var values = new List<string>();
            foreach (var item in items)
            {
                if (item is ConstantNode cn)
                {
                    string valueStr = FormatValue(cn?.Value);

                    if (valueStr != null)
                        values.Add(valueStr);
                }
            }

            return string.Join(",", values);
        }

        private static SqlCondition CreateSqlCondition(string propertyName, FilterOperator filterOperator, string value)
        {
            ColumnMappingInfo columnInfo = TryGetColumnMapping(propertyName);

            var processedInfo = ProcessColumnMapping(
                columnInfo.TableType,
                columnInfo.DbColumnName,
                filterOperator,
                value,
                columnInfo.VariableType);

            var condition = new SqlCondition(
                processedInfo.Column,
                processedInfo.TableType,
                processedInfo.FilterOperator,
                processedInfo.Value,
                processedInfo.VariableType,
                processedInfo.IsNeedCast);

            return condition;
        }

        private static (string Column, TableTypes TableType, FilterOperator FilterOperator, string Value, VariableTypes VariableType, bool IsNeedCast) ProcessColumnMapping(
            TableTypes tableType,
            string columnName,
            FilterOperator filterOperator,
            string value,
            VariableTypes variableType)
        {
            switch (tableType)
            {
                case TableTypes.Interview:
                    {
                        if (columnName == "CallAttemptCount")
                        {
                            return (
                                Column: System.String.Format(
                                    "(ISNULL(CFinterview.CallAttemptCount,0){0}{1})",
                                    SqlCondition.GetOperatorString(filterOperator),
                                    SqlCondition.GetValueString(filterOperator, value, variableType)),
                                TableType: TableTypes.Expression | TableTypes.CFVariables,
                                FilterOperator: filterOperator,
                                Value: value,
                                VariableType: variableType,
                                IsNeedCast: false
                            );
                        }
                        break;
                    }
                case TableTypes.Call:
                    {
                        if (columnName == "CallState" && filterOperator == FilterOperator.NotIn)
                        {
                            return (
                                Column: System.String.Format(
                                     "(BvCall.CallState IS NULL OR BvCall.CallState {0}{1})",
                                    SqlCondition.GetOperatorString(filterOperator),
                                    SqlCondition.GetValueString(filterOperator, value, variableType)),
                                TableType: TableTypes.Expression | TableTypes.Call,
                                FilterOperator: filterOperator,
                                Value: value,
                                VariableType: variableType,
                                IsNeedCast: false
                            );
                        }
                        break;
                    }
                case TableTypes.ShiftType:
                {
                    if (filterOperator == FilterOperator.NotIn || filterOperator == FilterOperator.In)
                    {
                        var values = value.Split(',');

                        var expressions = values.Select(x =>
                        {
                            if (x == ((int)CallShiftType.AnyValid).ToString())
                                return $"( BvCall.ShiftTypeID <= 0 AND BvCall.ShiftTypeID != {(int)CallShiftType.None})";

                            return $"(BvCall.ShiftTypeID = {x})";
                        });
                        var expression = string.Join(" OR ", expressions);

                        if (filterOperator == FilterOperator.NotIn)
                            expression = $"NOT ({expression})";

                        return (
                            Column: $"({expression})",
                            TableType: TableTypes.Expression | TableTypes.Call,
                            FilterOperator: filterOperator,
                            Value: value,
                            VariableType: variableType,
                            IsNeedCast: false
                        );
                    }
                    break;
                }
            }

            bool isNeedCast = NeedsCastForOperation(variableType, filterOperator);

            var result = (
                Column: columnName,
                TableType: tableType,
                FilterOperator: filterOperator,
                Value: value,
                VariableType: variableType,
                IsNeedCast: isNeedCast
            );

            return result;
        }
    }
}
