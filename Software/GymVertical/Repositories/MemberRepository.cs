using DBLayer;
using GymVertical.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymVertical.Repositories
{
    public class MemberRepository
    {
        public static Member GetMember(int id)
        {
            Member member = null;
            string sql = $"SELECT * FROM Members WHERE OIB = {id}";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);
            if (reader.HasRows)
            {
                reader.Read();
                member = CreateObject(reader);
                reader.Close();
            }
            DB.CloseConnection();
            return member;
        }

        public static List<Member> GetMembers()
        {
            List<Member> members = new List<Member>();
            string sql = "SELECT * FROM Members";
            DB.OpenConnection();
            var reader = DB.GetDataReader(sql);
            while (reader.Read())
            {
                Member member = CreateObject(reader);
                members.Add(member);
            }
            reader.Close();
            DB.CloseConnection();
            return members;
        }

        private static Member CreateObject(SqlDataReader reader)
        {
            int oib = int.Parse(reader["OIB"].ToString());
            string firstName = reader["Ime"].ToString();
            string lastName = reader["Prezime"].ToString();
            var student = new Member
            {
                OIB = oib,
                FirstName = firstName,
                LastName = lastName
            };
            return student;
        }

    }
}
