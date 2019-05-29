using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Admin_ViewPrint : System.Web.UI.Page
{
    ClsCS dut = new ClsCS();

    DataBindfn bd = new DataBindfn();
    string AppID = "";
    string photo = "";
    string sign = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["RegNo"] != null)
            {
                //Bindfinal(Request.QueryString["reg"].ToString());
                //BindData(Request.QueryString["reg"].ToString());
                Bindfinal(Session["RegNo"].ToString());
                BindData(Session["RegNo"].ToString());
            }
        }
    }
    DataTable dtregno = new DataTable();
    public int k = 0;

    string apno = "";

    public void Bindfinal(string regno)
    {
        apno = regno;
        BindData(regno);
    }

    private void bindprint(string photo,string sign)
    {
        
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
         server control at run time. */
    }

    public void BindData(string regno)
    {       
            string sql = @"select *
        from
		(
			select AE.AppID, PM.PositionName, PM.PositionType,AE.ApplicantName,(APP.DistrictName)appdist,AE.FatherName,
			AE.MotherName, Convert(varchar(20),AE.DOB,106) as DOB, AE.Age, 
			CASE AE.Gender WHEN 1 THEN 'Male' ELSE 'Female' END AS Gender, 
			CASE AE.IsIndian WHEN 'Y' THEN 'Indian' END AS IsIndian, 
			CASE AE.IsBihar WHEN 'Y' THEN 'Yes' ELSE 'No' END AS IsBihar,
			RB.DistrictName ROB_District,     
			RB.ProjectName ROB_Block,      
			CASE AE.DomicileCertificateNo WHEN '' THEN 'N/A' ELSE AE.DomicileCertificateNo END AS DomicileCertificateNo, + case Convert(varchar(20),AE.DomicileCertificateDate,106) when '01 Jan 1900' then '' else '  Date :' + Convert(varchar(20),AE.DomicileCertificateDate,106) end as Dcdate,
			CASE AE.CasteCertificateNo WHEN '' THEN 'N/A' ELSE AE.CasteCertificateNo END AS CasteCertificateNo, + case Convert(varchar(20),AE.CasteCertificateDate,106) when '01 Jan 1900' then '' else '        Date :' + Convert(varchar(20),AE.CasteCertificateDate,106) end as Ccdate,
			CASE AE.IsHandicapped WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS IsHandicapped,
			CASE AE.HandicappedCerticateNo WHEN '' THEN 'N/A' ELSE AE.HandicappedCerticateNo END AS HandicappedCerticateNo,
			CASE AE.IsFreedomFighter WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS IsFreedomFighter,
			CASE AE.FreedomFighterCerticateNo WHEN '' THEN 'N/A' ELSE AE.FreedomFighterCerticateNo END AS FreedomFighterCerticateNo,
			CASE AE.ProofOf_Identification WHEN 1 THEN 'Voter ID' WHEN 2 THEN 'Adhar Card' WHEN 3 THEN 'DL' WHEN 4 THEN 'PAN' ELSE 'Other' END AS ProofOf_Identification,
			AE.IdentificationNo,
			AE.Mobile, CASE AE.Email WHEN '' THEN 'N/A' ELSE AE.Email END AS Email, 
			AE.P_Address, DM_PADD.DistrictName P_District, AE.P_pincode, 
			case isnull(AE.P_StateID,0) when 0 then 'Out of Bihar' else 'Bihar' End P_State,
			AE.C_Address, '' C_District, AE.C_pincode, '' C_State,
			CASE AE.ExpWithICDS WHEN 'Y' THEN 'Yes' ELSE 'No' END AS ExpWithICDS,
			CASE AE.LangEngRead WHEN 1 THEN 'Yes' WHEN 2 THEN 'No' ELSE 'N/A' END AS LangEngRead,
			CASE AE.LangEngWrt WHEN 1 THEN 'Yes' WHEN 2 THEN 'No' ELSE 'N/A' END AS LangEngWrt, 
			CASE AE.LangEngSpk WHEN 1 THEN 'Yes' WHEN 2 THEN 'No' ELSE 'N/A' END AS LangEngSpk, 
			CASE AE.LangHindiRead WHEN 1 THEN 'Yes' WHEN 2 THEN 'No' ELSE 'N/A' END AS LangHindiRead,
			CASE AE.LangHindiWrt WHEN 1 THEN 'Yes' WHEN 2 THEN 'No' ELSE 'N/A' END AS LangHindiWrt, 
			CASE AE.LangHindiSpk WHEN 1 THEN 'Yes' WHEN 2 THEN 'No' ELSE 'N/A' END AS LangHindiSpk, 
			CASE AE.IsComputerKnowledge WHEN 'Y' THEN 'Yes' ELSE 'No' END AS IsComputerKnowledge,
			AE.PhotoUrl,AE.SignUrl, AE.RegNo, AE.Status, CM.Category,Convert(varchar(20),AE.EntryDate,106) as date
			FROM  ApplicationEntry AE  
			INNER JOIN
			(
				Select dm.DistrictID,pm.ProjectID,dm.DistrictName,pm.ProjectName from DistrictMaster dm inner join ProjectMaster pm
				on dm.districtid=pm.distID
				Union all 
				Select '0' DistrictID, '0' ProjectID, '' DistrictName,'' ProjectName
			) RB on isnull(AE.ApplicantDistrictID,0)=RB.DistrictID and isnull(AE.ApplicantBlockID,0) = RB.ProjectID
			INNER JOIN PositionMaster PM on AE.PositionID=PM.PositionID
			INNER JOIN CategoryMaster CM on AE.Category=CM.CategoryID
			INNER JOIN 
			(
				Select dm.DistrictID ,dm.DistrictName  from DistrictMaster dm
				Union all 
				Select '0' DistrictID,  '' DistrictName
			) DM_PADD on isnull(AE.P_DistrictID,0) = DM_PADD.DistrictID
			INNER JOIN 
			(
				Select dm.DistrictID, '[District : '+dm.DistrictName+']' DistrictName  from DistrictMaster dm 
				Union all Select '0' DistrictID, '[State Level]' DistrictName
			) APP on isnull(AE.ApplyForDistrictID,0) = APP.DistrictID
			WHERE (AE.RegNo ='" + regno + @"' )
		)  t";
        DataTable dt = dut.getDataTable(sql);
        if (dt.Rows.Count > 0)
        {
            lblPostType.Text = dt.Rows[0]["Positiontype"].ToString();
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
            Repeater2.DataSource = dt;
            Repeater2.DataBind();
            AppID = dt.Rows[0]["AppID"].ToString();
            lblapplieddist.Text = dt.Rows[0]["appdist"].ToString();
            //s photo = dt.Rows[0]["PhotoUrl"].ToString();

            sign = dt.Rows[0]["SignUrl"].ToString();

            lblreg.Text = dt.Rows[0]["RegNo"].ToString();
            lblpost.Text = dt.Rows[0]["PositionName"].ToString();
            lblname.Text = dt.Rows[0]["ApplicantName"].ToString();
            lblCategory.Text = dt.Rows[0]["Category"].ToString();
            if(lblCategory.Text == "Gen" || lblCategory.Text == "Gen-Res")
            {
                domiciletr.Visible = false;
                castetr.Visible = false;
            }
            else
            {
                domiciletr.Visible = true;
                castetr.Visible = true;
            }
            lbldob.Text = dt.Rows[0]["DOB"].ToString();
            lblagea.Text = dt.Rows[0]["Age"].ToString();
            lblResid.Text = dt.Rows[0]["IsBihar"].ToString();
            lblfathhusb.Text = dt.Rows[0]["FatherName"].ToString();
            lblMothers.Text = dt.Rows[0]["MotherName"].ToString();
            lblpstate.Text = dt.Rows[0]["P_State"].ToString();
            if (lblpstate.Text == "OTHER")
            {
                lblpstate.Text = "OTHER" + " " + dt.Rows[0]["C_State"].ToString();
            }
            //lblpstate1.Text = dt.Rows[0]["C_State"].ToString();
            //if (lblpstate1.Text == "OTHER")
            //{
            //    lblpstate1.Text = "OTHER" + " " + dt.Rows[0]["C_State"].ToString();
            //}
            lblpdist.Text = dt.Rows[0]["P_District"].ToString();
            //lblpdist1.Text = dt.Rows[0]["C_District"].ToString();
            //if (lblpdist1.Text == "OTHER")
            //{
            //    lblpdist1.Text = "OTHER" + " " + dt.Rows[0]["C_District"].ToString();
            //}
            icdsexpir.Text = dt.Rows[0]["ExpWithICDS"].ToString();
            lblpadd.Text = dt.Rows[0]["P_Address"].ToString();
            lblpadd1.Text = dt.Rows[0]["C_Address"].ToString();
            lblppin.Text = dt.Rows[0]["P_Pincode"].ToString();
           // lblppin1.Text = dt.Rows[0]["C_Pincode"].ToString();
            lblmobileno.Text = dt.Rows[0]["Mobile"].ToString();
            lblemailid.Text = dt.Rows[0]["Email"].ToString();
            lblident.Text = dt.Rows[0]["ProofOf_Identification"].ToString();
            lblhandicapped.Text = dt.Rows[0]["IsHandicapped"].ToString();
            if(lblhandicapped.Text == "No")
            {
                handitr.Visible = false;
            }
            else
            {
                handitr.Visible = true;
                lblhandicappedcerti.Text = dt.Rows[0]["HandicappedCerticateNo"].ToString();
            }
            
            lblfreedom.Text = dt.Rows[0]["IsFreedomFighter"].ToString();
            if(lblfreedom.Text == "No")
            {
                freedomtr.Visible = false;
            }
            else
            {
                freedomtr.Visible = true;
                lblfreedomcerti.Text = dt.Rows[0]["FreedomFighterCerticateNo"].ToString();
            }
            lbldistrictname.Text = dt.Rows[0]["ROB_District"].ToString();
            lblblockname.Text = dt.Rows[0]["ROB_Block"].ToString();
            lbler.Text = dt.Rows[0]["LangEngRead"].ToString();
            lblew.Text = dt.Rows[0]["LangEngWrt"].ToString();
            lbles.Text = dt.Rows[0]["LangEngSpk"].ToString();
            lblhr.Text = dt.Rows[0]["LangHindiRead"].ToString();
            lblhw.Text = dt.Rows[0]["LangHindiWrt"].ToString();
            lblhs.Text = dt.Rows[0]["LangHindiSpk"].ToString();
            lblcomputerknowledge.Text = dt.Rows[0]["IsComputerKnowledge"].ToString();
            lblresiddomicile.Text = dt.Rows[0]["DomicileCertificateNo"].ToString();
            lblrddate.Text = dt.Rows[0]["Dcdate"].ToString();
            lblresidcaste.Text = dt.Rows[0]["CasteCertificateNo"].ToString();
            lblccdate.Text = dt.Rows[0]["Ccdate"].ToString();
            lblsex.Text = dt.Rows[0]["Gender"].ToString();
            lblident0.Text = dt.Rows[0]["IdentificationNo"].ToString();
            //place.Text = dt.Rows[0]["ROB_District"].ToString();
            date.Text = dt.Rows[0]["date"].ToString();
            BindEdu(AppID);
            BindExprience(AppID);
            pnlvw.Visible = true;
            bindprint(photo,sign);
        }
    }

    public void BindEdu(string appid)
    {
        string sql = @"SELECT  Row_NUMBER() over(order by AppQualification.AppID )as RowNumber, AppQualification.AppID, 
        QualificationMaster.QualificationName, AppQualification.InstUnivBoard, AppQualification.PassYr, AppQualification.Percentage, 
        AppQualification.Remarks, AppQualification.Special, 
        AppQualification.Status
        FROM  AppQualification INNER JOIN QualificationMaster ON AppQualification.QualificationId = QualificationMaster.QualificationID
        WHERE (AppQualification.AppID = " + appid + ") ";
        
        DataTable dte = dut.getDataTable(sql);
        GvEdu.DataSource = dte;
        GvEdu.DataBind();
    }

    public void BindExprience(string appid)
    {
        string strtotal = string.Empty;
        int j = 0;
        string sql = @"SELECT ROW_NUMBER() over(order by AE.AppID )as RowNumber,EM.ExperienceName, AE.AppID, convert(varchar,AE.DateFrom,105) as DateFrom, 
        convert(varchar, AE.DateTo, 105) as DateTo, AE.Employer, AE.Designation, AE.AreaOfWork,AE.TotalExpMnth FROM  AppExprience AE
        inner join ExperienceMaster EM on AE.ExperienceID = EM.ExperienceID  where AE.AppID =" + appid + "  and AE.Status=1 and EM.Status='A'";
        DataTable dtexp = dut.getDataTable(sql);
        gveWork.DataSource = dtexp;
        gveWork.DataBind();
        for (int i = 0; i < gveWork.Rows.Count; i++)
        {
            Label lbltotal = (Label)gveWork.Rows[i].FindControl("lbltotalexpauto");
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