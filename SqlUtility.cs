using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for SqlUtility
/// </summary>
public class SqlUtility
{
    
    public static string GetConnectionString()
    {
        var connectionString = ConfigurationManager.ConnectionStrings["iConnectionString1"].ConnectionString;
        if (!string.IsNullOrEmpty(connectionString))
        {
            return connectionString;
        }
        else
            return "";
    }
    public static object ExecuteScalar(string spName, List<SqlParameter> parameters)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandText = spName;
                    cmd.Parameters.AddRange(parameters.ToArray());
                    var res = cmd.ExecuteScalar();
                    con.Close();
                    return res;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static bool RecoredExists(string spName, List<SqlParameter> parameters)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.CommandText = spName;
                    cmd.Parameters.AddRange(parameters.ToArray());
                    var res = cmd.ExecuteScalar();
                    con.Close();
                    return Convert.ToInt16(res) > 0;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static int ExecuteNonQuery(string spName, List<SqlParameter> parameters)
    {
        using (SqlConnection con = new SqlConnection(GetConnectionString()))
        {
            using (SqlCommand cmd = con.CreateCommand())
            {
              
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = spName;
                cmd.Parameters.AddRange(parameters.ToArray());
                con.Open();
                var res = cmd.ExecuteNonQuery();
                con.Close();
                return res;
            }
        }
    }

    public static SqlDataReader ExecuteReader(string sql, List<SqlParameter> parameters)
    {
        try
        {

       
        SqlConnection conn = new SqlConnection();
        conn.ConnectionString = GetConnectionString();
        if (conn.State == ConnectionState.Open)
        {
            conn.Close();
        }
        conn.Open();
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conn;
        cmd.CommandText = sql;
        if (parameters != null)
        {
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (SqlParameter p in parameters)
            {
                cmd.Parameters.Add(p);
            }
        }
        else
        {
            cmd.CommandType = CommandType.Text;
        }
        SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
        return reader;
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public  bool MobileAlreadyExists(string PositionID, string mob)
    {
        List<SqlParameter> parameters = new List<SqlParameter>();
        parameters.Add(new SqlParameter("@PositionID", PositionID));
        parameters.Add(new SqlParameter("@MobileNo", mob));
        return SqlUtility.RecoredExists("USP_CheckMobileAlreadyExist", parameters);
    }
}