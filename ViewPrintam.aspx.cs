using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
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
//using iTextSharp.text;
//using System.IO;
//using iTextSharp.text.html.simpleparser;
//using iTextSharp.text.pdf;


public partial class Admin_ViewPrint : System.Web.UI.Page
{
    ClsCS dut = new ClsCS();
    DataBindfn bd = new DataBindfn();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
         Bindfinal();
           //BindDAta("101604201");
            //PrintWebControl(pnlvw, string.Empty);
        }
    }
     DataTable dtregno = new DataTable();
    public int k=0;
    
    string apno="";
    
	public void Bindfinal()
    {
      string sql="select RegNo from ApplicationEntry";
       DataTable dtregno = dut.getDataTable(sql);
        if (dtregno.Rows.Count > 0)
        {
         for(k=0;k<=dtregno.Rows.Count;k++)
         {
          apno=dtregno.Rows[k]["RegNo"].ToString();
           BindDAta(dtregno.Rows[k]["RegNo"].ToString());
          
         }
        }
    }
    private void bindprint()
    {
    string path = Server.MapPath("pdf");

    // Response.ContentType = "application/pdf";
       // Response.AddHeader("content-disposition", "attachment;filename="+apno+".pdf");
       // Response.Cache.SetCacheability(HttpCacheability.NoCache);

        StringWriter stringWriter = new StringWriter();
        HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);

        pnlvw.RenderControl(htmlTextWriter);

        StringReader stringReader = new StringReader(stringWriter.ToString());
        
        Document Doc = new Document(PageSize.A4, 0, 0, 0, 0);
        HTMLWorker htmlparser = new HTMLWorker(Doc);
       // PdfWriter.GetInstance(Doc, Response.OutputStream);
		PdfWriter.GetInstance(Doc, new FileStream(path + "/"+apno+".pdf", FileMode.Create));
        Doc.Open();
        htmlparser.Parse(stringReader);
        Doc.Close();
        
       
    }
    public override void VerifyRenderingInServerForm(Control control)
	{
	 /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
	  server control at run time. */
	}
    public void BindDAta(string regno)
    {
        // Session["AppID"] = "1";

//        string sql = @"SELECT     ApplicationEntry.AppID, ApplyTypeMaster.ApplyTypeID, ApplyTypeMaster.ApplyType, CategoryMaster.Category, ApplicationEntry.Name, ApplicationEntry.FatherName, 
//                      ApplicationEntry.MotherName, Convert(varchar(20),ApplicationEntry.DOB,106) as DOB, ApplicationEntry.Age, CASE ApplicationEntry.Gender WHEN 1 THEN 'Male' ELSE 'Female' END AS Gender, 
//                      CASE ApplicationEntry.IsIndian WHEN 'Y' THEN 'Indian' END AS IsIndian, CASE ApplicationEntry.IsBihar WHEN 'y' THEN 'Yes' ELSE 'No' END AS IsBihar, 
//                      ApplicationEntry.Marital, 
//                       ApplicationEntry.DcNo + '    Date :' + Convert(varchar(20),ApplicationEntry.DcDT,106) as DcNo, 
//					  ApplicationEntry.CcNo + '    Date :' + Convert(varchar(20),ApplicationEntry.CcDt,106) as CcNo, 
//                      CASE ApplicationEntry.ID WHEN 1 THEN 'Voter ID' WHEN 2 THEN 'Adhar Card' WHEN 3 THEN 'DL' WHEN 4 THEN 'PAN' ELSE 'Other' END AS ID, 
//                      ApplicationEntry.IdNo, ApplicationEntry.PanNo, DistrictMaster.DistrictName,ApplicationEntry.tdist, StateMaster.Sname,ApplicationEntry.tstate, ApplicationEntry.PAdd, ApplicationEntry.Pincode,ApplicationEntry.tdist1,ApplicationEntry.tstate1, 
//                      ApplicationEntry.RAdd, ApplicationEntry.RPinCode, ApplicationEntry.Email, ApplicationEntry.MobNo,ApplicationEntry.OtherTraining, 
//                      CASE ApplicationEntry.LEngREAD WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LEngREAD, 
//                      CASE ApplicationEntry.LEngWRITE WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LEngWRITE, 
//                      CASE ApplicationEntry.LEngSpeech WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LEngSpeech, 
//                      CASE ApplicationEntry.LHinREAD WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LHinREADwhen, 
//                      CASE ApplicationEntry.LHinWRITE WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LHinWRITE, 
//                      CASE ApplicationEntry.LHinSpeech WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LHinSpeech, 
//                      CASE ApplicationEntry.LOtherREAD WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LOtherREAD, 
//                      CASE ApplicationEntry.LOtherWRITE WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LOtherWRITE, 
//                      CASE ApplicationEntry.LOtherSpeech WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LOtherSpeech, ApplicationEntry.PhotoUrl, 
//                      ApplicationEntry.SignUrl, ApplicationEntry.RegNo, ApplicationEntry.Status, ApplicationEntry.Cat
//                      FROM  ApplicationEntry INNER JOIN
//                      ApplyTypeMaster ON ApplicationEntry.ApplyTypeID = ApplyTypeMaster.ApplyTypeID INNER JOIN
//                      DistrictMaster ON ApplicationEntry.PDistrictID = DistrictMaster.DistrictID AND ApplicationEntry.RDistrictID = DistrictMaster.DistrictID INNER JOIN
//                      StateMaster ON ApplicationEntry.PState = StateMaster.SID AND ApplicationEntry.RState = StateMaster.SID INNER JOIN
//                      CategoryMaster ON ApplicationEntry.Cat = CategoryMaster.CategoryID
//                     WHERE     (ApplicationEntry.RegNo = '" + Request.QueryString["reg"].ToString()+"')";//'" + Request.QueryString["appreg"].ToString() + "') ";
//*************************************************************************************************************************************************************************
        string sql = @"select main.*,
padd.DistrictName as pDistrictName,padd.tdist,padd.Sname as pSname,padd.tstate,padd.PAdd, padd.Pincode,
radd.DistrictName as rDistrictName,radd.tdist1,radd.Sname as rSname,radd.tstate1,radd.RAdd, radd.RPinCode
 from(
select ApplicationEntry.AppID, ApplyTypeMaster.ApplyTypeID, ApplyTypeMaster.ApplyType, CategoryMaster.Category, 
ApplicationEntry.Name, ApplicationEntry.FatherName,
ApplicationEntry.MotherName, Convert(varchar(20),ApplicationEntry.DOB,106) as DOB, ApplicationEntry.Age, 
					  CASE ApplicationEntry.Gender WHEN 1 THEN 'Male' ELSE 'Female' END AS Gender, 
                      CASE ApplicationEntry.IsIndian WHEN 'Y' THEN 'Indian' END AS IsIndian, CASE ApplicationEntry.IsBihar WHEN 'y' THEN 'Yes' ELSE 'No' END AS IsBihar, 
                      ApplicationEntry.Marital,
 ApplicationEntry.DcNo + case Convert(varchar(20),ApplicationEntry.DcDT,106) when '01 Jan 1900' then '' else '  Date :' + Convert(varchar(20),ApplicationEntry.DcDT,106) end as DcNo,
 ApplicationEntry.CcNo + case Convert(varchar(20),ApplicationEntry.CcDt,106) when '01 Jan 1900' then '' else '        Date :' + Convert(varchar(20),ApplicationEntry.CcDt,106) end as CcNo,
 CASE ApplicationEntry.ID WHEN 1 THEN 'Voter ID' WHEN 2 THEN 'Adhar Card' WHEN 3 THEN 'DL' WHEN 4 THEN 'PAN' ELSE 'Other' END AS ID,
 ApplicationEntry.IdNo, ApplicationEntry.PanNo,
  ApplicationEntry.Email, ApplicationEntry.MobNo,ApplicationEntry.OtherTraining,
 CASE ApplicationEntry.LEngREAD WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LEngREAD, 
                      CASE ApplicationEntry.LEngWRITE WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LEngWRITE, 
                      CASE ApplicationEntry.LEngSpeech WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LEngSpeech, 
                      CASE ApplicationEntry.LHinREAD WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LHinREADwhen, 
                      CASE ApplicationEntry.LHinWRITE WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LHinWRITE, 
                      CASE ApplicationEntry.LHinSpeech WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LHinSpeech, 
                      CASE ApplicationEntry.LOtherREAD WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LOtherREAD, 
                      CASE ApplicationEntry.LOtherWRITE WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LOtherWRITE, 
                      CASE ApplicationEntry.LOtherSpeech WHEN 1 THEN 'Good' WHEN 2 THEN 'Fair' ELSE 'Poor' END AS LOtherSpeech,
					  ApplicationEntry.PhotoUrl,ApplicationEntry.SignUrl, ApplicationEntry.RegNo, ApplicationEntry.Status, ApplicationEntry.Cat

FROM  ApplicationEntry INNER JOIN
                     ApplyTypeMaster ON ApplicationEntry.ApplyTypeID = ApplyTypeMaster.ApplyTypeID inner join
					 CategoryMaster on ApplicationEntry.Cat = CategoryMaster.CategoryID
WHERE (ApplicationEntry.RegNo ='"+ regno +"'))as main "+
@"left join(
SELECT        DistrictMaster.DistrictName, ApplicationEntry.tdist, ApplicationEntry.tstate, ApplicationEntry.PAdd, ApplicationEntry.Pincode, StateMaster.Sname, 
                         ApplicationEntry.PState,AppID
FROM            ApplicationEntry INNER JOIN
                         DistrictMaster ON ApplicationEntry.PDistrictID = DistrictMaster.DistrictID INNER JOIN
                         StateMaster ON ApplicationEntry.PState = StateMaster.SID) as padd on main.AppID = padd.AppID
