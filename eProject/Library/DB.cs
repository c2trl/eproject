using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Linq;
using System.Text;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.Linq.Mapping;
using System.Reflection;
using FastMember;
using System.Dynamic;
using eProject.Models;


public class DB
{
    static string conn = System.Configuration.ConfigurationManager.ConnectionStrings["eProjectConnectionString"].ConnectionString;
    protected static eProjectDataContext DataContext
    {
        get
        {
            if (System.Web.HttpContext.Current.Items["DataContext"] == null)
            {
                var dc = new eProjectDataContext(conn);
                dc.DeferredLoadingEnabled = true;
                dc.ObjectTrackingEnabled = true;
                StringBuilder Log = new StringBuilder();
                System.IO.TextWriter tw = new System.IO.StringWriter(Log);
                dc.Log = tw;
                System.Web.HttpContext.Current.Items["DataContext"] = dc;
            }
            return System.Web.HttpContext.Current.Items["DataContext"] as eProjectDataContext;
        }
    }

    public static eProjectDataContext Table
    {
        get
        {
            return DataContext as eProjectDataContext;
        }
    }


    public static string Log
    {
        get
        {
            return DataContext.Log.ToString();
        }
    }

    public static MetaType GetRowType<T>()
    {
        return DataContext.Mapping.GetTable(typeof(T)).RowType;
    }

    public static DbCommand CreateCommand()
    {

        Connection(DataContext);
        return DataContext.Connection.CreateCommand();

    }



    public static void Save(object Obj)
    {
        var type = Obj.GetType();

        var key = DataContext.Mapping.GetTable(type).RowType.DataMembers[0].Name;
        int ID = (int)Obj.GetType().GetProperty(key).GetValue(Obj, null);
        if (ID != 0)
        {
            var original = DataContext.GetTable(type).GetOriginalEntityState(Obj);
            if (original == null)
            {

                try
                {
                    DataContext.GetTable(type).Attach(Obj, true);
                }
                catch
                {
                    var mod = DataContext.GetTable(type).GetModifiedMembers(Obj);
                    if (mod == null)
                    {
                        DataContext.GetTable(type).Attach(Obj, true);
                    }
                }
            }

        }
        else
        {
            DataContext.GetTable(type).InsertOnSubmit(Obj);
        }
    }

    protected static void Connection(DataContext context)
    {
        if (context.Connection.State == System.Data.ConnectionState.Closed)
        {
            context.Connection.Open();
        }
    }


    public static void Insert(object Obj)
    {

        DataContext.GetTable(Obj.GetType()).InsertOnSubmit(Obj);

    }

    public static void Update(object Obj)
    {

        DataContext.GetTable(Obj.GetType()).Attach(Obj, true);
    }



    public static void Delete(object obj)
    {
        var type = obj.GetType();
        if (DataContext.GetTable(type).GetOriginalEntityState(obj) == null)
        {
            DataContext.GetTable(type).Attach(obj);
        }
        DataContext.GetTable(type).DeleteOnSubmit(obj);
    }


    public static PropertyInfo[] GetProperties(object obj)
    {
        var type = obj.GetType();
        return type.GetProperties();

    }

    public static int Insert<T>(object obj)
    {
        var table = GetRowType<T>().Table.TableName;
        return Insert(table, obj);
    }

