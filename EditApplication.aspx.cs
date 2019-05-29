using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Careers_EditApplicationform : System.Web.UI.Page
{
    DataBindfn bd = new DataBindfn();
    private int _MaxUserphotoWidth = 200;
    private int _MaxUserphotoHeight = 230;
    private int _MaxUsersingWidth = 140;
    private int _MaxUsersingHeight = 60;
 

    ClsCS dut = new ClsCS();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            DateTime d = DateTime.Now;
            DateTime cDate = new DateTime(2020, 05, 07, 18, 00, 00);
            if (cDate < d)
            {
                Response.Redirect("Closing.aspx");
            }
            if (!IsPostBack)
            {
                if (Session["MobileNo"] != null)
                {

                    txtmob.Text = Session["MobileNo"].ToString();

                    Session["MobileNo"] = null;
                    bindpost();
                    bindcat();
                    txtdob.Text = "";
                    binddis();
                    districtbind();
                    bindProj();
                    bindstate();
                    //BindQualificationFirstRow();

                    //BindWorkFirstRow();
                    FillCapctha();
                    UP1.Update();
                    
                    ddlfreedomfighter.SelectedValue = "N";
                    //-----------------------------------------------Hide and Show Start here
                    addressrow.Visible = false;
                    edurow.Visible = false;
                    workrow.Visible = false;
                    langrow.Visible = false;
                    certificationrow.Visible = false;
                    captcharow.Visible = false;
                    Panel2.Visible = false;
                    //-----------------------------------------------Hide and Show end here
                    try
                    {
                        ddldistrict.SelectedValue = Session["AppliedDistrictId"].ToString();
                        ddldistrict_Applyfor.SelectedValue = Session["AppliedDistrictId"].ToString();
                        int disapplyfor = Convert.ToInt32(ddldistrict_Applyfor.SelectedValue);
                        Session["AppliedDistrictId"] = null;
                    }
                    catch (Exception ex)
                    {
                    }
                    //bindProjappliedfor();
                    lblcatmsg.Visible = false;  //lbl category message
                    lbllangcompmsg.Visible = false; //lbl COMPUTER Knowledge message
                                                    //-------------------------------------------------------------------
                    ten_a.Visible = false;
                    ten_adate.Visible = false;
                    Requiredtxthandicapped.Enabled = false;
                    Requiredtxthandicappedissuedate.Enabled = false;
                    //-------------------------------------------------------------------
                    nine_c.Visible = false;
                    nine_cdate.Visible = false;
                    Requiredtxtresidyn1.Enabled = false;
                    Requiredtxtdcdt.Enabled = false;
                    //------------------
                    nine_d.Visible = false;
                    nine_ddate.Visible = false;
                    Requiredtxtresidyn2.Enabled = false;
                    Requiredtxtccdt.Enabled = false;
                    //-------------------------------------------------------------------
                    eleven_a.Visible = false;
                    eleven_adate.Visible = false;
                    Requiredtxtfreedomfighter.Enabled = false;
                    Requiredtxtfreefighterissuedate.Enabled = false;
                    //-------------------------------------------------------------------
                    ddldistrict_Applyfor.Enabled = false;
                    ddldistrict.Enabled = false;

                    if (dllapplytype.SelectedValue == "9" || dllapplytype.SelectedValue == "10" || dllapplytype.SelectedValue == "13")  // applied For
                    {
                        tdapplyforblocklbl.Visible = false;
                        tdapplyforblockddl.Visible = false;
                    }
                    else
                    {
                        tdapplyforblocklbl.Visible = true;
                        tdapplyforblockddl.Visible = true;
                    }
                    BindQualificationgrid();
                    Bindexpgrid();
                    lblAgeMesg.Text = hf.Value;

                    BindData();
                }
                else
                    Response.Redirect("Default.aspx");
            }
            txtdob.Attributes.Add("readonly", "readonly");
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "pageLoad()");
        }
    }

    public void BindData()
    {
        Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select AppID from ApplicationEntry where Mobile=" + txtmob.Text + " and PositionID = " + dllapplytype.Text + ""))).Rows[0][0].ToString();
        string sql = @"SELECT [ID],[RegNo],[PositionID],[ApplyForDistrictID],[ApplicantName],[Category],[Gender],[FatherName],[MotherName],Format (DOB,'dd/MM/yyyy') as DOB,[Age],[IsIndian],[IsBihar],[ApplicantDistrictID],[ApplicantBlockID],[DomicileCertificateNo],Format (DomicileCertificateDate,'dd/MM/yyyy') as DomicileCertificateDate,[CasteCertificateNo],Format (CasteCertificateDate,'dd/MM/yyyy')  as CasteCertificateDate,[ExpWithICDS],[IsHandicapped],[HandicappedCerticateNo],Format (HanicappedCertificateDate,'dd/MM/yyyy')  as HanicappedCertificateDate,[IsFreedomFighter],[FreedomFighterCerticateNo],Format (FreedomFighterCerticateDate,'dd/MM/yyyy') as FreedomFighterCerticateDate,[ProofOf_Identification],[IdentificationNo],[Mobile],[AlternateMobile],[Email],[P_Address],[P_StateID],[P_DistrictID],[P_Pincode],[C_Address],[C_StateID],[C_DistrictID],[C_Pincode] FROM [ICDS_Vacancy].[dbo].[ApplicationEntry] where AppID = '" + Session["AppID"]+"'";
        DataTable dt = dut.getDataTable(sql);
        if (dt.Rows.Count > 0)
        {
            //lblposition.Text = dt.Rows[0]["PositionID"].ToString();
            //lblapplydistrict.Text = dt.Rows[0]["ApplyForDistrictID"].ToString();
            txtname.Text = dt.Rows[0]["ApplicantName"].ToString();
            ddlcat.SelectedValue = dt.Rows[0]["Category"].ToString();
            rdbgender.SelectedValue = dt.Rows[0]["Gender"].ToString();
            txtfather.Text = dt.Rows[0]["FatherName"].ToString();
            txtmother.Text = dt.Rows[0]["MotherName"].ToString();
            txtdob.Text = dt.Rows[0]["DOB"].ToString();
            lblAgeMesg.Text = dt.Rows[0]["Age"].ToString();
            ddldistrict.SelectedValue = dt.Rows[0]["ApplicantDistrictID"].ToString();
            ddlblock.SelectedValue = dt.Rows[0]["ApplicantBlockID"].ToString();
            txtresidyn1.Text = dt.Rows[0]["DomicileCertificateNo"].ToString();
            txtdcdt.Text = dt.Rows[0]["DomicileCertificateDate"].ToString();
            txtresidyn2.Text = dt.Rows[0]["CasteCertificateNo"].ToString();
            txtccdt.Text = dt.Rows[0]["CasteCertificateDate"].ToString();
            txthandicapped.Text = dt.Rows[0]["HandicappedCerticateNo"].ToString();
            txthandicappedissuedate.Text = dt.Rows[0]["HanicappedCertificateDate"].ToString();
            ddlhandicapped.SelectedValue = dt.Rows[0]["IsHandicapped"].ToString();
            txtfreedomfighter.Text = dt.Rows[0]["FreedomFighterCerticateNo"].ToString();
            txtfreefighterissuedate.Text = dt.Rows[0]["FreedomFighterCerticateDate"].ToString();
            ddlfreedomfighter.SelectedValue = dt.Rows[0]["IsFreedomFighter"].ToString();
            ddlIndetification.SelectedValue = dt.Rows[0]["ProofOf_Identification"].ToString();
            txtresidyn3.Text = dt.Rows[0]["IdentificationNo"].ToString();
            //txtmob.Text = dt.Rows[0]["Mobile"].ToString();
            txtemail.Text = dt.Rows[0]["Email"].ToString();



            if (ddlcat.SelectedValue == "5" || ddlcat.SelectedValue == "7")
            {
                dctr.Visible = false;
                cctr.Visible = false;
            }
            else
            {
                dctr.Visible = true;
                cctr.Visible = true;
            }

            //if (lblpstate.Text == "OTHER")
            //{
            //    lblpstate.Text = "OTHER" + " " + dt.Rows[0]["C_State"].ToString();
            //}
            //lblpstate1.Text = dt.Rows[0]["C_State"].ToString();
            //if (lblpstate1.Text == "OTHER")
            //{
            //    lblpstate1.Text = "OTHER" + " " + dt.Rows[0]["C_State"].ToString();
            //}

            //if (lblpdist1.Text == "OTHER")
            //{
            //    lblpdist1.Text = "OTHER" + " " + dt.Rows[0]["C_District"].ToString();
            //}

            if (ddlhandicapped.SelectedValue == "N")
            {
                handicertr.Visible = false;
            }
            else
            {
                handicertr.Visible = true;
                
            }

            if (ddlfreedomfighter.SelectedValue == "N")
            {
                freedontr.Visible = false;
            }
            else
            {
                freedontr.Visible = true;
            }
        }
    }
    void bindpost()
    {
        try
        {
            dllapplytype.DataSource = dut.getDataTable("SELECT PositionID, PositionName FROM PositionMaster where status=1 and PositionType = '" + Session["PostType"].ToString() + "' ORDER BY PositionName asc");
            dllapplytype.DataTextField = "PositionName";
            dllapplytype.DataValueField = "PositionID";
            dllapplytype.DataBind();
            dllapplytype.SelectedValue = Session["PostID"].ToString();
            Session["PostID"] = null;
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "bindpost()");
        }
    }

    void bindcat()
    {
        try
        {
            ddlcat.DataSource = dut.getDataTable("SELECT CategoryID, Category FROM CategoryMaster where status='A' Order by Cast(CategoryID as Int) asc");
            ddlcat.DataTextField = "Category";
            ddlcat.DataValueField = "CategoryID";
            ddlcat.DataBind();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "bindcat()");
        }
    }

    void binddis()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dut.getDataTable("SELECT DistrictID, DistrictName FROM DistrictMaster");
            ddlpdis.DataSource = dt;
            ddlpdis.DataTextField = "DistrictName";
            ddlpdis.DataValueField = "DistrictID";
            ddlpdis.DataBind();
            ddlrdis.DataSource = dt;
            ddlrdis.DataTextField = "DistrictName";
            ddlrdis.DataValueField = "DistrictID";
            ddlrdis.DataBind();
            dt.Dispose();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "binddis()");
        }
    }

    void bindstate()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dut.getDataTable("SELECT SID, Sname FROM StateMaster order by Cast(SID As int)");
            ddlpstate.DataSource = dt;
            ddlpstate.DataTextField = "Sname";
            ddlpstate.DataValueField = "SID";
            ddlpstate.DataBind();
            ddlrstate.DataSource = dt;
            ddlrstate.DataTextField = "Sname";
            ddlrstate.DataValueField = "SID";
            ddlrstate.DataBind();
            dt.Dispose();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "bindstate()");
        }
    }

    protected void GvEdu_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //Find the DropDownList in the Row
                string sql = @"exec USP_GetQualification " + Session["PostID"].ToString() + "";
                DropDownList dpEmpdept = (e.Row.FindControl("ddlQualification") as DropDownList);
                dpEmpdept.DataSource = sql;
                dpEmpdept.DataTextField = "QualificationName";
                dpEmpdept.DataValueField = "QualificationName";
                dpEmpdept.DataBind();

                //Select the Country of Customer in DropDownList
                string country = (e.Row.FindControl("lblGraduation") as Label).Text;
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "GvEdu_RowDataBound()");
        }
    }
    
    protected void btnRemedu_Click(object sender, EventArgs e)
    {
        
    }

    public static void Show(string message)
    {
        string cleanMessage = message.Replace("'", "\'");
        Page page = HttpContext.Current.CurrentHandler as Page;
        string script = string.Format("alert('{0}');", cleanMessage);
        if (page != null && !page.ClientScript.IsClientScriptBlockRegistered("alert"))
        {
            page.ClientScript.RegisterClientScriptBlock(page.GetType(), "alert", script, true /* addScriptTags */);
        }
    }   

    protected void btnapp_Click(object sender, EventArgs e)
    {
        Response.Redirect("Welcome.aspx");
    }

    protected void btncancel_Click(object sender, EventArgs e)
    {
      
    }

    public bool ValidatephotoDimensions(HttpPostedFile file )
    {
        using (Bitmap bitmap = new    Bitmap(file.InputStream, false))
        {
            if (bitmap.Width < _MaxUserphotoWidth        && bitmap.Height < _MaxUserphotoHeight)
                return true;
            return false;
        }
    }

    public bool ValidateSingDimensions(HttpPostedFile file)
    {
        using (Bitmap bitmap = new  Bitmap(file.InputStream, false))
        {
            if (bitmap.Width < _MaxUsersingWidth && bitmap.Height < _MaxUsersingHeight)
                return true;
            return false;
        }
    }

    public void SimpleFileMove(string sourceFile, string destinationFile)
    {
         System.IO.File.Move(sourceFile, destinationFile); 
    }

    protected void txtwto_TextChanged(object sender, EventArgs e)
     {
        binddate();
    }

    private void binddate()
    {
        try
        {
            int tot = 0;
            for (int i = 0; i < Gvexp.Rows.Count; i++)
            {
                TextBox txtwfrom = (TextBox)(Gvexp.Rows[i].FindControl("txtwfrom"));
                TextBox txtwto = (TextBox)(Gvexp.Rows[i].FindControl("txtwto"));
                TextBox txtwtotalexp = (TextBox)(Gvexp.Rows[i].FindControl("txtwtotalexp"));

                DateTime FromYear = DateTime.ParseExact(txtwfrom.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime ToYear = DateTime.ParseExact(txtwto.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);

                int Years = (ToYear.Year - FromYear.Year) * 12 + ToYear.Month - FromYear.Month;
                if (Years > 0)
                {
                    txtwtotalexp.Text = Years.ToString();
                    tot = tot + Years;
                }
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('From date shouldn't greater than To date !!!');", true);
            }
            Label lblwtotalmonth = ((Label)Gvexp.FooterRow.FindControl("lblwtotalmonth"));
            lblwtotalmonth.Text = tot.ToString();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "binddate()");
        }
    }

    #region Photo
    protected void btnUpdatePhoto_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;
        if (fuPhoto.HasFile)
        {
            if (fuPhoto.PostedFile.ContentLength > (50 * 1024))
            {
                dut.DisplayAJAXMessage(Page, "Image size must be less than or equal to 50 kb");
                return;
            }
            string ext = Path.GetExtension(fuPhoto.FileName).ToUpper();
            try
            {
                if (ext == ".JPG" || ext == ".JPEG" || ext == ".PNG")
                {
                    string imagepath = Server.MapPath("../UploadFiles/" + Session["AppID"] + "/" + "Photo" + Session["AppID"] + Path.GetExtension(fuPhoto.FileName));
                    string path = Server.MapPath("../UploadFiles/" + Session["AppID"]);
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    fuPhoto.SaveAs(imagepath);
                    if (dut.excuteSql(@"UPDATE ApplicationEntry SET PhotoUrl  = '../UploadFiles/" + Session["AppID"] + "/" + "Photo" + Session["AppID"] + Path.GetExtension(fuPhoto.FileName) + "' where AppID = " + Session["AppID"] + "") > 0)
                    {
                        Image6.ImageUrl = imagepath; //"../UploadFiles/" + Session["AppID"] + "/" + "Sign" + Session["AppID"] + Path.GetExtension(AsyncFileUpload2.FileName);
                        lblMsgSign.Text = "Sign upload Successfully !";
                    }
                    else
                    {
                        Show("Server busy...Please Try Again...");
                    }
                }
                else
                {
                    Show("Please Upload Valid Image File. Supported files are jpg/jpeg/png");
                }
            }
            catch (SystemException ex)
            {
                dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnUpdatePhoto_Click()");
            }
        }
    }
    #endregion

    #region Sign
    protected void btnUpdateSign_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;
        if (fuSign.HasFile)
        {
            if (fuSign.PostedFile.ContentLength > (20 * 1024))
            {
                lblMsgSign.Text = "Signature image size must be less than or equal to 20 kb";
                return;
            }
            string ext = Path.GetExtension(fuSign.FileName).ToUpper();
            try
            {
                if (ext == ".JPG" || ext == ".JPEG" || ext == ".PNG")
                {
                    string imagepath = Server.MapPath("../UploadFiles/" + Session["AppID"] + "/" + "Sign" + Session["AppID"] + Path.GetExtension(fuSign.FileName));
                    string path = Server.MapPath("../UploadFiles/" + Session["AppID"]);
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    fuSign.SaveAs(imagepath);
                    if (dut.excuteSql(@"UPDATE ApplicationEntry SET SignUrl  = '../UploadFiles/" + Session["AppID"] + "/" + "Sign" + Session["AppID"] + Path.GetExtension(fuSign.FileName) + "' where AppID = " + Session["AppID"] + "") > 0)
                    {
                        Image6.ImageUrl = imagepath; //"../UploadFiles/" + Session["AppID"] + "/" + "Sign" + Session["AppID"] + Path.GetExtension(AsyncFileUpload2.FileName);
                        lblMsgSign.Text = "Sign upload Successfully !";
                    }
                    else
                    {
                        Show("Server busy...Please Try Again...");
                    }

                }
                else
                {
                    Show("Please Upload Valid Image File. Supported files are jpg/jpeg/png");
                }
            }
            catch (SystemException ex)
            {
                dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnUpdateSign_Click()");
            }
        }
    }
    #endregion

    protected void GvEdu_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    /***********captch section *****************************/
    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            string combination = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 6; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            tdcaptcha.InnerText = captcha.ToString();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "FillCapctha()");
        }
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        FillCapctha();
    }

    string str, str1;
    private void districtbind()
    {
        try
        {
            str1 = @"SELECT DistrictID,DistrictName FROM DistrictMaster";
            if (dllapplytype.SelectedValue == "9")
                str1 += @" WHERE DistrictID NOT IN(1,8,12,34) ";
            else if (dllapplytype.SelectedValue == "10")
                str1 += @" WHERE DistrictID NOT IN(5,10,16,14,19,21,26,29,30,37,38) ";
            else
                str1 += @" ";
            DataTable dt1 = dut.getDataTable(str1);
            ddldistrict_Applyfor.DataSource = dt1;
            ddldistrict_Applyfor.DataTextField = "DistrictName";
            ddldistrict_Applyfor.DataValueField = "DistrictID";
            ddldistrict_Applyfor.DataBind();
            ddldistrict_Applyfor.Items.Insert(0, "--Select--");
            //--------------------------------------------------------------
            str = @"SELECT DistrictID,DistrictName FROM DistrictMaster";
            DataTable dt = dut.getDataTable(str);
            ddldistrict.DataSource = dt;
            ddldistrict.DataTextField = "DistrictName";
            ddldistrict.DataValueField = "DistrictID";
            ddldistrict.DataBind();
            ddldistrict.Items.Insert(0, "--Select--");

            dt.Dispose();
            dt1.Dispose();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "districtbind()");
        }
    }

    protected void ddldistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindProj();
    }

    protected void bindProj()
    {
        try
        {
            str = "SELECT ProjectID, ProjectName FROM ProjectMaster WHERE DistID=" + Session["AppliedDistrictId"] + " order by ProjectName asc";
            DataTable dt = dut.getDataTable(str);
            ddlblock.DataSource = dt;
            ddlblock.DataTextField = "ProjectName";
            ddlblock.DataValueField = "ProjectID";
            ddlblock.DataBind();
            ddlblock.Items.Insert(0, "--Select--");
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "bindProj()");
        }
    }

    protected void bindProjappliedfor()
    {
        try
        {
            str = "SELECT ProjectID, ProjectName FROM ProjectMaster WHERE DistID=" + Session["AppliedDistrictId"] + " order by ProjectName asc";
            DataTable dt = dut.getDataTable(str);
            ddlblock_Applyfor.DataSource = dt;
            ddlblock_Applyfor.DataTextField = "ProjectName";
            ddlblock_Applyfor.DataValueField = "ProjectID";
            ddlblock_Applyfor.DataBind();
            ddlblock_Applyfor.Items.Insert(0, "--Select--");
            dt.Dispose();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "bindProjappliedfor()");
        }
    }
    
    protected void ddlcat_SelectedIndexChanged(object sender, EventArgs e) // category
    {
        if(ddlcat.SelectedValue!="5")
        {
            lblcatmsg.Visible=true;
        }
        else
        {
            lblcatmsg.Visible=false;
        }
        //-------------------------
        if (ddlcat.SelectedValue == "6")
        {
            rdbgender.SelectedValue = "2";
        }
        else
        {
            rdbgender.SelectedValue = "0";
        }
        //-------------------------
        if ((ddlcat.SelectedValue == "5" || ddlcat.SelectedValue == "7"))
        {
           nine_c.Visible = false;
           nine_cdate.Visible = false;
           Requiredtxtresidyn1.Enabled = false;
           Requiredtxtdcdt.Enabled = false;
           //------------------
           nine_d.Visible = false;
           nine_ddate.Visible = false;
           Requiredtxtresidyn2.Enabled = false;
           Requiredtxtccdt.Enabled = false;
        }
        else
        {
            nine_c.Visible = true;
            nine_cdate.Visible = true;
            Requiredtxtresidyn1.Enabled = true;
            Requiredtxtdcdt.Enabled = true;
            //------------------
            nine_d.Visible = true;
            nine_ddate.Visible = true;
            Requiredtxtresidyn2.Enabled = true;
            Requiredtxtccdt.Enabled = true;
        }
    }


    protected void ddlfreedomfighter_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlfreedomfighter.SelectedValue == "Y")
        {
            eleven_a.Visible = true;
            eleven_adate.Visible = true;
            Requiredtxtfreedomfighter.Enabled = true;
            Requiredtxtfreefighterissuedate.Enabled = true;
        }
        else
        {
            eleven_a.Visible = false;
            eleven_adate.Visible = false;
            Requiredtxtfreedomfighter.Enabled = false;
            Requiredtxtfreefighterissuedate.Enabled = false;
        }
    }
    
    protected void ddldistrict_Applyfor_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindProjappliedfor();
    }

    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        if (tdcaptcha.InnerText != txtcap.Text)
        {
            dut.DisplayAJAXMessage(Page, "Please fill the Captcha in Right Formate");
            lblmsg.Text = "Please fill the Captcha in Right Formate";
            txtcap.Focus();
            return;
        }
        if (chkagree.Checked == false)
        {
            dut.DisplayAJAXMessage(Page, "First Check the I Agree Statement");
            lblmsg.Text = "First Check the I Agree Statement";
            return;
        }
        if (fuPhoto.HasFile == true)
        {
            string ext = Path.GetExtension(fuPhoto.FileName).ToUpper();
            if (ext == ".JPG" || ext == ".JPEG" || ext == ".PNG")
            {
                if (fuPhoto.PostedFile.ContentLength > (50 * 1024))
                {
                    dut.DisplayAJAXMessage(Page, "Image size must be less than or equal to 50 kb");
                    lblmsg.Text = "Image size must be less than or equal to 50 kb";
                    return;
                }
            }
            else
            {
                dut.DisplayAJAXMessage(Page, "Photo Should be in .jpg/.jpeg/.png");
                lblmsg.Text = "Photo Should be in .jpg/.jpeg/.png";
                return;
            }
        }
        else
        {
            dut.DisplayAJAXMessage(Page, "Select Photo Please");
            lblmsg.Text = "Select Photo Please";
            return;
        }
        if (fuSign.HasFile == true)
        {
            string ext1 = Path.GetExtension(fuSign.FileName).ToUpper();
            if (ext1 == ".JPG" || ext1 == ".JPEG" || ext1 == ".PNG")
            {
                if (fuSign.PostedFile.ContentLength > (20 * 1024))
                {
                    lblMsgSign.Text = "Signature image size must be less than or equal to 20 kb";
                    dut.DisplayAJAXMessage(Page, "Signature image size must be less than or equal to 20 kb");
                    return;
                }
            }
            else
            {
                dut.DisplayAJAXMessage(Page, "Signature Should be in .jpg/.jpeg/.png");
                lblmsg.Text = "Signature Should be in .jpg/.jpeg/.png";
                return;
            }
        }
        else
        {
            dut.DisplayAJAXMessage(Page, "Select valid singnature  file to upload");
            lblmsg.Text = "Select valid singnature  file to upload";
            return;
        }
        //////// end Photo validation //////////////////////////////////////////////////////////////////////
        
        //////////end captch section ////////////////////////////////////////////////////////////////
        string agree = string.Empty;
        string isindian = string.Empty;
        string postdist = string.Empty;
        string chkstatus = string.Empty;
        if (chkagree.Checked == true)
        {
            agree = "Yes";
            chkstatus = "Y";
        }
        else
        {
            dut.DisplayAJAXMessage(Page, "Check agree box");
            lblmsg.Text = "Check agree box";
            chkagree.Focus();
            return;
        }

        int postid = Convert.ToInt32(dllapplytype.SelectedValue.Length);
        string pos = string.Empty;
        if (postid == 1)
        {
            pos = "0" + dllapplytype.SelectedValue;
        }
        else
        {
            pos = dllapplytype.SelectedValue;
        }
        if (ddlIndetification.SelectedValue == "5")
        {
            if (txtresidyn3.Text == string.Empty)
            {
                dut.DisplayAJAXMessage(Page, "Please Fill Your Type Of ID.");
                lblmsg.Text = "Please Fill Your Type Of ID.";
                txtresidyn3.Focus();
                return;
            }
        }
       
        string imagepath = Server.MapPath("~/UploadFiles/" + Session["AppID"] + "/" + "Photo" + Session["AppID"] + Path.GetExtension(fuPhoto.FileName));
        string path = Server.MapPath("~/UploadFiles/" + Session["AppID"]);
        string dpathp = "~/UploadFiles/" + Session["AppID"] + "/" + "Photo" + Session["AppID"] + Path.GetExtension(fuPhoto.FileName);
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
        fuPhoto.SaveAs(imagepath);
        string signpath = string.Empty;
        string path1 = string.Empty;

        signpath = Server.MapPath("~/UploadFiles/" + Session["AppID"] + "/" + "Sign" + Session["AppID"] + Path.GetExtension(fuSign.FileName));
        path1 = Server.MapPath("~/UploadFiles/" + Session["AppID"]);
        string dpaths = "~/UploadFiles/" + Session["AppID"] + "/" + "Sign" + Session["AppID"] + Path.GetExtension(fuSign.FileName);
        if (!Directory.Exists(path1))
        {
            Directory.CreateDirectory(path1);
        }
        fuSign.SaveAs(signpath);
        bool a = false;
        //dut.OpenConnection();
        //SqlTransaction Tran;
        //Tran = dut.Sqlconn.BeginTransaction(IsolationLevel.Serializable);
        //dut.SqlCmd.Transaction = Tran;
        try
        {
            // Application Entry

            Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select AppID from ApplicationEntry where Id=" + hdnID.Value + ""))).Rows[0][0].ToString();
            Session["RegNo"] = ((DataTable)(dut.getDataTable_Trans(@"select RegNo from ApplicationEntry where Id=" + hdnID.Value + ""))).Rows[0][0].ToString();

            string str = " Update [dbo].[ApplicationEntry]  Set " +
                         " [IsAgree] = '1'," +
                         " [PhotoUrl] =  '" + dpathp + "'," +
                         " [SignUrl] = '" + dpaths + "'," +
                         " [UpdatedDate] = getdate() " +
                         " Where [ID] = " + hdnID.Value;

            if (dut.excuteSql(str.ToString()) > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Your Application for the " + positiontext + " is accepted!);", true);
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = false;
                edurow.Visible = true;
                workrow.Visible = false;
                langrow.Visible = false;
                certificationrow.Visible = false;
                captcharow.Visible = false;
                Panel2.Visible = false;
            }
            else
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Please try again...');", true);
            a = true;
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnsubmit_Click()");
        }
        finally { }
        if (a)
        {
            lblmsg.Text = "Your Application for the " + positiontext + " is Successfilly Submitted !";
            Response.Redirect("ViewPrint.aspx?reg=" + Session["RegNo"]);     //go to print page
        }
    }

    private static int CalculateAge(DateTime dateOfBirth)
    {
        int age = 0;
        age = DateTime.Now.Year - dateOfBirth.Year;
        if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
            age = age - 1;

        return age;
    }  

    static string CalculateYourAge(DateTime Dob)
    {
        
            //DateTime Now = DateTime.Now; 
            DateTime Now = DateTime.Parse("01/01/2019");

            int Years = new DateTime(Now.Subtract(Dob).Ticks).Year - 1;
            DateTime PastYearDate = Dob.AddYears(Years);
            int Months = 0;
            for (int i = 1; i <= 12; i++)
            {
                if (PastYearDate.AddMonths(i) == Now)
                {
                    Months = i;
                    break;
                }
                else if (PastYearDate.AddMonths(i) >= Now)
                {
                    Months = i - 1;
                    break;
                }
            }

            int Days = Now.Subtract(PastYearDate.AddMonths(Months)).Days;
            if (Days >= 0)
            {
            }
            else
            {
                Days = 0;
            }
            int Hours = Now.Subtract(PastYearDate).Hours;
            int Minutes = Now.Subtract(PastYearDate).Minutes;
            int Seconds = Now.Subtract(PastYearDate).Seconds;
            return String.Format("{0} Year(s) {1} Month(s) {2} Day(s)", Years, Months, Days);
     }

    protected void txtdob_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtdob.Text != "")
            {
                DateTime dob = Convert.ToDateTime(txtdob.Text.Trim());
                string text = CalculateYourAge(dob);
                
                int Years = new DateTime(DateTime.Now.Subtract(dob).Ticks).Year - 1;

                if ((ddlcat.SelectedValue == "5" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "7" && rdbgender.SelectedValue == "1"))
                {
                    if ((Years >= 21) && (Years <= 37))
                    {
                        lblAgeMesg.Text = text.ToString();
                        hf.Value = lblAgeMesg.Text;
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 37')", true);
                        txtdob.Text = "";
                    }
                }
                else if ((ddlcat.SelectedValue == "4" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "4" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "3" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "3" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "6" && rdbgender.SelectedValue == "2"))
                {
                    if ((Years >= 21) && (Years <= 40))
                    {
                        lblAgeMesg.Text = text.ToString();
                        hf.Value = lblAgeMesg.Text;
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 40')", true);
                        txtdob.Text = "";
                    }
                }
                else if ((ddlcat.SelectedValue == "5" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "7" && rdbgender.SelectedValue == "2"))
                {
                    if ((Years >= 21) && (Years <= 40))
                    {
                        lblAgeMesg.Text = text.ToString();
                        hf.Value = lblAgeMesg.Text;
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 40')", true);
                        txtdob.Text = "";
                    }
                }
                else if ((ddlcat.SelectedValue == "1" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "1" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "2" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "2" && rdbgender.SelectedValue == "2"))
                {
                    if ((Years >= 21) && (Years <= 42))
                    {
                        lblAgeMesg.Text = text.ToString();
                        hf.Value = lblAgeMesg.Text;
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 42')", true);
                        txtdob.Text = "";
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Category and Sex First')", true);
                    txtdob.Text = "";
                    lblAgeMesg.Text = "";
                    hf.Value = "";
                }     
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "txtdob_TextChanged()");
        }
    }

    int lastInsertedataId ;
    string positiontext = string.Empty;
    protected void btnPersonal_Click(object sender, EventArgs e)
    {
        try
        {
            int postid = Convert.ToInt32(dllapplytype.SelectedValue.Length);
            string pos = string.Empty;
            if (postid == 1)
            {
                pos = "0" + dllapplytype.SelectedValue;
            }
            else
            {
                pos = dllapplytype.SelectedValue;
            }
            
            SqlConnection Sqlconn = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString1"].ToString());
            Sqlconn.Open(); //Connection Open
            SqlCommand sqlCmd = Sqlconn.CreateCommand();
            //Session Start
            Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select isnull(max(AppID),0)+1 from ApplicationEntry"))).Rows[0][0].ToString();
            Session["RegNo"] = ((DataTable)(dut.getDataTable_Trans(@"select '" + pos + "' +CONVERT(VARCHAR(6),GETDATE(),12) + Cast(isnull(max(AppID),0)+1 as varchar(20)) from ApplicationEntry"))).Rows[0][0].ToString();
            //Ends Here
            //Application Entry
             sqlCmd.CommandText = @"Insert Into ApplicationEntry (AppID, RegNo, PositionID, ApplyForDistrictID, ApplicantName, Category, Gender, 
            FatherName, MotherName, DOB, Age, IsIndian, IsBihar, ApplicantDistrictID, ApplicantBlockID, DomicileCertificateNo, DomicileCertificateDate, 
            CasteCertificateNo, CasteCertificateDate, ExpWithICDS, IsHandicapped, HandicappedCerticateNo, HanicappedCertificateDate, IsFreedomFighter, 
            FreedomFighterCerticateNo, FreedomFighterCerticateDate, ProofOf_Identification, IdentificationNo, Mobile, Email,EntryBy, EntryDate,IPAddress) 
            values (" + Convert.ToInt32(Session["AppID"]) + ",'" + Session["RegNo"] + "','" + dllapplytype.SelectedValue + "','" + ddldistrict_Applyfor.SelectedValue + 
            "',N'" + txtname.Text.Trim() + "','" + ddlcat.SelectedValue + "','" + rdbgender.SelectedValue + "',N'" + txtfather.Text.Trim() + "',N'" + 
            txtmother.Text.Trim() + "',(CONVERT(varchar(10), CONVERT(date, '" + txtdob.Text.Trim() + "', 103), 120)),'" + hf.Value.Trim() + "','Y','Y','" + 
            ddldistrict.SelectedValue + "','" +  ddlblock.SelectedValue + "','" + txtresidyn1.Text.Trim() + "','" + txtdcdt.Text.Trim() + "','" + 
            txtresidyn2.Text.Trim() + "','" +  txtccdt.Text.Trim() + "','" + ddlexpwithICDS.SelectedValue + "','" + ddlhandicapped.SelectedValue + "','" +
             txthandicapped.Text.Trim() + "','" + txthandicappedissuedate.Text.Trim() + "','" + ddlfreedomfighter.SelectedValue + "','" + 
             txtfreedomfighter.Text.Trim() + "','" + txtfreefighterissuedate.Text.Trim() + "','" + ddlIndetification.SelectedValue + "','" + 
             txtresidyn3.Text.Trim() + "','" + txtmob.Text.Trim() + "','" + txtemail.Text.Trim() + "',N'" + txtname.Text.Trim() + "',getDate(),'" + 
             Request.UserHostAddress.ToString() + "') SELECT SCOPE_IDENTITY() AS [lastInsertedId]";
                        
            int lastInsertedId = Convert.ToInt32(sqlCmd.ExecuteScalar());
            positiontext = dllapplytype.SelectedItem.Text;
            //----------------------------------------------------Messages and Bind Data
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the " + positiontext + " is accepted! For phase I)", true);
           
            Sqlconn.Close(); //Connection Close
            if (lastInsertedId > 0)
            {
                hdnID.Value = lastInsertedId.ToString();
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = true;
                edurow.Visible = false;
                workrow.Visible = false;
                langrow.Visible = false;
                certificationrow.Visible = false;
                captcharow.Visible = false;
                Panel2.Visible = false;
            }

        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "personalbtn_Click()");
        }
    }


    protected void addressbtn_Click(object sender, EventArgs e)
    {
        try
        {
            string str = "Update [dbo].[ApplicationEntry]  Set " +
                          " [P_Address] = N'" + txtpadd.Text.Trim() + "'," +
                          " [P_StateID] =  '" + ddlpstate.SelectedValue + "'," +
                          " [P_DistrictID] = '" + ddlpdis.SelectedValue + "'," +
                          " [P_Pincode] = '" + txtppin.Text.Trim() + "'," +
                          " [C_Address] = N'" + txtp1add.Text.Trim() + "'," +
                          " [C_StateID] = '" + ddlrstate.SelectedValue + "' ," +
                          " [C_DistrictID] = '" + ddlrdis.SelectedValue + "' ," +
                          " [C_Pincode] = '" + txtp1pin.Text.Trim() + "' ," +
                          " [UpdatedDate] = getdate() " +
                          " Where [ID] = " + hdnID.Value;

            if (dut.excuteSql(str.ToString()) > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Your Application for the " + positiontext + " is accepted! For phase II);", true);
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = false;
                edurow.Visible = true;
                workrow.Visible = false;
                langrow.Visible = false;
                certificationrow.Visible = false;
                captcharow.Visible = false;
                Panel2.Visible = false;
            }
            else
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Please try again...');", true);
        }

        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "addressbtn_Click()");
        }
    }

    protected void qualificationbtn_Click(object sender, EventArgs e)
    {
        try
        {
            string ApplicationId = @"select isnull(AppExprienceID,0) AppExprienceID from AppExprience where AppID=" + hdnID.Value + "";
            DataTable dt = dut.getDataTable(ApplicationId);
            if (dt.Rows.Count > 0) //If Exist
            {
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Your application already exist);", true);
            }
            else
            {
               for (int i = 0; i < gvdequal.Rows.Count; i++)
                {
                    if (((TextBox)(gvdequal.Rows[i].FindControl("txtedu"))).Text.Length > 0)
                    {
                        Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select AppID from ApplicationEntry where Id=" + hdnID.Value + ""))).Rows[0][0].ToString();

                        str = @"INSERT INTO AppQualification(AppID, QualificationId, PassYr, InstUnivBoard, Percentage, Special) values(" + Convert.ToInt32(Session["AppID"]) + " ,'" +
                        ((HiddenField)(gvdequal.Rows[i].FindControl("lblQualificationID"))).Value + "','" +
                        ((TextBox)(gvdequal.Rows[i].FindControl("txteduyear"))).Text.ToUpper() + "','" +
                        ((TextBox)(gvdequal.Rows[i].FindControl("txtedu"))).Text.Trim().ToUpper() + "','" +
                        ((TextBox)(gvdequal.Rows[i].FindControl("txtprecent"))).Text.Trim() + "','" +
                        ((TextBox)(gvdequal.Rows[i].FindControl("txtbord"))).Text.Trim().ToUpper() + "')";
                        dut.OpenConnection();
                        if (dut.ExecuteSql_Trans(str) > 0)
                        {
                            ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Your Application for the " + positiontext + " is accepted! For phase III);", true);
                            dut.CloseConnection();
                            namerow.Visible = false;
                            personalrow.Visible = false;
                            addressrow.Visible = false;
                            workrow.Visible = true;
                            langrow.Visible = false;
                            certificationrow.Visible = false;
                            captcharow.Visible = false;
                            Panel2.Visible = false;
                            edurow.Visible = false;
                        }
                        else
                            ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Please try again...');", true);
                    }
                }
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "qualificationbtn_Click()");
        }
    }

    public void BindQualificationgrid()
    {
        try
        {
            string sql = @"exec USP_GetQualification " + dllapplytype.SelectedValue + "";

            DataTable dte = dut.getDataTable(sql);
            DataTable dtname = dut.getDataTable(sql);
            gvdequal.DataSource = dte;
            gvdequal.DataBind();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "BindQualificationgrid()");
        }
    }

    public void Bindexpgrid()
    {
        try
        {
            string sql = @"exec USP_GetExperience " + dllapplytype.SelectedValue + "";

            DataTable dte = dut.getDataTable(sql);
            DataTable dtname = dut.getDataTable(sql);
            Gvexp.DataSource = dte;
            Gvexp.DataBind();
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "Bindexpgrid()");
        }
    }

    protected void ddllangComp_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddllangComp.SelectedValue == "Y")
            {
                lbllangcompmsg.Visible = true;
            }
            else
            {
                lbllangcompmsg.Visible = false;
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "ddllangComp_SelectedIndexChanged()");
        }
    }

    protected void btnworkexp_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlexpwithICDS.SelectedValue != "0")
            {
                string ApplicationId = @"select isnull(AppExprienceID,0) AppExprienceID from AppExprience where AppID=" + hdnID.Value + "";
                DataTable dt = dut.getDataTable(ApplicationId);
                if (dt.Rows.Count > 0) //if exist
                {
                    ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Your application already exist );", true);
                }
                else
                {
                   
                    for (int i = 0; i < gvdequal.Rows.Count; i++)
                    {
                        if (((TextBox)(gvdequal.Rows[i].FindControl("txtedu"))).Text.Length > 0)
                        {
                            Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select AppID from ApplicationEntry where Id=" + hdnID.Value + ""))).Rows[0][0].ToString();
                            
                            
                            str = @"INSERT INTO AppExprience(ExperienceID,AppID, DateFrom, DateTo, Employer, Designation, AreaOfWork, TotalExpMnth)
                                            values('" + ((HiddenField)(Gvexp.Rows[i].FindControl("lblExperienceID"))).Value + "'," + Convert.ToInt32(Session["AppID"]) + ",'" + 
                                                      ((TextBox)(Gvexp.Rows[i].FindControl("txtwfrom"))).Text.Trim() + "','" +
                            ((TextBox)(Gvexp.Rows[i].FindControl("txtwto"))).Text.Trim() + "', '" +
                            ((TextBox)(Gvexp.Rows[i].FindControl("txtwemp"))).Text.Trim().ToUpper() + "','" +
                            ((TextBox)(Gvexp.Rows[i].FindControl("txtwDesig"))).Text.Trim().ToUpper() + "','" +
                            ((TextBox)(Gvexp.Rows[i].FindControl("txtworkexp"))).Text.Trim().ToUpper() + "','" +
                            ((TextBox)(Gvexp.Rows[i].FindControl("txtwtotalexp"))).Text.Trim() + "')";

                            dut.OpenConnection();
                            if (dut.ExecuteSql_Trans(str) > 0)
                            {
                                dut.CloseConnection();
                                string strexp_WithICDS = "Update [dbo].[ApplicationEntry]  Set " +
                                  " [ExpWithICDS] = '" + ddlexpwithICDS.SelectedValue + "'," +
                                  " [UpdatedDate] = getdate() " +
                                  " Where [ID] = " + hdnID.Value;

                                if (dut.excuteSql(strexp_WithICDS.ToString()) > 0)
                                {
                                    ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Your Application for the " + positiontext + " is accepted! For phase IV);", true);

                                    namerow.Visible = false;
                                    personalrow.Visible = false;
                                    addressrow.Visible = false;
                                    edurow.Visible = false;
                                    workrow.Visible = false;
                                    langrow.Visible = true;
                                    certificationrow.Visible = false;
                                    captcharow.Visible = false;
                                    Panel2.Visible = false;
                                }

                            }
                            else
                                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Please try again...');", true);
                        }
                    }
                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Please Select Working with ICDS ( Experience >1 year)...');", true);
            }

        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnworkexp_Click()");
        }
    }
    protected void btnlang_Click(object sender, EventArgs e)
    {
        try
        {
           
            string str = "Update [dbo].[ApplicationEntry]  Set " +
                         " [LangEngRead] = N'" + ddler.SelectedValue + "'," +
                         " [LangEngWrt] =  '" + ddlew.SelectedValue + "'," +
                         " [LangEngSpk] = '" + ddles.SelectedValue + "'," +
                         " [LangHindiRead] = '" + ddlhr.SelectedValue + "'," +
                         " [LangHindiWrt] = N'" + ddlhw.SelectedValue + "'," +
                         " [LangHindiSpk] = '" + ddlhs.SelectedValue + "' ," +
                         " [IsComputerKnowledge] = '" + ddllangComp.SelectedValue + "' ," +
                         " [UpdatedDate] = getdate() " +
                         " Where [ID] = " + hdnID.Value;

            if (dut.excuteSql(str.ToString()) > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Your Application for the " + positiontext + " is accepted! For phase V);", true);
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = false;
                edurow.Visible = false;
                workrow.Visible = false;
                langrow.Visible = false;
                certificationrow.Visible = true;
                captcharow.Visible = true;
                Panel2.Visible = true;
            }
            else
                ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('Please try again...');", true);

        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnlang_Click()");
        }
    }

    protected void ddlhandicapped_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlhandicapped.SelectedValue == "Y")
        {
            ten_a.Visible = true;
            ten_adate.Visible = true;
            Requiredtxthandicapped.Enabled = true;
            Requiredtxthandicappedissuedate.Enabled = true;
        }
        else
        {
            ten_a.Visible = false;
            ten_adate.Visible = false;
            Requiredtxthandicapped.Enabled = false;
            Requiredtxthandicappedissuedate.Enabled = false;
        }
    }
}