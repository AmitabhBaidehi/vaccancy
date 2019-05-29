using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Data;
using System.Text;
using System.IO;
using System.Web.UI.HtmlControls;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.text;
using iTextSharp.text.html;
using System.Net;
using System.Drawing;
public partial class Careers_Welcome : System.Web.UI.Page
{
    
    ClsCS dut = new ClsCS();
    DataBindfn bd = new DataBindfn();
    protected void Page_Load(object sender, EventArgs e)
    {
        //Session["AppID"] = 577;
       
        if (!IsPostBack)
        {
            BindDAta();
        //  getPdf(); 
        }
      
       // Print();
     
    }

    /// <summary>
    public override void VerifyRenderingInServerForm(Control control)
    {
        /*Verifies that the control is rendered */
    }
    public void getPdf()
    {
           HtmlForm form = new HtmlForm();
        form.Controls.Add(pnlvw);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hTextWriter = new HtmlTextWriter(sw);
        form.Controls[0].RenderControl(hTextWriter);
        string html = sw.ToString().Replace("../UploadFiles/" + Session["AppID"]+"/", "");
        try
        {
            //File.WriteAllText(Request.PhysicalApplicationPath + "\\UploadFiles\\" + Session["AppID"] + "\\" + Session["AppID"] + ".html", html);
        }
        catch
        {
        }
        BindDAta();


    }

  





    /// </summary>

