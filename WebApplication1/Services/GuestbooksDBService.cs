using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebApplication1.Helpers;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class GuestbooksDBService
    {
        private const string SearchWhereClause =
            @"WHERE Name LIKE N'%' + @Search + N'%' ESCAPE N'\'
                 OR Content LIKE N'%' + @Search + N'%' ESCAPE N'\'
                 OR Reply LIKE N'%' + @Search + N'%' ESCAPE N'\'";

        private static string EscapeLike(string keyword)
        {
            return keyword
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");
        }

        private static SqlParameter CreateSearchParameter(string search)
        {
            return new SqlParameter("@Search", SqlDbType.NVarChar) { Value = EscapeLike(search) };
        }

        public List<Guestbooks> GetDataList(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return DbHelper.Query<Guestbooks>("SELECT * FROM Guestbooks;");
            }

            string sql = "SELECT * FROM Guestbooks " + SearchWhereClause + ";";
            return DbHelper.Query<Guestbooks>(sql, CreateSearchParameter(search));
        }

        public void InsertGuestbooks(Guestbooks data)
        {
            string sql = "INSERT INTO Guestbooks (Name, Content, CreateTime) VALUES (@Name, @Content, GETDATE());";
            DbHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@Name", SqlDbType.NVarChar) { Value = data.Name },
                new SqlParameter("@Content", SqlDbType.NVarChar) { Value = data.Content });
        }

        public Guestbooks GetDataById(int id)
        {
            string sql = "SELECT * FROM Guestbooks WHERE Id = @Id;";
            return DbHelper.QueryFirstOrDefault<Guestbooks>(
                sql,
                new SqlParameter("@Id", SqlDbType.Int) { Value = id });
        }

        public bool CheckUpdate(int id)
        {
            var data = GetDataById(id);
            return data != null && data.Reply == null;
        }

        public void UpdateGuestbooks(int id, Guestbooks data)
        {
            string sql = "UPDATE Guestbooks SET Name = @Name, Content = @Content WHERE Id = @Id;";
            DbHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@Name", SqlDbType.NVarChar) { Value = data.Name },
                new SqlParameter("@Content", SqlDbType.NVarChar) { Value = data.Content },
                new SqlParameter("@Id", SqlDbType.Int) { Value = id });
        }

        public void ReplyGuestbooks(int id, Guestbooks data)
        {
            string sql = "UPDATE Guestbooks SET Reply = @Reply, ReplyTime = GETDATE() WHERE Id = @Id;";
            DbHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@Reply", SqlDbType.NVarChar) { Value = data.Reply },
                new SqlParameter("@Id", SqlDbType.Int) { Value = id });
        }

        public void DeleteGuestbooks(int id)
        {
            string sql = "DELETE FROM Guestbooks WHERE Id = @Id;";
            DbHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@Id", SqlDbType.Int) { Value = id });
        }

        public void SetMaxPage(Forpaging paging)
        {
            string sql = "SELECT COUNT(*) FROM Guestbooks;";
            int totalRow = DbHelper.ExecuteScalar<int>(sql);
            paging.Maxpage = (int)Math.Ceiling(totalRow / (double)paging.ItemNum);
            paging.SetRightPage();
        }

        public void SetMaxPage(Forpaging paging, string search)
        {
            string sql = "SELECT COUNT(*) FROM Guestbooks " + SearchWhereClause + ";";
            int totalRow = DbHelper.ExecuteScalar<int>(sql, CreateSearchParameter(search));
            paging.Maxpage = (int)Math.Ceiling(totalRow / (double)paging.ItemNum);
            paging.SetRightPage();
        }

        public List<Guestbooks> GetPageList(Forpaging paging)
        {
            string sql = @"SELECT * FROM (
                               SELECT ROW_NUMBER() OVER(ORDER BY Id) AS sort, * FROM Guestbooks
                           ) m
                           WHERE m.sort BETWEEN @Start AND @End;";
            int start = (paging.Nowpage - 1) * paging.ItemNum + 1;
            int end = paging.Nowpage * paging.ItemNum;
            return DbHelper.Query<Guestbooks>(
                sql,
                new SqlParameter("@Start", SqlDbType.Int) { Value = start },
                new SqlParameter("@End", SqlDbType.Int) { Value = end });
        }

        public List<Guestbooks> GetPageList(Forpaging paging, string search)
        {
            string sql = @"SELECT * FROM (
                               SELECT ROW_NUMBER() OVER(ORDER BY Id) AS sort, * FROM Guestbooks
                               " + SearchWhereClause + @"
                           ) m
                           WHERE m.sort BETWEEN @Start AND @End;";
            int start = (paging.Nowpage - 1) * paging.ItemNum + 1;
            int end = paging.Nowpage * paging.ItemNum;
            return DbHelper.Query<Guestbooks>(
                sql,
                CreateSearchParameter(search),
                new SqlParameter("@Start", SqlDbType.Int) { Value = start },
                new SqlParameter("@End", SqlDbType.Int) { Value = end });
        }

        public List<Guestbooks> GetDataList(Forpaging paging, string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                SetMaxPage(paging);
                return GetPageList(paging);
            }
            else
            {
                SetMaxPage(paging, search);
                return GetPageList(paging, search);
            }
        }
    }
}
