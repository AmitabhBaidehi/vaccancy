using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
public partial class Careers_EditApplicationform : System.Web.UI.Page
{
    ClsCS dut = new ClsCS();
    protected void Page_Load(object sender, EventArgs e)
    {
        BindEdu("920142031031");
    }
    public void BindEdu(string appid)
    {
        string sql = @"SELECT     Row_NUMBER() over(order by AppEduDtls.AppID )as RowNumber,  AppEduDtls.AppID, EduMaster.EduName, AppEduDtls.PassYr, AppEduDtls.InstUnivBoard, AppEduDtls.ObtMarks, AppEduDtls.Remarks
	                FROM         AppEduDtls INNER JOIN
	                EduMaster ON AppEduDtls.EduID = EduMaster.EduID where AppEduDtls.AppID =" + appid + "";

       // DataTable dte = dut.getDataTable(sql);
       
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Label1.Text = "HEllo";
    }
}