    public void BindDAta()
    {
        // Session["AppID"] = "1";

         string sql = @"SELECT     ApplicationEntry.AppID,ApplicationEntry.RegNo,ApplicationEntry.ApplyTypeID, ApplyTypeMaster.ApplyType,ApplicationEntry.ApplyPostDistrict, ApplicationEntry.Name, ApplicationEntry.FatherName, convert(varchar,ApplicationEntry.DOB,105)as DOB , ApplicationEntry.Age, 
                        IsIndian=  case ApplicationEntry.IsIndian when 'Y' then 'Indian' else 'Other' end, ApplicationEntry.Gender, ApplicationEntry.PState, ApplicationEntry.PAdd, ApplicationEntry.Pincode,  ApplicationEntry.Districtid,
                        ApplicationEntry.RDistrictName, ApplicationEntry.RState, ApplicationEntry.RAdd, ApplicationEntry.RPinCode, ApplicationEntry.Email, ApplicationEntry.MobNo, 
                        ApplicationEntry.TelNo, ApplicationEntry.MemberShip, ApplicationEntry.OtherTraining, ApplicationEntry.PrefDistrict1, 
                        ApplicationEntry.PrefDistrict2, ApplicationEntry.PrefDistrict3, ApplicationEntry.IsAgree, ApplicationEntry.PhotoUrl, ApplicationEntry.SignUrl,LangEngWrt,LangEngSpk,LangEngRead,LangHndWrt,LangHndSpk,LangHndRead,LangLocalWrt,LangLocalSpk,LangLocalRead
                        FROM         ApplicationEntry  INNER JOIN
                        ApplyTypeMaster ON ApplicationEntry.ApplyTypeID = ApplyTypeMaster.ApplyTypeID  
                     WHERE     (ApplicationEntry.AppID = " + Session["AppID"] + ") ";
        DataTable dt = dut.getDataTable(sql);
        if (dt.Rows.Count > 0)
        {
            string AppID = dt.Rows[0]["AppID"].ToString();            
            if (dt.Rows[0]["ApplyTypeID"].ToString() == "9" || dt.Rows[0]["ApplyTypeID"].ToString() == "10")
            {               
                lblpostdistt.Text = "Apply For Distirct :";
                lblpostsubdistname.Text = dt.Rows[0]["ApplyPostDistrict"].ToString();
            }

            Photo.Src =dt.Rows[0]["PhotoUrl"].ToString();
            Sign.Src =dt.Rows[0]["SignUrl"].ToString();
            lblreg.Text = dt.Rows[0]["RegNo"].ToString();
            lblpost.Text = dt.Rows[0]["ApplyTypeID"].ToString() + ". " + dt.Rows[0]["ApplyType"].ToString(); 
            lblname.Text = dt.Rows[0]["Name"].ToString();
            lblnat.Text = dt.Rows[0]["IsIndian"].ToString();
            lbldob.Text = dt.Rows[0]["DOB"].ToString();
            lblfname.Text = dt.Rows[0]["FatherName"].ToString();
            lblpstate.Text = dt.Rows[0]["PState"].ToString();
            lblpstate1.Text = dt.Rows[0]["RState"].ToString();
            lblpdist.Text = dt.Rows[0]["Districtid"].ToString();
            lblpdist1.Text = dt.Rows[0]["RDistrictName"].ToString();
            lblpadd.Text = dt.Rows[0]["PAdd"].ToString();
            lblpadd1.Text =  dt.Rows[0]["RAdd"].ToString();
            lblppin.Text = dt.Rows[0]["Pincode"].ToString();
            lblppin1.Text = dt.Rows[0]["RPinCode"].ToString();
            lbltelephone.Text = dt.Rows[0]["TelNo"].ToString();
            lblmob.Text = dt.Rows[0]["MobNo"].ToString();
            lblemail.Text = dt.Rows[0]["Email"].ToString();
            lblmembership.Text = dt.Rows[0]["MemberShip"].ToString();
            lblother.Text = dt.Rows[0]["OtherTraining"].ToString();           
            lblpfdis1.Text = dt.Rows[0]["PrefDistrict1"].ToString();
            lblpfdis2.Text = dt.Rows[0]["PrefDistrict2"].ToString();
            lblpfdis3.Text = dt.Rows[0]["PrefDistrict3"].ToString();
            //languge
            lblew.Text = dt.Rows[0]["LangEngWrt"].ToString();
            lbles.Text = dt.Rows[0]["LangEngSpk"].ToString();
            lbler.Text = dt.Rows[0]["LangEngRead"].ToString();
            lblhw.Text = dt.Rows[0]["LangHndWrt"].ToString();
            lblhs.Text = dt.Rows[0]["LangHndSpk"].ToString();
            lblhr.Text = dt.Rows[0]["LangHndRead"].ToString();
            lblllgw.Text = dt.Rows[0]["LangLocalWrt"].ToString();
            lbllgs.Text = dt.Rows[0]["LangLocalSpk"].ToString();
            lbllgr.Text = dt.Rows[0]["LangLocalRead"].ToString();
            //

            BindEdu(AppID);
            BindExprience(AppID);
            BindWork(AppID);
            bcimg.Src = "http://www.barcodesinc.com/generator/image.php?code=" + dt.Rows[0]["RegNo"].ToString() + "&style=197&type=C128B&width=300&height=50&xres=1&font=3";
         //   bcimg.Src = bd.Barcodedata(dt.Rows[0]["AppID"].ToString());

           // getPdf();
        }
    }
    public void BindEdu(string appid)
    {
        string sql = @"SELECT     Row_NUMBER() over(order by AppEduDtls.AppID )as RowNumber,  AppEduDtls.AppID, AppEduDtls.EduName, AppEduDtls.PassYr, AppEduDtls.InstUnivBoard, AppEduDtls.ObtMarks, AppEduDtls.Remarks
	                FROM         AppEduDtls  where AppEduDtls.AppID =" + appid + "";

        DataTable dte = dut.getDataTable(sql);
        GvEdu.DataSource = dte;
        GvEdu.DataBind();
    }
    public void BindExprience(string appid)
    {
        string sql="SELECT   ROW_NUMBER() over(order by AppID )as RowNumber,  AppID, convert(varchar,DateFrom,105)as DateFrom, convert(varchar,DateTo,105)as DateTo, Employer, Position, Responsibility FROM  AppExprience where AppID="+appid+"";
            DataTable dtexp=dut.getDataTable(sql);
        GvExp.DataSource=dtexp;
        GvExp.DataBind();
    }
    public void BindWork(string appid)
    {
        string sql = "SELECT   ROW_NUMBER() over(order by AppID )as RowNumber,  AppID,  ProjectName, Year, Location, Client, ProjectFeature, Position, Activities FROM  AppWork where AppID=" + appid + "";
        DataTable dtw = dut.getDataTable(sql);
        gveWork.DataSource = dtw;
        gveWork.DataBind();
    }
    public static void PrintWebControl(Control ctrl, string Script)
    {
        StringWriter stringWrite = new StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
        if (ctrl is WebControl)
        {
            Unit w = new Unit(100, UnitType.Percentage); ((WebControl)ctrl).Width = w;
        }
        Page pg = new Page();
        pg.EnableEventValidation = false;
        if (Script != string.Empty)
        {
            pg.ClientScript.RegisterStartupScript(pg.GetType(), "PrintJavaScript", Script);
        }
        HtmlForm frm = new HtmlForm();
        pg.Controls.Add(frm);
        frm.Attributes.Add("runat", "server");
        frm.Controls.Add(ctrl);
        pg.DesignerInitialize();
        pg.RenderControl(htmlWrite);
        string strHTML = stringWrite.ToString();
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(@"<link href='icdsadvt.css' rel='stylesheet' type='text/css' />");
        HttpContext.Current.Response.Write(@"<link herf='../styles/site.css' rel=;stylesheet' typ='text/css' />");
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();
    }
    public void Export()
    {
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=Panel.pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);      
        pnlvw.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
       
        Response.End();

        //var client = new WebClient();
        //var buffer = client.DownloadData(pdfPath);
    }
    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {

        PrintWebControl(pnlvw, string.Empty);
       
    }
}