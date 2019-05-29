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
using esms_client;

public partial class Careers_Applicationform : System.Web.UI.Page
{
    DataBindfn bd = new DataBindfn();
    private int _MaxUserphotoWidth = 200;
    private int _MaxUserphotoHeight = 230;
    private int _MaxUsersingWidth = 140;
    private int _MaxUsersingHeight = 60; 

     SMSHttpPostClient sms = new SMSHttpPostClient();
    ClsCS dut = new ClsCS();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {            
           if (!IsPostBack)
            {
                isResidentOfBihar(Session["IsResidentOfBihar"].ToString()); 
                if (Session["MobileNo"] != null)
                {

                    txtmob.Text = Session["MobileNo"].ToString();
                    postType.Text= "Application Form (" + Session["PostType"].ToString()+ ")";                    
                    bindpost();
                    bindcat();
                    txtdob.Text = "";
                    bindDistForAddress();
                    bindstate();
                    BindDistrict();
                    BindWorkFirstRow();
                    FillCapctha();
                    UP1.Update();
                    ddlfreedomfighter.SelectedValue = "N";
                    //-----------------------------------------------Hide and Show Start here
                    addressrow.Visible = false;
                    edurow.Visible = false;
                    workrow.Visible = false;
                    langrow.Visible = false;
                    declaretionrow.Visible = false;
                    captcharow.Visible = false;
                    Panel2.Visible = false;
                    //-----------------------------------------------Hide and Show end here
                    try
                    {
                        if (Session["DistrictBind"] != null)
                        {
                            if (Session["DistrictBind"].ToString() == "YES")
                            {
                                app_Dist_Lbl.Visible = true;
                                app_Dist_ddl.Visible = true;
                                ddldistrict.SelectedValue = Session["AppliedDistrictId"].ToString();
                                ddldistrict_Applyfor.SelectedValue = Session["AppliedDistrictId"].ToString();
                                ddlpdis.SelectedValue = Session["AppliedDistrictId"].ToString();
                                int disapplyfor = Convert.ToInt32(ddldistrict_Applyfor.SelectedValue);
                                ddldistrict_Applyfor.Enabled = false;
                                ddldistrict.Enabled = false;
                                ddlpdis.Enabled = false;
                            }
                            else
                            {
                                app_Dist_Lbl.Visible = false;
                                app_Dist_ddl.Visible = false;
                                ddlpdis.Enabled = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    bindProj();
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
                }
                else
                    Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            txtdob.Attributes.Add("readonly", "readonly");
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "pageLoad()");
        }
    }

    protected void isResidentOfBihar(string val)
    {
        ddlresidentyn.SelectedValue = val;
        if (val == "N")
        {
            trPADistrict.Visible = false;
            trPAState.Visible = false;
            ddlcat.SelectedValue = "5";
            ddlcat.Enabled = false;
            ddldistrict.Enabled = false;
            ddlblock.Enabled = false;
            RequiredFieldValidator26.Visible = false;
            RequiredFieldValidator28.Visible = false;
        }
        else
        {
            trPADistrict.Visible = true;
            trPAState.Visible = true;
            ddlcat.Enabled = true;
            ddldistrict.Enabled = true;
            ddlblock.Enabled = true;
            RequiredFieldValidator26.Visible = true;
            RequiredFieldValidator28.Visible = true;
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
            if (dllapplytype.SelectedValue == "7")
            {
                trISRetired.Visible = true;
            }
            else
            {
                trISRetired.Visible = false;
            }

            if (dllapplytype.SelectedValue == "12")
            {
                tdTyping.Visible = true;
                tdTypingEN.Visible = true;
                tdTypingHN.Visible = true;
            }
            else
            {
                tdTyping.Visible = false;
                tdTypingEN.Visible = false;
                tdTypingHN.Visible = false;
            }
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

    void bindDistForAddress()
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
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "bindDistForAddress()");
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
    int datetextchanged = 0;
    public void SimpleFileMove(string sourceFile, string destinationFile)
    {
         System.IO.File.Move(sourceFile, destinationFile); 
    }

    protected void txtwto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox txtwfrom;
            TextBox txtwto;
            TextBox txtwtotalexp;
            for (int i = 0; i < gveWork.Rows.Count; i++)
            {
                txtwfrom = (TextBox)(gveWork.Rows[i].FindControl("txtwfrom"));
                txtwto = (TextBox)(gveWork.Rows[i].FindControl("txtwto"));
                txtwtotalexp = (TextBox)(gveWork.Rows[i].FindControl("txtwtotalexp"));

                if (txtwfrom.Text == "" && txtwto.Text != "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Please Select From(MM/DD/YYYY) !!!')", true);
                    datetextchanged = 1;
                    txtwfrom.Focus();
                }
                else if (txtwfrom.Text.Trim().Length > 0 && txtwto.Text.Trim().Length > 0)
                {
                    DateTime FromYear = DateTime.ParseExact(txtwfrom.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                    DateTime ToYear = DateTime.ParseExact(txtwto.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    if (Convert.ToDateTime(ToYear) < Convert.ToDateTime(FromYear))
                    {
                        txtwto.Text = "";
                        txtwfrom.Text = "";
                        txtwtotalexp.Text = "";
                        datetextchanged = 1;
                        txtwfrom.Focus();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('From date must be less than To date')", true);
                    }
                    else
                    {
                        txtwtotalexp.Text = "0";
                        datetextchanged = 0;
                    }
                }
                else
                {
                    datetextchanged = 0;
                }
            }
            if (datetextchanged != 1)
            {
                binddate();
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "binddate()");
        }
    }

    protected void txtwfrom_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox txtwfrom;
            TextBox txtwto;
            TextBox txtwtotalexp;
            for (int i = 0; i < gveWork.Rows.Count; i++)
            {
                txtwfrom = (TextBox)(gveWork.Rows[i].FindControl("txtwfrom"));
                txtwto = (TextBox)(gveWork.Rows[i].FindControl("txtwto"));
                txtwtotalexp = (TextBox)(gveWork.Rows[i].FindControl("txtwtotalexp"));

                if (txtwfrom.Text != "" && txtwto.Text != "")
                {
                    DateTime FromYear = DateTime.ParseExact(txtwfrom.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                    DateTime ToYear = DateTime.ParseExact(txtwto.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                    if (Convert.ToDateTime(ToYear) < Convert.ToDateTime(FromYear))
                    {
                        txtwto.Text = "";
                        txtwfrom.Text = "";
                        txtwtotalexp.Text = "";
                        datetextchanged = 1;
                        txtwfrom.Focus();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('From date must be less than To date')", true);
                    }
                }
                else
                {
                    datetextchanged = 1;
                    txtwto.Focus();
                }
            }
            if (datetextchanged != 1)
            {
                binddate();
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "binddate()");
        }
    }

    private void binddate()
    {
        try
        {
            int tot = 0;
            for (int i = 0; i < gveWork.Rows.Count; i++)
            {
                TextBox txtwfrom = (TextBox)(gveWork.Rows[i].FindControl("txtwfrom"));
                TextBox txtwto = (TextBox)(gveWork.Rows[i].FindControl("txtwto"));
                TextBox txtwtotalexp = (TextBox)(gveWork.Rows[i].FindControl("txtwtotalexp"));
                DateTime FromYear = DateTime.ParseExact(txtwfrom.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime ToYear = DateTime.ParseExact(txtwto.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);

                int Years = (ToYear.Year - FromYear.Year) * 12 + ToYear.Month - FromYear.Month;
                if (Years > 0)
                {
                    txtwtotalexp.Text = Years.ToString();
                    tot = tot + Years;
                }
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('From date shouldn't greater than To date !!!')", true);
            }
            Label lblwtotalmonth = ((Label)gveWork.FooterRow.FindControl("lblwtotalmonth"));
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
    private void BindDistrict()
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
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "BindDistrict()");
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
            str = "SELECT ProjectID, ProjectName FROM ProjectMaster WHERE DistID=" + ddldistrict.SelectedValue + " order by ProjectName asc";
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
            //------------------
           c2.Visible = false;
           c22.Visible = false;
           tdt3.Visible = false;
           tdt4.Visible = false;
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
            //------------------
            c2.Visible = true;
            c22.Visible = true;
            tdt3.Visible = true;
            tdt4.Visible = true;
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

    protected void ddldistrict_Applyfor_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindProjappliedfor();
    }


    protected void ddlRetiredFromGovt_PSU_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtdob.Text = "";
        lblAgeMesg.Text = "";
        if (ddlRetiredFromGovt_PSU.SelectedValue != "--Select--" || ddlRetiredFromGovt_PSU.SelectedValue != "0")
            ddlRetiredFromGovt_PSU.BorderColor = System.Drawing.Color.Black;
        else
            ddlRetiredFromGovt_PSU.BorderColor = System.Drawing.Color.Red;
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
        DateTime dtCurrent = new DateTime(2019, 01, 01);
        DateTime dtDOB = Dob;
        TimeSpan timeSpan = dtCurrent - dtDOB;
        DateTime age = DateTime.MinValue + timeSpan;
        int years = age.Year - 1;
        int months = age.Month - 1;
        int days = age.Day - 1;
        string agestr = (years.ToString() + " Year/s " + months.ToString() + " Month/s " + days.ToString() + " Day/s");
        return agestr;
    }

    protected void txtdob_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtdob.Text != "")
            {
                if (dllapplytype.SelectedValue == "7" && ddlRetiredFromGovt_PSU.SelectedValue == "0")
                {
                    ddlRetiredFromGovt_PSU.Focus();
                    ddlRetiredFromGovt_PSU.BorderColor = System.Drawing.Color.Red;
                    txtdob.Text = "";
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Kindly select [Have you retired from Government Organisation / Public Sector Unit]')", true);
                }
                else
                {
                    string text = string.Empty;

                    DateTime dob = Convert.ToDateTime(txtdob.Text.Trim());
                    DateTime dtCurrent = new DateTime(2019, 01, 01);
                    if (dob > dtCurrent)
                    {
                        txtdob.Text = "";
                        lblAgeMesg.Text = "";
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Date of Birth must be earlier than 1 january 2019')", true);
                    }
                    else
                        text = CalculateYourAge(dob);

                    int Years = new DateTime(DateTime.Now.Subtract(dob).Ticks).Year - 1;

                    if (dllapplytype.SelectedValue == "7" && ddlRetiredFromGovt_PSU.SelectedValue=="Y")
                    {
                        if ((Years >= 21) && (Years <= 61))//Upper Limit 62 Years
                        {
                            lblAgeMesg.Text = text.ToString();
                            hf.Value = lblAgeMesg.Text;
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 62')", true);
                            txtdob.Text = "";
                            lblAgeMesg.Text = "";
                        }
                    }
                    else if ((ddlcat.SelectedValue == "5" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "7" && rdbgender.SelectedValue == "1"))
                    {
                        if ((Years >= 21) && (Years <= 36))//Upper Limit 37 Years
                        {
                            lblAgeMesg.Text = text.ToString();
                            hf.Value = lblAgeMesg.Text;
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 37')", true);
                            txtdob.Text = "";
                            lblAgeMesg.Text = "";
                        }
                    }
                    else if ((ddlcat.SelectedValue == "4" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "4" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "3" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "3" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "6" && rdbgender.SelectedValue == "2"))
                    {
                        if ((Years >= 21) && (Years <= 39))//Upper Limit 40 Years
                        {
                            lblAgeMesg.Text = text.ToString();
                            hf.Value = lblAgeMesg.Text;
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 40')", true);
                            txtdob.Text = "";
                            lblAgeMesg.Text = "";
                        }
                    }
                    else if ((ddlcat.SelectedValue == "5" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "7" && rdbgender.SelectedValue == "2"))
                    {
                        if ((Years >= 21) && (Years <= 39))//Upper Limit 40 Years
                        {
                            lblAgeMesg.Text = text.ToString();
                            hf.Value = lblAgeMesg.Text;
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 40')", true);
                            txtdob.Text = "";
                            lblAgeMesg.Text = "";
                        }
                    }
                    else if ((ddlcat.SelectedValue == "1" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "1" && rdbgender.SelectedValue == "2") || (ddlcat.SelectedValue == "2" && rdbgender.SelectedValue == "1") || (ddlcat.SelectedValue == "2" && rdbgender.SelectedValue == "2"))
                    {
                        if ((Years >= 21) && (Years <= 41))//Upper Limit 42 Years
                        {
                            lblAgeMesg.Text = text.ToString();
                            hf.Value = lblAgeMesg.Text;
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Age Should be between 21 to 42')", true);
                            txtdob.Text = "";
                            lblAgeMesg.Text = "";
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
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "txtdob_TextChanged()");
        }
    }


    /// <summary>
    /// ////////////////////////////////////////PERSONAL DETAILS ADD UPDATE//////////////////////////////////
    /// </summary>
    int lastInsertedataId ;
    string positiontext = string.Empty;
    protected void btnPersonal_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["MobileNo"] != null)
            {
                positiontext = dllapplytype.SelectedItem.Text;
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

                string IsRetiredFromGovt_PSU_Col = " ";
                string IsRetiredFromGovt_PSU_Data = " ";

                if (dllapplytype.SelectedValue == "7")
                {
                    IsRetiredFromGovt_PSU_Col = ", IsRetiredFromGovt_PSU ";
                    IsRetiredFromGovt_PSU_Data = ",'" + ddlRetiredFromGovt_PSU.SelectedValue + "'";
                }

                SqlConnection Sqlconn = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString1"].ToString());
                Sqlconn.Open(); //Connection Open
                SqlCommand sqlCmd = Sqlconn.CreateCommand();
                string hdnV = ((hdnID.Value.Trim().Length > 0) ? hdnID.Value : "0");

                string sql = @"exec USP_CheckStatusForADD_UPDATE '" + dllapplytype.SelectedValue + "','" + txtmob.Text.Trim() + "'," + hdnV;
                DataTable dte = dut.getDataTable(sql);
                if (dte.Rows.Count > 0)
                {
                    if (Convert.ToInt16(dte.Rows[0].ItemArray[0]) == 0)
                    {
                        //****************************TO ADD NEW APPLICATION IN DRAFT MODE****************************************************************************
                        Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select isnull(max(AppID),0)+1 from ApplicationEntry"))).Rows[0][0].ToString();
                        Session["RegNo"] = ((DataTable)(dut.getDataTable_Trans(@"select '" + pos + "' +CONVERT(VARCHAR(6),GETDATE(),12) + Cast(isnull(max(AppID),0)+1 as varchar(20)) from ApplicationEntry"))).Rows[0][0].ToString();

                        string ApplyForDistrictID_Value = "0";
                        if (Session["DistrictBind"].ToString().ToUpper() == "YES")
                        {
                            ApplyForDistrictID_Value = ddldistrict_Applyfor.SelectedValue;
                        }


                        sqlCmd.CommandText = @"Insert Into ApplicationEntry (AppID, RegNo, PositionID, ApplyForDistrictID, ApplicantName, Category, Gender, 
                    FatherName, MotherName, DOB, Age, IsIndian, IsBihar, ApplicantDistrictID, ApplicantBlockID, DomicileCertificateNo, DomicileCertificateDate, 
                    CasteCertificateNo, CasteCertificateDate, ExpWithICDS, IsHandicapped, HandicappedCerticateNo, HanicappedCertificateDate, IsFreedomFighter, 
                    FreedomFighterCerticateNo, FreedomFighterCerticateDate, ProofOf_Identification, IdentificationNo, Mobile, Email,EntryBy, EntryDate,IPAddress, 
                    App_Status " + IsRetiredFromGovt_PSU_Col + @") 
                    values (" + Convert.ToInt32(Session["AppID"]) + ",'" + Session["RegNo"] + "','" + dllapplytype.SelectedValue.Replace("--Select--", "0") +
                        "','" + ApplyForDistrictID_Value.Replace("--Select--", "0") + "',N'" + txtname.Text.Trim().ToUpper() + "','" + ddlcat.SelectedValue +
                        "','" + rdbgender.SelectedValue + "',N'" + txtfather.Text.Trim().ToUpper() + "',N'" + txtmother.Text.Trim().ToUpper() +
                        "',(CONVERT(varchar(10), CONVERT(date, '" + txtdob.Text.Trim() + "', 103), 120)),'" + hf.Value.Trim() +
                        "','Y','" + ddlresidentyn.SelectedValue + "','" + ddldistrict.SelectedValue.Replace("--Select--", "0") + "','" + ddlblock.SelectedValue.Replace("--Select--", "0") + "','" +
                        txtresidyn1.Text.Trim() + "','" + txtdcdt.Text.Trim() + "','" + txtresidyn2.Text.Trim() + "','" + txtccdt.Text.Trim() + "','" +
                        ddlexpwithICDS.SelectedValue + "','" + ddlhandicapped.SelectedValue.Replace("--Select--", "0") + "','" + txthandicapped.Text.Trim() + "','" +
                        txthandicappedissuedate.Text.Trim() + "','" + ddlfreedomfighter.SelectedValue.Replace("--Select--", "0") + "','" + txtfreedomfighter.Text.Trim() +
                        "','" + txtfreefighterissuedate.Text.Trim() + "','" + ddlIndetification.SelectedValue + "','" + txtresidyn3.Text.Trim() + "','" + txtmob.Text.Trim() +
                        "','" + txtemail.Text.Trim().ToUpper() + "',N'" + txtname.Text.Trim() + "',getDate(),'" + Request.UserHostAddress.ToString() + "','D' " +
                        IsRetiredFromGovt_PSU_Data + @") SELECT SCOPE_IDENTITY() AS [lastInsertedId]";

                        int lastInsertedId = Convert.ToInt32(sqlCmd.ExecuteScalar());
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
                            declaretionrow.Visible = false;
                            captcharow.Visible = false;
                            Panel2.Visible = false;
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the post " + positiontext + " Phase-I is accepted!')", true);
                        }
                        else
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
                    }
                    else
                    {
                        //****************************TO UPDATE EXISTING APPLICATION IN DRAFT MODE****************************************************************************
                        string str = " Update [dbo].[ApplicationEntry]  Set " +
                        " [ApplicantName] =  N'" + txtname.Text.Trim().ToUpper() + "'," +
                        " [Gender] =  '" + rdbgender.SelectedValue + "'," +
                        " [FatherName] = N'" + txtfather.Text.Trim().ToUpper() + "'," +
                        " [MotherName] =  N'" + txtmother.Text.Trim().ToUpper() + "'," +
                        " [DOB] =  (CONVERT(varchar(10), CONVERT(date, '" + txtdob.Text.Trim() + "', 103), 120))," +
                        " [Age] = N'" + hf.Value + "'," +
                        " [DomicileCertificateNo] =  N'" + txtresidyn1.Text.Trim().ToUpper() + "'," +
                        " [DomicileCertificateDate] =  '" + txtdcdt.Text.Trim() + "'," +
                        " [CasteCertificateNo] =  N'" + txtresidyn2.Text.Trim().ToUpper() + "'," +
                        " [CasteCertificateDate] =  '" + txtccdt.Text.Trim().ToUpper() + "'," +
                        " [IsHandicapped] =  '" + ddlhandicapped.SelectedValue + "'," +
                        " [HandicappedCerticateNo] =  N'" + txthandicapped.Text.Trim() + "'," +
                        " [HanicappedCertificateDate] =  '" + txthandicappedissuedate.Text.Trim() + "'," +
                        " [IsFreedomFighter] =  '" + ddlfreedomfighter.SelectedValue + "'," +
                        " [FreedomFighterCerticateNo] =  N'" + txtfreedomfighter.Text.Trim() + "'," +
                        " [FreedomFighterCerticateDate] =  '" + txtfreefighterissuedate.Text.Trim() + "'," +
                        " [ProofOf_Identification] =  '" + ddlIndetification.SelectedValue + "'," +
                        " [IdentificationNo] =  N'" + txtresidyn3.Text.Trim() + "'," +
                        " [Email] =  N'" + txtemail.Text.Trim().ToUpper() + "'," +
                        " [UpdatedBy] =  '" + txtname.Text.Trim() + "'," +
                        " [UpdatedDate] =  getDate()" +
                        " Where [ID] = " + hdnID.Value;
                        if (dut.excuteSql(str.ToString()) > 0)
                        {
                            namerow.Visible = false;
                            personalrow.Visible = false;
                            addressrow.Visible = true;
                            edurow.Visible = false;
                            workrow.Visible = false;
                            langrow.Visible = false;
                            declaretionrow.Visible = false;
                            captcharow.Visible = false;
                            Panel2.Visible = false;
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the " + positiontext + " is updated!')", true);
                        }
                        else
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
                    }
                }
            }
            else if (Session["PostType"]!=null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "personalbtn_Click()");
        }
    }

    protected void btnEditPersonalDetails_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["MobileNo"] != null)
            {
                namerow.Visible = true;
                personalrow.Visible = true;
                addressrow.Visible = false;
                edurow.Visible = false;
                workrow.Visible = false;
                langrow.Visible = false;
                declaretionrow.Visible = false;
                captcharow.Visible = false;
                divfinalSubmit.Visible = false;
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "txtdob_TextChanged()");
        }
    }



    /// <summary>
    /// //////////////////////////////////////////ADDRESS DETAILS ADD UPDATE//////////////////////////////////
    /// </summary>
    protected void addressbtn_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        try
        {
            if (Session["MobileNo"] != null)
            {
                string str = string.Empty;
                if (txtppin.Text.Trim().Length == 6)
                {
                    if (ddlresidentyn.SelectedValue == "Y")
                    {
                        str = "Update [dbo].[ApplicationEntry]  Set " +
                                " [P_Address] = N'" + txtpadd.Text.Trim() + "'," +
                                " [P_StateID] =  '" + ddlpstate.SelectedValue + "'," +
                                " [P_DistrictID] = '" + ddlpdis.SelectedValue + "'," +
                                " [P_Pincode] = '" + txtppin.Text.Trim() + "'," +
                                " [C_Address] = N'" + txtp1add.Text.Trim() + "'," +

                                " [UpdatedDate] = getdate() " +
                                " Where [ID] = " + hdnID.Value;
                    }
                    else
                    {
                        str = "Update [dbo].[ApplicationEntry]  Set " +
                        " [P_Address] = N'" + txtpadd.Text.Trim() + "'," +
                        " [P_Pincode] = '" + txtppin.Text.Trim() + "'," +
                        " [C_Address] = N'" + txtp1add.Text.Trim() + "'," +

                        " [UpdatedDate] = getdate() " +
                        " Where [ID] = " + hdnID.Value;
                    }

                    if (dut.excuteSql(str.ToString()) > 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the " + positiontext + " is accepted! For phase II')", true);
                        namerow.Visible = false;
                        personalrow.Visible = false;
                        addressrow.Visible = false;
                        edurow.Visible = true;
                        workrow.Visible = false;
                        langrow.Visible = false;
                        declaretionrow.Visible = false;
                        captcharow.Visible = false;
                        Panel2.Visible = false;
                    }
                    else
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
                }
                else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Invalid Length of PinCode')", true);
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "addressbtn_Click()");
        }
    }

    protected void btnEditAddress_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        try
        {
            if (Session["MobileNo"] != null)
            {
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = true;
                edurow.Visible = false;
                workrow.Visible = false;
                langrow.Visible = false;
                declaretionrow.Visible = false;
                captcharow.Visible = false;
                divfinalSubmit.Visible = false;
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "txtdob_TextChanged()");
        }
    }



    /// <summary>
    /// /////////////////////////////////QUALIFICATION DETAILS ADD UPDATE//////////////////////////////////
    /// </summary>
    protected void qualificationbtn_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        try
        {
            bool passValidYear = true;
            if (Session["MobileNo"] != null)
            {
                for (int i = 0; i < gvdequal.Rows.Count; i++) // to verify if Passing Year > 2019
                {
                    if (((TextBox)(gvdequal.Rows[i].FindControl("txteduyear"))).Text.Length > 0)
                    {
                        if (Convert.ToInt16(((TextBox)(gvdequal.Rows[i].FindControl("txteduyear"))).Text) > 2019)
                        {
                            passValidYear = false;
                            break;
                        }
                    }
                }
                if (passValidYear == true)
                {
                    int dataentry = 0;
                    string ApplicationId = @"select isnull(AppQualificationID,0) AppQualificationID from AppQualification where AppID= (Select AppID from ApplicationEntry where ID=" + hdnID.Value + ")";
                    DataTable dt = dut.getDataTable(ApplicationId);
                    if (dt.Rows.Count > 0) //If Exist THEN UPDATE
                    {
                        for (int i = 0; i < gvdequal.Rows.Count; i++)
                        {
                            if (((TextBox)(gvdequal.Rows[i].FindControl("txtedu"))).Text.Length > 0)
                            {
                                Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select AppID from ApplicationEntry where Id=" + hdnID.Value + ""))).Rows[0][0].ToString();

                                str = " Update [dbo].[AppQualification]  Set " +
                                " [PassYr] =  '" + ((TextBox)(gvdequal.Rows[i].FindControl("txteduyear"))).Text.ToUpper() + "'," +
                                " [InstUnivBoard] = N'" + ((TextBox)(gvdequal.Rows[i].FindControl("txtedu"))).Text.Trim().ToUpper() + "'," +
                                " [Percentage] =  N'" + ((TextBox)(gvdequal.Rows[i].FindControl("txtprecent"))).Text.Trim() + "'," +
                                " [Special] =  N'" + ((TextBox)(gvdequal.Rows[i].FindControl("txtbord"))).Text.Trim().ToUpper() + "' " +
                                " Where [AppID] = " + Session["AppID"].ToString() +
                                " and QualificationId = " + ((HiddenField)(gvdequal.Rows[i].FindControl("lblQualificationID"))).Value;

                                dut.OpenConnection();
                                if (dut.ExecuteSql_Trans(str) > 0)
                                {

                                }
                                else
                                {
                                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
                                    dataentry = 1;
                                }
                            }
                            dut.CloseConnection();
                        }
                    }
                    else // INSERT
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
                                }
                                else
                                {
                                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
                                    dataentry = 1;
                                }
                            }
                            dut.CloseConnection();
                        }
                    }
                    if (dataentry != 1)
                    {
                        namerow.Visible = false;
                        personalrow.Visible = false;
                        addressrow.Visible = false;
                        workrow.Visible = true;
                        langrow.Visible = false;
                        declaretionrow.Visible = false;
                        captcharow.Visible = false;
                        Panel2.Visible = false;
                        edurow.Visible = false;
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the " + positiontext + " is accepted! For phase III')", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Passing year can not be later than 2019')", true);
                }
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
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

    protected void btnEditQualification_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        try
        {
            if (Session["MobileNo"] != null)
            {
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = false;
                edurow.Visible = true;
                workrow.Visible = false;
                langrow.Visible = false;
                declaretionrow.Visible = false;
                captcharow.Visible = false;
                divfinalSubmit.Visible = false;
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "txtdob_TextChanged()");
        }
    }



    /// <summary>
    /// ////////////////////////////////////////EXPERIENCE DETAILS ADD UPDATE//////////////////////////////////
    /// </summary>
    protected void btnworkexp_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["MobileNo"] != null)
            {
                if (ddlexpwithICDS.SelectedValue != "0")
                {
                    int exptotalmonth = 0;
                    int totalmonth = 0;
                    string expmonth = @"Select MiniumExperienceInMonths from ExperienceMaster where ExperienceID=" + lblExperienceID.Value + "";
                    DataTable dtmonth = dut.getDataTable(expmonth);
                    if (dtmonth.Rows.Count > 0) //if exist
                    {
                        exptotalmonth = Convert.ToInt16(dtmonth.Rows[0].ItemArray[0]);
                    }
                    Label lblwtotalexpmonth = ((Label)gveWork.FooterRow.FindControl("lblwtotalmonth"));
                    totalmonth = Convert.ToInt32(lblwtotalexpmonth.Text);
                    if (exptotalmonth != 0)
                    {
                        int dataentry = 0;
                        if (totalmonth >= exptotalmonth)
                        {
                            str = " Delete from [dbo].[AppExprience]  Where AppID= (Select AppID from ApplicationEntry where ID=" + hdnID.Value + ")";
                            dut.OpenConnection();
                            dut.ExecuteSql_Trans(str);
                            dut.CloseConnection();
                            for (int i = 0; i < gveWork.Rows.Count; i++)
                            {
                                if (((TextBox)(gveWork.Rows[i].FindControl("txtwemp"))).Text.Length > 0)
                                {
                                    Session["AppID"] = ((DataTable)(dut.getDataTable_Trans(@"select AppID from ApplicationEntry where Id=" + hdnID.Value + ""))).Rows[0][0].ToString();
                                    str = @"INSERT INTO AppExprience(ExperienceID,AppID, DateFrom, DateTo, Employer, Designation, TotalExpMnth)
                                        values('" + lblExperienceID.Value + "'," + Convert.ToInt32(Session["AppID"]) + ",'" +
                                                                ((TextBox)(gveWork.Rows[i].FindControl("txtwfrom"))).Text.Trim() + "','" +
                                    ((TextBox)(gveWork.Rows[i].FindControl("txtwto"))).Text.Trim() + "', '" +
                                    ((TextBox)(gveWork.Rows[i].FindControl("txtwemp"))).Text.Trim().ToUpper() + "','" +
                                    ((TextBox)(gveWork.Rows[i].FindControl("txtwDesig"))).Text.Trim().ToUpper() + "','" +
                                    ((TextBox)(gveWork.Rows[i].FindControl("txtwtotalexp"))).Text.Trim() + "')";

                                    dut.OpenConnection();
                                    if (dut.ExecuteSql_Trans(str) > 0)
                                    {

                                    }
                                    else
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
                                        dataentry = 1;
                                    }
                                }
                                dut.CloseConnection();
                            }

                            if (dataentry != 1)
                            {
                                Label lblwtotalmonth = ((Label)gveWork.FooterRow.FindControl("lblwtotalmonth"));

                                string strexp_WithICDS = "Update [dbo].[ApplicationEntry]  Set " +
                                  " [ExpWithICDS] = '" + ddlexpwithICDS.SelectedValue + "'," +
                                  " [TotalExpInMonth] = '" + lblwtotalmonth.Text + "'," +
                                  " [UpdatedDate] = getdate() " +
                                  " Where [ID] = " + hdnID.Value;

                                if (dut.excuteSql(strexp_WithICDS.ToString()) > 0)
                                {
                                    namerow.Visible = false;
                                    personalrow.Visible = false;
                                    addressrow.Visible = false;
                                    edurow.Visible = false;
                                    workrow.Visible = false;
                                    langrow.Visible = true;
                                    declaretionrow.Visible = false;
                                    captcharow.Visible = false;
                                    Panel2.Visible = false;
                                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the " + positiontext + " is accepted! For phase IV')", true);
                                }
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You are not eligible, your total experience does not matched...')", true);
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Working with ICDS ( Experience >1 year)...')", true);
                }
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnworkexp_Click()");
        }
    }

    public void Bindexpgrid()
    {
        try
        {
            string sql = @"exec USP_GetExperience " + dllapplytype.SelectedValue + "";

            DataTable dte = dut.getDataTable(sql);
            if (dte.Rows.Count > 0) //if exist
            {
                lblExperienceID.Value = dte.Rows[0]["ExperienceID"].ToString();
                lblExperienceName.Text = dte.Rows[0]["ExperienceName"].ToString();
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "Bindexpgrid()");
        }
    }

    private void BindWorkFirstRow()
    {
        DataTable dtwrk = new DataTable();
        DataRow dr = null;
        dtwrk.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dtwrk.Columns.Add(new DataColumn("Col1", typeof(string)));
        dtwrk.Columns.Add(new DataColumn("Col2", typeof(string)));
        dtwrk.Columns.Add(new DataColumn("Col3", typeof(string)));
        dtwrk.Columns.Add(new DataColumn("Col4", typeof(string)));
        dtwrk.Columns.Add(new DataColumn("Col5", typeof(string)));
        dtwrk.Columns.Add(new DataColumn("Col6", typeof(string)));
        dr = dtwrk.NewRow();
        dr["RowNumber"] = 1;
        dr["Col1"] = string.Empty;
        dr["Col2"] = string.Empty;
        dr["Col3"] = string.Empty;
        dr["Col4"] = string.Empty;
        dr["Col5"] = string.Empty;
        dr["Col6"] = string.Empty;

        dtwrk.Rows.Add(dr);
        ViewState["CurrentTable3"] = dtwrk;
        gveWork.DataSource = dtwrk;
        gveWork.DataBind();
        dtwrk.Dispose();
    }
    //-----------------------------------remove Work Row---------------------------
    void remwork()
    {
        try
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable3"];
            if (dtCurrentTable.Rows.Count == 1)
            {
                return;
            }
            dtCurrentTable.Rows.RemoveAt(dtCurrentTable.Rows.Count - 1);
            dtCurrentTable.AcceptChanges();
            DataRow dr = null;
            for (int i = 0; i < dtCurrentTable.Rows.Count; i++)
            {
                TextBox txtwemp = (TextBox)(gveWork.Rows[i].Cells[1].FindControl("txtwemp"));
                TextBox txtwDesig = (TextBox)(gveWork.Rows[i].Cells[2].FindControl("txtwDesig"));
                TextBox txtwfrom = (TextBox)(gveWork.Rows[i].Cells[3].FindControl("txtwfrom"));
                TextBox txtwto = (TextBox)(gveWork.Rows[i].Cells[4].FindControl("txtwto"));
                TextBox txtwtotalexp = (TextBox)(gveWork.Rows[i].Cells[5].FindControl("txtwtotalexp"));

                dr = dtCurrentTable.NewRow();

                dr["RowNumber"] = i + 2;
                dtCurrentTable.Rows[i]["Col1"] = txtwemp.Text;
                dtCurrentTable.Rows[i]["Col2"] = txtwDesig.Text;
                //dtCurrentTable.Rows[i]["Col3"] = txtworkexp.Text;
                dtCurrentTable.Rows[i]["Col3"] = txtwfrom.Text;
                dtCurrentTable.Rows[i]["Col4"] = txtwto.Text;
                dtCurrentTable.Rows[i]["Col5"] = txtwtotalexp.Text;
            }

            dtCurrentTable.AcceptChanges();

            ViewState["CurrentTable3"] = dtCurrentTable;

            gveWork.DataSource = dtCurrentTable;
            gveWork.DataBind();

            for (int i = 0; i < dtCurrentTable.Rows.Count; i++)
            {
                TextBox txtwemp = (TextBox)(gveWork.Rows[i].Cells[1].FindControl("txtwemp"));
                TextBox txtwDesig = (TextBox)(gveWork.Rows[i].Cells[2].FindControl("txtwDesig"));
                TextBox txtwfrom = (TextBox)(gveWork.Rows[i].Cells[3].FindControl("txtwfrom"));
                TextBox txtwto = (TextBox)(gveWork.Rows[i].Cells[4].FindControl("txtwto"));
                TextBox txtwtotalexp = (TextBox)(gveWork.Rows[i].Cells[5].FindControl("txtwtotalexp"));

                dr = dtCurrentTable.NewRow();
                dr["RowNumber"] = i + 1;

                txtwemp.Text = dtCurrentTable.Rows[i]["Col1"].ToString();
                txtwDesig.Text = dtCurrentTable.Rows[i]["Col2"].ToString();
                //txtworkexp.Text = dtCurrentTable.Rows[i]["Col3"].ToString();
                txtwfrom.Text = dtCurrentTable.Rows[i]["Col3"].ToString();
                txtwto.Text = dtCurrentTable.Rows[i]["Col4"].ToString();
                txtwtotalexp.Text = dtCurrentTable.Rows[i]["Col5"].ToString();
            }
            dtCurrentTable.Dispose();
            binddate();
        }
        catch { }
    }
    //-----------------------------------add Work Row---------------------------
    void addwork()
    {

        for (int i = 0; i < gveWork.Rows.Count; i++)
        {
            if (((TextBox)(gveWork.Rows[i].Cells[1].FindControl("txtwemp"))).Text == string.Empty)
            {
                dut.DisplayAJAXMessage(Page, "Fill the Employer First");
                TextBox vch1 = (TextBox)(gveWork.Rows[i].Cells[1].FindControl("txtwemp"));
                vch1.Focus();
                return;
            }
        }
        try
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable3"];
            DataRow dr = null;

            for (int i = 0; i < dtCurrentTable.Rows.Count; i++)
            {
                TextBox txtwemp = (TextBox)(gveWork.Rows[i].Cells[1].FindControl("txtwemp"));
                TextBox txtwDesig = (TextBox)(gveWork.Rows[i].Cells[2].FindControl("txtwDesig"));
                TextBox txtwfrom = (TextBox)(gveWork.Rows[i].Cells[3].FindControl("txtwfrom"));
                TextBox txtwto = (TextBox)(gveWork.Rows[i].Cells[4].FindControl("txtwto"));
                TextBox txtwtotalexp = (TextBox)(gveWork.Rows[i].Cells[5].FindControl("txtwtotalexp"));

                dr = dtCurrentTable.NewRow();

                dr["RowNumber"] = i + 2;
                dtCurrentTable.Rows[i]["Col1"] = txtwemp.Text;
                dtCurrentTable.Rows[i]["Col2"] = txtwDesig.Text;
                dtCurrentTable.Rows[i]["Col3"] = txtwfrom.Text;
                dtCurrentTable.Rows[i]["Col4"] = txtwto.Text;
                dtCurrentTable.Rows[i]["Col5"] = txtwtotalexp.Text;
            }

            dtCurrentTable.Rows.Add(dr);

            ViewState["CurrentTable3"] = dtCurrentTable;

            gveWork.DataSource = dtCurrentTable;
            gveWork.DataBind();

            for (int i = 0; i < dtCurrentTable.Rows.Count; i++)
            {
                TextBox txtwemp = (TextBox)(gveWork.Rows[i].Cells[1].FindControl("txtwemp"));
                TextBox txtwDesig = (TextBox)(gveWork.Rows[i].Cells[2].FindControl("txtwDesig"));
                TextBox txtwfrom = (TextBox)(gveWork.Rows[i].Cells[3].FindControl("txtwfrom"));
                TextBox txtwto = (TextBox)(gveWork.Rows[i].Cells[4].FindControl("txtwto"));
                TextBox txtwtotalexp = (TextBox)(gveWork.Rows[i].Cells[5].FindControl("txtwtotalexp"));

                dr = dtCurrentTable.NewRow();
                dr["RowNumber"] = i + 1;
                txtwemp.Text = dtCurrentTable.Rows[i]["Col1"].ToString();
                txtwDesig.Text = dtCurrentTable.Rows[i]["Col2"].ToString();
                txtwfrom.Text = dtCurrentTable.Rows[i]["Col3"].ToString();
                txtwto.Text = dtCurrentTable.Rows[i]["Col4"].ToString();
                txtwtotalexp.Text = dtCurrentTable.Rows[i]["Col5"].ToString();
            }
            dtCurrentTable.Dispose();
        }
        catch { }
    }
    
    protected void btnAddGVwork_Click(object sender, EventArgs e)
    {
        addwork();
    }
    protected void btnRemGVwork_Click(object sender, EventArgs e)
    {
        remwork();
    }

    protected void btnEditExperience_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        try
        {
            if (Session["MobileNo"] != null)
            {
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = false;
                edurow.Visible = false;
                workrow.Visible = true;
                langrow.Visible = false;
                declaretionrow.Visible = false;
                captcharow.Visible = false;
                divfinalSubmit.Visible = false;
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "txtdob_TextChanged()");
        }
    }



    /// <summary>
    /// /////////////////////////////////////////////////LANGUAGE DETAILS ADD UPDATE//////////////////////////////////
    /// </summary>
    protected void btnlang_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        try
        {
            if (Session["MobileNo"] != null)
            {
                string sql = @"exec USP_GetComputerSkillRequired " + dllapplytype.SelectedValue + "";
                string strTyping = " ";
                DataTable dte = dut.getDataTable(sql);
                if (dte.Rows.Count > 0) //if exist
                {
                    if (dte.Rows[0].ItemArray[0].ToString() == "Y" && ddllangComp.SelectedValue == "N")
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You are not eligible, You do not have Computer Knowledge/Skill...')", true);
                    }
                    else
                    {
                        if (dllapplytype.SelectedValue == "12")
                            strTyping = " [LangEngTyping] = '" + ddltypingEN.SelectedValue + "'," + " [LangHindiTyping] = N'" + ddltypingHN.SelectedValue + "',";

                        string str = "Update [dbo].[ApplicationEntry]  Set " +
                             " [LangEngRead] = N'" + ddler.SelectedValue + "'," +
                             " [LangEngWrt] =  '" + ddlew.SelectedValue + "'," +
                             " [LangEngSpk] = '" + ddles.SelectedValue + "'," +
                             " [LangHindiRead] = '" + ddlhr.SelectedValue + "'," +
                             " [LangHindiWrt] = N'" + ddlhw.SelectedValue + "'," +
                             " [LangHindiSpk] = '" + ddlhs.SelectedValue + "' ," + strTyping +
                             " [IsComputerKnowledge] = '" + ddllangComp.SelectedValue + "' ," +
                             " [UpdatedDate] = getdate() " +
                             " Where [ID] = " + hdnID.Value;

                        if (dut.excuteSql(str.ToString()) > 0)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the " + positiontext + " is accepted! For phase V')", true);
                            namerow.Visible = false;
                            personalrow.Visible = false;
                            addressrow.Visible = false;
                            edurow.Visible = false;
                            workrow.Visible = false;
                            langrow.Visible = false;
                            declaretionrow.Visible = true;
                            captcharow.Visible = true;
                            Panel2.Visible = true;
                            divfinalSubmit.Visible = true;
                        }
                        else
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);

                    }

                }
                else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnlang_Click()");
        }
    }

    protected void ddllangComp_SelectedIndexChanged(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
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

    protected void btnEditLanguage_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        try
        {
            if (Session["MobileNo"] != null)
            {
                namerow.Visible = false;
                personalrow.Visible = false;
                addressrow.Visible = false;
                edurow.Visible = false;
                workrow.Visible = false;
                langrow.Visible = true;
                declaretionrow.Visible = false;
                captcharow.Visible = false;
                divfinalSubmit.Visible = false;
            }
            else if (Session["PostType"] != null)
            {
                Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
        catch (SystemException ex)
        {
            dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "txtdob_TextChanged()");
        }
    }

    /// <summary>
    /// /////////////////////////////////////////////////PHOTO DETAILS ADD UPDATE//////////////////////////////////
    /// </summary>
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        positiontext = dllapplytype.SelectedItem.Text;
        if (Session["MobileNo"] != null)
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

                string str = " Update [dbo].[ApplicationEntry]  Set App_Status='A', " + //jyotshna
                             " [IsAgree] = '1'," +
                             " [PhotoUrl] =  '" + dpathp + "'," +
                             " [SignUrl] = '" + dpaths + "'," +
                             " [UpdatedDate] = getdate() " +
                             " Where [ID] = " + hdnID.Value;

                string confirmValue = Request.Form["confirm_value"];
                if (confirmValue == "Yes")
                {
                    if (dut.excuteSql(str.ToString()) > 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your Application for the " + positiontext + " is accepted!')", true);
                        namerow.Visible = false;
                        personalrow.Visible = false;
                        addressrow.Visible = false;
                        edurow.Visible = true;
                        workrow.Visible = false;
                        langrow.Visible = false;
                        declaretionrow.Visible = false;
                        captcharow.Visible = false;
                        Panel2.Visible = false;
                    }
                    else
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please try again...')", true);
                    a = true;
                }
            }
            catch (SystemException ex)
            {
                dut.SetError(ex.ToString(), "ApplicationForm.aspx" + "btnsubmit_Click()");
            }
            finally { }
            if (a)
            {
                lblmsg.Text = "Your Application for ICDS " + Session["PostType"].ToString() + " - " + positiontext + " is Successfully Submitted !";
                bool isSentSMS = sms.sendSingleSMS(txtmob.Text.Trim(), "Dear applicant, " + lblmsg.Text);
                Response.Redirect("ViewPrint.aspx");     //go to print page
            }
        }
        else if (Session["PostType"] != null)
        {
            Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString());
        }
        else
        {
            Response.Redirect("http://icdsbih.gov.in/");
        }
    }
}