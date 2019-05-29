using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.Util;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Diagnostics;
/// <summary>
/// Summary description for DataBindfn
/// </summary>
public class DataBindfn
{
    ClsCS dut=new ClsCS ();
	public DataBindfn()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void BindApplyTypeMaster(DropDownList dll)
    {
        string slq = "select ApplyTypeID, ApplyType from ApplyTypeMaster where status='A'";
        DataTable dt = dut.getDataTable(slq);
        dll.DataSource = dt;
        dll.DataValueField = "ApplyTypeID";
        dll.DataTextField = "ApplyType";
        dll.DataBind();
        dll.Items.Insert(0, "Select One");
    }
    public DataTable  DistrictFrist()
    {
        string sql = "Select DistrictID,DistrictName from DistrictMaster where status='A' order by DistrictName asc";
        DataTable dt = dut.getDataTable(sql);
        return dt;
    }
    public DataTable DistrictSecond(string value)
    {
        string sql = "Select DistrictID,DistrictName from DistrictMaster where status='A' and DistrictID !='" + value + "' order by DistrictName asc";
        DataTable dt = dut.getDataTable(sql);
        return dt;
    }   
    public void Districtbind(DropDownList dll)
    {
        string sql = "Select DistrictID,DistrictName from DistrictMaster where status='A' order by DistrictName asc";
        DataTable dt = dut.getDataTable(sql);
        dll.DataSource = dt;
        dll.DataValueField = "DistrictID";
        dll.DataTextField = "DistrictName";
        dll.DataBind();
        dll.Items.Insert(0, "Select One");
    }
    public void PerfrdDistrictbind(DropDownList dll, int disid )
    {
        string sql = "Select DistrictID,DistrictName from DistrictMaster where status='A' and DistrictID !='" + disid + "' order by DistrictName asc";
        DataTable dt = dut.getDataTable(sql);
        dll.DataSource = dt;
        dll.DataValueField = "DistrictID";
        dll.DataTextField = "DistrictName";
        dll.DataBind();
        dll.Items.Insert(0, "Select One");
    }
    public void CategoryMasterBind(DropDownList dll)
    {
        string sql = "select categoryid,category from CategoryMaster order by categoryid";
        DataTable dt = dut.getDataTable(sql);
        dll.DataSource = dt;
        dll.DataValueField = "categoryid";
        dll.DataTextField = "category";
        dll.DataBind();
    }
    public void bindEdumaster(GridView gv)
    {
        string sql = "SELECT EduID, EduName FROM EduMaster WHERE (Status = 'A') order by EduID asc";
        DataTable dt = dut.getDataTable(sql);
        gv.DataSource = dt;
        gv.DataBind();
    }
    public string  Barcodedata(string  num)
    {
        string barCode = num;
        string img=string.Empty;
        System.Web.UI.WebControls.Image imgBarCode = new System.Web.UI.WebControls.Image();
        using (Bitmap bitMap = new Bitmap(barCode.Length * 40, 80))
        {
            using (Graphics graphics = Graphics.FromImage(bitMap))
            {
                Font oFont = new Font("IDAutomationHC39M", 12);
                PointF point = new PointF(2f, 2f);
                SolidBrush blackBrush = new SolidBrush(Color.Black);
                SolidBrush whiteBrush = new SolidBrush(Color.White);
                graphics.FillRectangle(whiteBrush, 0, 0, bitMap.Width, bitMap.Height);
                graphics.DrawString( barCode , oFont, blackBrush, point);
            }
            using (MemoryStream ms = new MemoryStream())
            {
                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                byte[] byteImage = ms.ToArray();
                Convert.ToBase64String(byteImage);
                //imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                return img = "data:image/png;base64," + Convert.ToBase64String(byteImage);
            }
           
        }
    }    
}