    public static int Insert(string table, object obj)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {

            var props = GetProperties(obj);
            var sbKeys = new StringBuilder();
            var sbVals = new StringBuilder();
            var stub = "INSERT INTO {0} ({1}) VALUES ({2})";
            var wrapped = ObjectAccessor.Create(obj);
            var insert = false;

            foreach (var item in props)
            {

                var data = wrapped[item.Name] ?? DBNull.Value;
                cmd.Parameters.Add(new SqlParameter(item.Name, data));
                sbKeys.AppendFormat("{0},", item.Name);
                sbVals.AppendFormat("@{0},", item.Name);
                insert = true;

            }
            if (insert)
            {
                var keys = sbKeys.ToString().Substring(0, sbKeys.Length - 1);
                var vals = sbVals.ToString().Substring(0, sbVals.Length - 1);
                cmd.CommandText = string.Format(stub, table, keys, vals);
                Connection(DataContext);
                var count = cmd.ExecuteNonQuery();

                if (count > 0)
                {
                    var result = ExecuteReader("SELECT IDENT_CURRENT('" + table + "') AS ID");
                    return (int)result.First().ID;
                }
                else
                {
                    return 0;
                }
            }
            return 0;
        }
    }

    public static int Update<T>(object obj)
    {
        var table = GetRowType<T>().Table.TableName;
        return Update(table, obj);
    }

    public static int Update(string table, object obj)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {

            var sbVals = new StringBuilder();
            var sbWhere = new StringBuilder();
            var stub = "UPDATE {0} SET {1} WHERE {2}";
            var wrapped = ObjectAccessor.Create(obj);
            var update = false;

            var props = GetProperties(obj);

            foreach (var item in props)
            {
                var data = wrapped[item.Name] ?? DBNull.Value;

                cmd.Parameters.Add(new SqlParameter(item.Name, data));

                if (item.Name.Equals("ID", StringComparison.OrdinalIgnoreCase))
                {
                    sbWhere.AppendFormat("{0} = @{0}", item.Name);
                }
                else
                {
                    sbVals.AppendFormat("{0} = @{0},", item.Name);
                }
                update = true;

            }
            if (update)
            {
                var cmdWhere = sbWhere.ToString();
                var cmdVals = sbVals.ToString().Substring(0, sbVals.Length - 1);
                cmd.CommandText = string.Format(stub, table, cmdVals, cmdWhere);
                Connection(DataContext);
                return cmd.ExecuteNonQuery();
            }
            return 0;
        }
    }

    public static int Update<T>(object obj, string where, params object[] parameters)
    {
        var table = GetRowType<T>().Table.TableName;
        return Update(table, obj, where, parameters);
    }

    public static int Update(string table, object obj, string where, params object[] parameters)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {
            var sbVals = new StringBuilder();
            var sbWhere = new StringBuilder();
            var stub = "UPDATE {0} SET {1} WHERE {2}";
            var wrapped = ObjectAccessor.Create(obj);
            var update = false;


            var props = GetProperties(obj);

            foreach (var item in props)
            {
                var data = wrapped[item.Name] ?? DBNull.Value;
                cmd.Parameters.Add(new SqlParameter(item.Name, data));
                sbVals.AppendFormat("{0} = @{0},", item.Name);
                update = true;
            }
            if (update)
            {
                var cmdVals = sbVals.ToString().Substring(0, sbVals.Length - 1);
                GenSqlParameter(where, parameters, cmd, DataContext);
                cmd.CommandText = string.Format(stub, table, cmdVals, where);
                Connection(DataContext);
                return cmd.ExecuteNonQuery();
            }
            return 0;
        }
    }

    public static void Delete<T>(Func<T, bool> match) where T : class
    {
        Table<T> table = DataContext.GetTable<T>();
        var records = table.Where(match);
        table.DeleteAllOnSubmit(records);
    }

    public static int Delete<T>(int ID)
    {
        var table = GetRowType<T>().Table.TableName;
        return Delete(table, ID);
    }

    public static int Delete(string table, int ID)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {
            cmd.CommandText = string.Format("DELETE FROM {0} WHERE ID = @ID", table);
            cmd.Parameters.Add(new SqlParameter("@ID", ID));
            Connection(DataContext);
            return cmd.ExecuteNonQuery();
        }
    }

    public static int Delete<T>(string where, params object[] parameters)
    {
        var table = GetRowType<T>().Table.TableName;
        return Delete(table, where, parameters);
    }

    public static int Delete(string table, string where, params object[] parameters)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {
            cmd.CommandText = string.Format("DELETE FROM {0} WHERE {1}", table, where);
            GenSqlParameter(where, parameters, cmd, DataContext);
            Connection(DataContext);
            return cmd.ExecuteNonQuery();
        }
    }

    private static void GenSqlParameter(string sql, object[] parameters, DbCommand cmd, DataContext context)
    {
        SqlParameter parameter;
        var length = sql.Length;
        var start = -1;
        var end = -1;

        for (int i = 0; i != parameters.Count(); i++)
        {
            start = sql.IndexOf('@', start + 1);
            end = sql.IndexOf(' ', start);
            var value = parameters[i] ?? DBNull.Value;

            if (end != -1)
            {
                parameter = new SqlParameter(sql.Substring(start, end - start), value);

            }
            else
            {
                parameter = new SqlParameter(sql.Substring(start, length - start), value);
            }

            cmd.Parameters.Add(parameter);
            context.Log.WriteLine(sql);
            context.Log.WriteLine("-- {0}: {1} {2} (Size = {3}; Prec = {4}; Scale = {5}) [{6}]", parameter.ParameterName, parameter.Direction, parameter.DbType, parameter.Size, parameter.Precision, parameter.Scale, parameter.Value);
        }
    }


    public static int ExecuteNonQuery(string command, params object[] parameters)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {
            if (parameters.Length != 0)
            {
                GenSqlParameter(command, parameters, cmd, DataContext);
            }
            cmd.CommandText = command;
            Connection(DataContext);
            return cmd.ExecuteNonQuery();
        }
    }

    private static dynamic SqlDataReaderToExpando(DbDataReader reader)
    {
        var expandoObject = new ExpandoObject() as IDictionary<string, object>;

        for (var i = 0; i < reader.FieldCount; i++)
            expandoObject.Add(reader.GetName(i), reader[i]);

        return expandoObject;
    }

    public static IEnumerable<dynamic> ExecuteReader(string sql, params object[] parameters)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {
            if (parameters.Length != 0)
            {
                GenSqlParameter(sql, parameters, cmd, DataContext);
            }
            cmd.CommandText = sql;
            Connection(DataContext);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    yield return SqlDataReaderToExpando(reader);
                }
            }

        }

    }


    public static IEnumerable<object[]> ExecuteQuery(string query, params object[] parameters)
    {
        using (DbCommand cmd = DataContext.Connection.CreateCommand())
        {
            cmd.CommandText = query;
            if (parameters.Length != 0)
            {
                GenSqlParameter(query, parameters, cmd, DataContext);
            }
            if (DataContext.Connection.State == System.Data.ConnectionState.Closed)
            {
                DataContext.Connection.Open();
            }
            using (DbDataReader dr = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
            {
                while (dr.Read())
                {
                    object[] result = new object[dr.FieldCount];
                    dr.GetValues(result);
                    yield return result;
                }
            }
        }
    }

    public static void SubmitChanges()
    {
        DataContext.SubmitChanges();
    }
}



