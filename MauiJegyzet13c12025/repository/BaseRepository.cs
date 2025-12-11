using MauiJegyzet13c12025.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace MauiJegyzet13c12025.repository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : TableData, new()
    {
        SQLiteConnection connection;
        public string StatusMsg { get; set; }
        public BaseRepository()
        {
            connection = new SQLiteConnection(DbConfig.DatabasePath, DbConfig.Flags);
            connection.CreateTable<T>();
        }
        public void NewItem(T item)
        {
            int result = 0;
            try
            {
                result = connection.Insert(item);
                StatusMsg = $"{result} item(s) added.";
            }
            catch (Exception ex)
            {
                StatusMsg = $"Error:{ex.Message}";
            }
        }

        public void UpdateItem(T item)
        {
            int result = 0;
            try
            {
                result = connection.Update(item);
                StatusMsg = $"{result} item(s) updated.";
            }
            catch (Exception ex)
            {
                StatusMsg = $"Error:{ex.Message}";
            }
        }

        public void DeleteItem(T item)
        {
            int result = 0;
            try
            {
                result = connection.Delete(item);
                StatusMsg = $"{result} item(s) deleted.";
            }
            catch (Exception ex)
            {
                StatusMsg = $"Error:{ex.Message}";
            }
        }

        public List<T> GetItems()
        {
            try
            {
                return connection.Table<T>().ToList();
            }
            catch (Exception ex)
            {
                StatusMsg = $"Error:{ex.Message}";
            }
            return null;
        }

        public void Dispose()
        {
            connection.Close();
        }
    }
}
