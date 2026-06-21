using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq.Expressions;
using System.Data.Linq;
using System.Data.Common;
using System.Data.SqlClient;


    public static class LinqQuery
    {
        public static Expression<Func<T, bool>> ConditionTrue<T>() { return f => true; }

        public static Expression<Func<T, bool>> ConditionFalse<T>() { return f => false; }

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expression1, Expression<Func<T, bool>> expression2)
        {

            var invokedExpression = Expression.Invoke(expression2, expression1.Parameters.Cast<Expression>());

            return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expression1.Body, invokedExpression), expression1.Parameters);

        }


        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expression1, Expression<Func<T, bool>> expression2)
        {

            var invokedExpression = Expression.Invoke(expression2, expression1.Parameters.Cast<Expression>());

            return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(expression1.Body, invokedExpression), expression1.Parameters);

        }

        //public static IMultipleResults MutlipleQuery(IQueryable[] queries)
        //{
        //    var context = Library.DLinqHelper.DataContext;
        //    var commandList = new List<DbCommand>();

        //    foreach (IQueryable query in queries)
        //    {
        //        var command = context.GetCommand(query);
        //        commandList.Add(command);
        //        Library.DLinqHelper.DataContext.Log.WriteLine(command.CommandText);
        //        foreach (var obj in command.Parameters)
        //        {
        //            var para = obj as System.Data.SqlClient.SqlParameter;
        //            Library.DLinqHelper.DataContext.Log.WriteLine("-- {0}: {1} {2} (Size = {3}; Prec = {4}; Scale = {5}) [{6}]",para.ParameterName,para.Direction,para.DbType,para.Size,para.Precision,para.Scale,para.Value);
        //        }
        //        Library.DLinqHelper.DataContext.Log.WriteLine("Mode : MutlipleQuery");
        //        Library.DLinqHelper.DataContext.Log.WriteLine();
        //    }

        //    SqlCommand batchCommand = CombineCommands(commandList);
        //    batchCommand.Connection = context.Connection as SqlConnection;

        //    DbDataReader dr = null;

        //    if (batchCommand.Connection.State == System.Data.ConnectionState.Closed)
        //    {
        //        batchCommand.Connection.Open();
        //        dr = batchCommand.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        //    }
        //    else
        //    {
        //        dr = batchCommand.ExecuteReader();
        //    }

        //    IMultipleResults mr = context.Translate(dr);
        //    return mr;
        //}

        private static SqlCommand CombineCommands(List<DbCommand> selectCommands)
        {
            SqlCommand batchCommand = new SqlCommand();
            SqlParameterCollection newParamList = batchCommand.Parameters;

            int commandCount = 0;

            foreach (DbCommand cmd in selectCommands)
            {
                string commandText = cmd.CommandText;
                DbParameterCollection paramList = cmd.Parameters;
                int paramCount = paramList.Count;

                for (int currentParam = paramCount - 1; currentParam >= 0; currentParam--)
                {
                    DbParameter param = paramList[currentParam];
                    DbParameter newParam = CloneParameter(param);
                    string newParamName = param.ParameterName.Replace("@", string.Format("@{0}_", commandCount));
                    commandText = commandText.Replace(param.ParameterName, newParamName);
                    newParam.ParameterName = newParamName;
                    newParamList.Add(newParam);
                }
                if (batchCommand.CommandText.Length > 0)
                {
                    batchCommand.CommandText += ";";
                }
                batchCommand.CommandText += commandText;
                commandCount++;
            }

            return batchCommand;
        }

        private static DbParameter CloneParameter(DbParameter src)
        {
            SqlParameter source = (SqlParameter)src;
            SqlParameter destination = new SqlParameter();

            destination.Value = source.Value;
            destination.Direction = source.Direction;
            destination.Size = source.Size;
            destination.Offset = source.Offset;
            destination.SourceColumn = source.SourceColumn;
            destination.SourceVersion = source.SourceVersion;
            destination.SourceColumnNullMapping = source.SourceColumnNullMapping;
            destination.IsNullable = source.IsNullable;

            destination.CompareInfo = source.CompareInfo;
            destination.XmlSchemaCollectionDatabase = source.XmlSchemaCollectionDatabase;
            destination.XmlSchemaCollectionOwningSchema = source.XmlSchemaCollectionOwningSchema;
            destination.XmlSchemaCollectionName = source.XmlSchemaCollectionName;
            destination.UdtTypeName = source.UdtTypeName;
            destination.TypeName = source.TypeName;
            destination.ParameterName = source.ParameterName;
            destination.Precision = source.Precision;
            destination.Scale = source.Scale;

            return destination;
        }

    }


