using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using WebApplication1.Models;

namespace WebApplication1.Service
{
    public class GuestbooksDBService
    {
        private readonly string cnstr = ConfigurationManager.ConnectionStrings["ASP.NET MVC"].ConnectionString;
        public Guestbook MapToGuestbook(SqlDataReader dr)
        {
            Guestbook data = new Guestbook();
            data.Id = Convert.ToInt32(dr["Id"]);
            data.Name = Convert.ToString(dr["Name"]);
            data.Content = Convert.ToString(dr["Content"]);
            data.CresteTime = Convert.ToDateTime(dr["CreateTime"]);
            if (dr["ReplyTime"] != DBNull.Value)
            {
                data.Reply = Convert.ToString(dr["Reply"]);
                data.ReplyTime = Convert.ToDateTime(dr["ReplyTime"]);
            }
            return data;
        }
        public List<Guestbook> GetDataList()
        {
            String sql = "SELECT * FROM Guestbooks;";
            List<Guestbook> DataList = new List<Guestbook>();
            using (SqlConnection conn = new SqlConnection(cnstr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataList.Add(MapToGuestbook(dr));
                }
            }
            return DataList;
        }
        public void InsertGuestbooks(Guestbook newdata)
        {
            String sql = $@"INSERT INTO Guestbooks(Name,Content,CreateTime) VALUES ('{newdata.Name}','{newdata.Content}',GETDATE());";
            using (SqlConnection conn = new SqlConnection(cnstr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();  
            }
        }
        public Guestbook GetDataById(int id)
        {
            String sql = $@"SELECT * FROM Guestbooks WHERE Id LIKE '{id}';";
            Guestbook data = new Guestbook();
            using (SqlConnection conn = new SqlConnection(cnstr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    data = MapToGuestbook(dr);
                }
            }
            return data;
        }
        public void UpdateGuestbooks(int id,Guestbook updatedata)
        {
            String sql = $@"UPDATE Guestbooks SET Name = '{updatedata.Name}',Content = '{updatedata.Content}' WHERE Id LIKE '{id}';";
            Guestbook data = new Guestbook();
            using (SqlConnection conn = new SqlConnection(cnstr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public bool checkdata(int Id)
        {
            var data = GetDataById(Id);
            return (data != null)&&(data.Reply==null);
        }
        public void ReplyGuestbooks(int id, Guestbook replydata)
        {
            String sql = $@"UPDATE Guestbooks SET Reply = '{replydata.Reply}', ReplyTime = GETDATE() WHERE Id LIKE '{id}';";
            Guestbook data = new Guestbook();
            using (SqlConnection conn = new SqlConnection(cnstr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}