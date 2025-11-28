using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace AIDI.Helpers
{
    public static class ObjectHelper// where T : class, new()
    {
        #region SQL
        public static string Get<T>()
        {
            var className = typeof(T).FullName;

            var sqlPros = " SELECT * FROM [" + className + "] WHERE ID = @ID";

            return sqlPros;
        }
        public static string Get<T>(string Condition)
        {
            var className = typeof(T).FullName;

            var sqlPros = " SELECT * FROM [" + className + "] WHERE " + Condition;

            return sqlPros;
        }

        public static string Insert<T>()
        {
            var className = typeof(T).FullName;

            var sqlPros = " INSERT INTO [{0}] ( ";

            var sqlValues = " VALUES ( ";

            var props = typeof(T).GetProperties();

            foreach (var prop in props)
            {
                sqlPros += "[" + prop.Name + "], ";

                sqlValues += $"@" + prop.Name + ", ";
            }

            sqlValues = sqlValues.ReplaceLast(", ") + ")";

            sqlPros = sqlPros.ReplaceLast(", ") + ")" + sqlValues;

            return sqlPros;
        }

        public static string Update<T>(string conditions = "")
        {
            var className = typeof(T).FullName;

            var sqlPros = "UPDATE [{0}] set ";

            // var sqlValues = "VALUES(";

            var props = typeof(T).GetProperties();

            foreach (var prop in props)
            {
                sqlPros += "[" + prop.Name + $"] = @" + prop.Name + ", ";
            }

            if (!string.IsNullOrWhiteSpace(conditions))
            {
                conditions = " Where " + conditions;

            }

            sqlPros = sqlPros.ReplaceLast(", ") + conditions;

            return sqlPros;
        }

        public static string Delete<T>(string conditions = "")
        {
            var className = typeof(T).FullName;

            var sqlPros = " DELETE [{0}]";

            var props = typeof(T).GetProperties();

            if (string.IsNullOrWhiteSpace(conditions))
            {
                conditions = "[" + props[0].Name + $"] = @" + props[0].Name;
            }

            sqlPros = sqlPros + " WHERE " + conditions;

            return sqlPros;
        }

        #endregion

        public static dynamic CloneObjectToDynamic<T>(T type)
        {
            dynamic expandoObject = new ExpandoObject();

            foreach (PropertyInfo property in type.GetType().GetProperties())
            {
                ((IDictionary<string, object>)expandoObject)[property.Name] = property.GetValue(type);
            }

            return expandoObject;
        }

        public static void Copy<T>(object model, T modelOutput)
        {
            Type type = modelOutput.GetType();

            var tProps = type.GetProperties();

            type = model.GetType();

            var enProps = type.GetProperties();

            foreach (var tProp in tProps)
            {
                foreach (var enProp in enProps)
                {
                    var value = enProp.GetRawConstantValue();

                    if (tProp.Name == enProp.Name && enProp.PropertyType == tProp.PropertyType)
                    {
                        enProp.SetValue(modelOutput, enProp.GetValue(value), null);

                        break;
                    }
                }
            }

            // return modelOutput;
        }

        public static string TableName<T>()
        {
            var tAttribute = (TableAttribute)typeof(T).GetCustomAttributes(typeof(TableAttribute), true)[0];

            string tableName = tAttribute.Name;

            return tableName;
        }

        public static DataTable ToDataTable<T>(this IEnumerable<T> list)
        {
            Type type = typeof(T);

            var properties = type.GetProperties();

            DataTable dataTable = new DataTable();

            dataTable.TableName = typeof(T).FullName;

            foreach (PropertyInfo info in properties)
            {
                dataTable.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
            }

            foreach (T entity in list)
            {
                object[] values = new object[properties.Length];

                for (int i = 0; i < properties.Length; i++)
                {
                    values[i] = properties[i].GetValue(entity);
                }

                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

    }

    public static class PropertyCopier<TSource, TDestination> where TSource : class
                                            where TDestination : class
    {
        public static void Copy(TSource source, TDestination destination)
        {
            var sourceProperties = source.GetType().GetProperties();

            var destinationProperties = destination.GetType().GetProperties();

            foreach (var sourceProperty in sourceProperties)
            {
                foreach (var destinationProperty in destinationProperties)
                {
                    if (sourceProperty.Name == destinationProperty.Name
                        && sourceProperty.PropertyType == destinationProperty.PropertyType && destinationProperty.CanWrite)
                    {
                        destinationProperty.SetValue(destination, sourceProperty.GetValue(source));

                        break;
                    }
                }
            }
        }
    }
}
