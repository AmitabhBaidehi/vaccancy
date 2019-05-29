using StoredProcedureLib;
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for ClsCS
/// </summary>
public class ClsCS
{
    String path = HttpContext.Current.Request.PhysicalApplicationPath + "Uploded_Images\\";
    public SqlConnection Sqlconn;
    public SqlCommand SqlCmd = new SqlCommand();
    public string strErr;

    public ClsCS()
    {
        Sqlconn = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString1"].ToString());
    }

    public void OpenConnection()
    {

        Sqlconn.Open();
        SqlCmd.Connection = Sqlconn;

    }

    public void CloseConnection()
    {
        Sqlconn.Close();
    }

    public int excuteSql(string strSql)
    {
        int rtn = 0;

        try
        {

            SqlCmd.Connection = Sqlconn;
            SqlCmd.Connection.Open();
            SqlCmd.CommandType = CommandType.Text;
            SqlCmd.CommandText = strSql;
            rtn = SqlCmd.ExecuteNonQuery();
            SqlCmd.Connection.Close();

        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627)
            {
                strErr = "This Form No. Already Exists...!";
            }
            else if (ex.Number.Equals(128))
            {
                strErr = ex.Message.ToString().Replace("is not permitted in this context. Valid expressions are constants, constant expressions, and (in some contexts) variables. Column names are not permitted.", " is not Allowed in the TextBox Please Enter a Valid Data.");
            }
            else
            {
                strErr = ex.Message;
            }
            SqlCmd.Connection.Close();

        }
        finally
        {
            SqlCmd.Connection.Close();
        }

        return rtn;
    }

    public int ExecuteSql_Trans(string strSql)
    {

        SqlCmd.CommandType = CommandType.Text;
        SqlCmd.CommandText = strSql;
        return SqlCmd.ExecuteNonQuery();

    }

    public DataTable getDataTable(string strSql)
    {
        DataTable dt = new DataTable();
        try
        {

            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd.CommandType = CommandType.Text;
            SqlCmd.CommandText = strSql;
            SqlCmd.Connection = Sqlconn;
            da.SelectCommand = SqlCmd;
            da.Fill(dt);
            return dt;
        }
        catch
        {
            return dt;
        }

    }

    public DataTable getDataTable_Trans(string strSql)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCmd.CommandType = CommandType.Text;
        SqlCmd.CommandText = strSql;
        SqlCmd.Connection = Sqlconn;
        da.SelectCommand = SqlCmd;
        da.Fill(dt);
        return dt;

    }

    public DataSet getDataSet(string strSql)
    {

        DataSet ds = new DataSet();
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCmd.CommandType = CommandType.Text;
        SqlCmd.CommandText = strSql;
        SqlCmd.Connection = Sqlconn;
        da.SelectCommand = SqlCmd;
        da.Fill(ds);
        return ds;



    }

    public string uploadImage(System.Web.UI.WebControls.FileUpload fu, string EmpName, string EmpID, Label lblErrph)
    {
        string strEx;
        string str = "";
        str = fu.FileName;
        if (str != "")
        {
            strEx = Path.GetExtension(str.ToString()).ToLower();
            if (cheakFormat(strEx) == true)
            {
                try
                {
                    str = EmpID + EmpName + strEx;
                    str = fileExit(str, 0);
                    fu.PostedFile.SaveAs(path + str);
                    fu.Visible = false;
                }
                catch (Exception ex)
                {
                    lblErrph.Text = "File could not be uploaded." + ex.ToString();
                }
            }
            else
            {
                lblErrph.Text = "Image Files Only (.jpg, .bmp, .png, .gif)";
            }
        }
        return str;
    }

    public Boolean cheakFormat(string FileExtension)
    {
        Boolean FileOK = false;
        String[] allowedExtensions = { ".png", ".jpeg", ".jpg", ".gif" };
        for (int i = 0; i < allowedExtensions.Length; i++)
        {
            if (FileExtension == allowedExtensions[i])
            {
                FileOK = true;
            }
        }
        return FileOK;
    }

    public string fileExit(string str, int iStr)
    {
        if (System.IO.File.Exists(path + iStr.ToString() + "_" + str) == true)
        {
            str = fileExit(str, iStr + 1);
        }
        else
        {
            str = iStr.ToString() + "_" + str;
        }
        return str;
    }

    public string fileDelete(string str, int iStr)
    {
        System.IO.File.Delete(path + iStr.ToString() + "_" + str);

        //if ( == true)
        //{
        //    str = fileExit(str, iStr + 1);
        //}
        //else
        //{
        //    str = iStr.ToString() + "_" + str;
        //}
        return str;
    }

    public Boolean getStatus(string chk)
    {
        if (chk == "I")
            return true;
        else
            return false;
    }

    public string GetStr(string strsql)
    {
        try
        {
            SqlCommand cmd = new SqlCommand(strsql, Sqlconn);
            Sqlconn.Open();
            strsql = System.Convert.ToString(cmd.ExecuteScalar().ToString());
            Sqlconn.Close();
            return strsql;
        }
        catch (Exception ex)
        {
            return "";
        }
    }

    public SqlDataReader datareader(String strql)
    {

        Sqlconn.Open();
        SqlCommand cmd = new SqlCommand(strql, Sqlconn);

        SqlDataReader reader;
        reader = cmd.ExecuteReader();
        //Sqlconn.Close();
        return reader;


    }

    public void DisplayAJAXMessage(Control page, string msg)
    {
        string myScript = String.Format("alert('" + msg + "');", msg);
        ScriptManager.RegisterStartupScript(page, page.GetType(), "MyScript", myScript, true);
    }

    private static Random RNG = new Random();

    public string Getuniqnum(string dis)
    {
        var builder = new StringBuilder();
        string month = DateTime.Now.Month.ToString();
        string year = DateTime.Now.Year.ToString();
        string num = dis + year + month;
        while (builder.Length < 10)
        {
            builder.Append(RNG.Next(8).ToString());
        }
        return num + builder.ToString();
    }

    public void SetError(string desc, string pagename)
    {
        Int32 RetValue = 0, ret;
        try
        {
            string path = HttpContext.Current.Request.Url.AbsoluteUri;
            string FPathName = Path.GetFileName(path).ToString();
            ArrayList arLst = new ArrayList();
            SP.spArgumentsCollection(arLst, "@Ex_Desc", desc, "varchar", "I");
            SP.spArgumentsCollection(arLst, "@Ex_source", pagename, "varchar", "I");
            SP.spArgumentsCollection(arLst, "@From_Statement", FPathName, "varchar", "I");
            RetValue = SP.RunStoredProcedureWithReturn("USP_insertException", arLst);
            if (RetValue == 1)
            {
                ret = 1;
            }
            else
            {
                ret = -1;
            }
        }
        catch (Exception ex)
        {
            ret = -404;
        }
    }
}