left join
(SELECT        DistrictMaster.DistrictName, ApplicationEntry.RDistrictID, ApplicationEntry.tdist1, ApplicationEntry.tstate1, ApplicationEntry.RAdd, ApplicationEntry.RPinCode, 
                         ApplicationEntry.AppID, StateMaster.Sname, ApplicationEntry.RState
FROM            ApplicationEntry INNER JOIN
                         DistrictMaster ON ApplicationEntry.RDistrictID = DistrictMaster.DistrictID INNER JOIN
                         StateMaster ON ApplicationEntry.RState = StateMaster.SID) as radd on main.AppID = radd.AppID
";
//WHERE (ApplicationEntry.RegNo ='" + Request.QueryString["reg"].ToString()+"')
        DataTable dt = dut.getDataTable(sql);
        if (dt.Rows.Count > 0)
        {

            string AppID = dt.Rows[0]["AppID"].ToString();
            //Photo.Src = dt.Rows[0]["PhotoUrl"].ToString();
            //Sign.Src = dt.Rows[0]["SignUrl"].ToString();
            lblreg.Text = dt.Rows[0]["RegNo"].ToString();
            lblpost.Text = dt.Rows[0]["ApplyType"].ToString();
            lblname.Text = dt.Rows[0]["Name"].ToString();
            //lblnat.Text = dt.Rows[0]["IsIndian"].ToString();
            lblCategory.Text = dt.Rows[0]["Category"].ToString();
            lbldob.Text = dt.Rows[0]["DOB"].ToString();
            lblagea.Text = dt.Rows[0]["Age"].ToString();
            lblResid.Text = dt.Rows[0]["IsBihar"].ToString();
            lblfathhusb.Text = dt.Rows[0]["FatherName"].ToString();
            lblMothers.Text = dt.Rows[0]["MotherName"].ToString();

            lblpstate.Text = dt.Rows[0]["pSname"].ToString();
            if (lblpstate.Text == "OTHER")
            {
                lblpstate.Text = "OTHER" + " " + dt.Rows[0]["tstate"].ToString();
            }
            lblpstate1.Text = dt.Rows[0]["rSname"].ToString();
            if (lblpstate1.Text == "OTHER")
            {
                lblpstate1.Text = "OTHER" + " " + dt.Rows[0]["tstate1"].ToString();
            }

            lblpdist.Text = dt.Rows[0]["pDistrictName"].ToString();
            if (lblpdist.Text == "OTHER")
            {
                lblpdist.Text = "OTHER" + " " + dt.Rows[0]["tdist"].ToString();
            }
            lblpdist1.Text = dt.Rows[0]["rDistrictName"].ToString();
            if (lblpdist1.Text == "OTHER")
            {
                lblpdist1.Text = "OTHER" +" "+ dt.Rows[0]["tdist1"].ToString();
            }

            lblpadd.Text = dt.Rows[0]["PAdd"].ToString();
            lblpadd1.Text = dt.Rows[0]["RAdd"].ToString();
            lblppin.Text = dt.Rows[0]["Pincode"].ToString();
            lblppin1.Text = dt.Rows[0]["RPinCode"].ToString();
            lblmobileno.Text = dt.Rows[0]["MobNo"].ToString();
            lblemailid.Text = dt.Rows[0]["Email"].ToString();
            lblident.Text = dt.Rows[0]["ID"].ToString();
            if (lblident.Text == "OTHER")
            {
                lblident0.Text = "ID Proof :" +" "+ dt.Rows[0]["IdNo"].ToString();
            }
            else
            {
                lblident0.Text = "";
            }
            lblpan.Text = dt.Rows[0]["PanNo"].ToString();
            //languge
            lblew.Text = dt.Rows[0]["LEngWRITE"].ToString();
            lbles.Text = dt.Rows[0]["LEngSpeech"].ToString();
            lbler.Text = dt.Rows[0]["LEngREAD"].ToString();
            lblhw.Text = dt.Rows[0]["LHinWRITE"].ToString();
            lblhs.Text = dt.Rows[0]["LHinSpeech"].ToString();
            lblhr.Text = dt.Rows[0]["LHinREADwhen"].ToString();
            lblllgw.Text = dt.Rows[0]["LOtherWRITE"].ToString();
            lbllgs.Text = dt.Rows[0]["LOtherSpeech"].ToString();
            lbllgr.Text = dt.Rows[0]["LOtherREAD"].ToString();
            lblresiddomicile.Text = dt.Rows[0]["DcNo"].ToString();
            lblresidcaste.Text = dt.Rows[0]["CcNo"].ToString();
            if (lblresiddomicile.Text != "")
            {
                lblresiddomicile.Text = dt.Rows[0]["DcNo"].ToString();
            }
            else
            {
                lblresiddomicile.Text = "";
            }
            if (lblresidcaste.Text != "")
            {
                lblresidcaste.Text = dt.Rows[0]["CcNo"].ToString();
            }
            else
            {
                lblresidcaste.Text = "";
            }
            lblsex.Text = dt.Rows[0]["Gender"].ToString();
            lblotherlaguage1.Text = dt.Rows[0]["OtherTraining"].ToString();
            //

            BindEdu(AppID);
            BindExprience(AppID);
           // BindWork(AppID);
           // bcimg.Src = "http://www.barcodesinc.com/generator/image.php?code=" + dt.Rows[0]["RegNo"].ToString() + "&style=197&type=C128B&width=300&height=50&xres=1&font=3";
            //   bcimg.Src = bd.Barcodedata(dt.Rows[0]["AppID"].ToString());
            pnlvw.Visible = true;
            // getPdf();
            
          bindprint();
           //PrintWebControl(pnlvw, string.Empty);
        }
    }
    public void BindEdu(string appid)
    {
        string sql = @"SELECT  Row_NUMBER() over(order by AppEduDtls.AppID )as RowNumber, AppEduDtls.AppID, EduMaster.EduName, AppEduDtls.InstUnivBoard, AppEduDtls.PassYr, AppEduDtls.TotalMarks, AppEduDtls.ObtMarks, AppEduDtls.Percentage, 
                      AppEduDtls.Remarks, AppEduDtls.Special, Case AppEduDtls.Grad when '--Select One--' then '' else AppEduDtls.Grad end as Grad,
                     AppEduDtls.Staus
                    FROM  AppEduDtls INNER JOIN EduMaster ON AppEduDtls.EduID = EduMaster.EduID
                    WHERE (AppEduDtls.AppID = " + appid+") and AppEduDtls.Staus='1'";//=" + appid + "";

        DataTable dte = dut.getDataTable(sql);
        GvEdu.DataSource = dte;
        GvEdu.DataBind();
    }
    public void BindExprience(string appid)
    {
        string strtotal = string.Empty;
        int j = 0;
        string sql = "SELECT   ROW_NUMBER() over(order by AppID )as RowNumber,  AppID, convert(varchar,DateFrom,105)as DateFrom, convert(varchar,DateTo,105)as DateTo, Employer, Position, Responsibility,TotalExpMnth FROM  AppExprience where AppID="+appid+" and Status='1'";//where AppID=" + appid + "";
        DataTable dtexp = dut.getDataTable(sql);
        gveWork.DataSource = dtexp;
        gveWork.DataBind();
        for (int i = 0; i < gveWork.Rows.Count; i++)
        {
            Label lbltotal= (Label)gveWork.Rows[i].FindControl("lbltotalexpauto");
            int k = Convert.ToInt16(lbltotal.Text);
            j = j + k;
        }
        tdtotal.InnerText = j.ToString();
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
        HttpContext.Current.Response.Write(@"<link href='../Careers/icdsadvt.css' rel='stylesheet' type='text/css' />");
        HttpContext.Current.Response.Write(@"<link herf='../styles/site.css' rel=;stylesheet' typ='text/css' />");
        HttpContext.Current.Response.Write(strHTML);
        HttpContext.Current.Response.Write("<script>window.print();</script>");
        HttpContext.Current.Response.End();
    }
    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        PrintWebControl(pnlvw, string.Empty);
    }
}