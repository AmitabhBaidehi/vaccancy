using System;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI.WebControls;
using esms_client;

public partial class GetE_OTP : System.Web.UI.Page
{
    ClsCS cls = new ClsCS();
    SMSHttpPostClient sms = new SMSHttpPostClient();
    SqlUtility sqluti = new SqlUtility();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            imgSendOtpProgress.Visible = false;
            if (!IsPostBack)
            {                
                if ((Request.QueryString["o"].ToString().ToUpper()) == "NNM" || (Request.QueryString["o"].ToString().ToUpper()) == "PMMVY")
                {
                    isResidentOfBihar("Y");
                    heading.InnerText = Request.QueryString["o"].ToString().ToUpper();
                    lblPost.Text = Request.QueryString["o"].ToString().ToUpper();
                    string positionFor = Request.QueryString["o"].ToString().ToUpper();
                    string District = "0";

                    str = @"SELECT cast(count(1) as nvarchar) cnt  FROM [ICDS_Vacancy].[dbo].[Default_PDF]  where status=1 and 
                    Vacancy_For='" + positionFor + "' and DistrictID=" + District + @" and getdate() between Opening_Date and Closing_Date
                    Union all
                    Select 'You can apply From ' + convert(nvarchar,Opening_Date,100) +' To '+ convert(nvarchar,Closing_Date,100) cnt
                    FROM [ICDS_Vacancy].[dbo].[Default_PDF]  where status=1 and Vacancy_For='" + positionFor + "' and DistrictID=" + District;

                    DataTable dt1 = cls.getDataTable(str);
                    if (dt1.Rows.Count > 0)
                    {
                        if (Convert.ToInt16(dt1.Rows[0].ItemArray[0]) > 0)
                        {
                            btnGetOTP.Enabled = true;
                            trOTP.Visible = false;
                            ViewState["qs"] = Request.QueryString["o"].ToString();
                            //bindpost();
                        }
                        else
                        {
                            btnGetOTP.Enabled = false;
                            trOTP.Visible = false;
                            string strDt = dt1.Rows[1].ItemArray[0].ToString();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + strDt + "');", true);
                        }
                    }
                    if (Request.QueryString["o"].ToString().ToUpper() == "PMMVY")
                    {
                        lblHelpDeskMail.Text = "pmmvyhr2019@gmail.com";
                    }
                    else if (Request.QueryString["o"].ToString().ToUpper() == "NNM")
                    {
                        lblHelpDeskMail.Text = "hrnnmbihar@gmail.com";
                    }
                    else
                    {
                        Response.Redirect("Default.aspx?o=" + Session["PostType"].ToString().ToUpper());
                    }
                }
            }
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetE_OTP.aspx" + "pageLoad()");
        }
    }

    protected void isResidentOfBihar(string val)
    {
        if (val == "Y")
        {
            bindpost("ALL");
            imgNonBihar.Visible = false;
            imgBihar.Visible = true;
            strNonBihar.Visible = false;
            strBihar.Visible = true;
        }
        else
        {
            bindpost("DISTRICT");
            imgNonBihar.Visible = true;
            imgBihar.Visible = false;
            strNonBihar.Visible = true;
            strBihar.Visible = false;
        }        
    }

    protected void dllapplytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Visible = false;
            DistrictDropDownSet();
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetE_OTP.aspx" + "dllapplytype_SelectedIndexChanged()");
        }
    }

    protected void ddlresidentyn_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Visible = false;
            isResidentOfBihar(ddlresidentyn.SelectedValue);
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetOTP.aspx" + "ddlresidentyn_SelectedIndexChanged()");
        }
    }

    void bindpost(string PostLevel)
    {
        try
        {
            if (PostLevel == "ALL")
            {
                dllapplytype.DataSource = cls.getDataTable("SELECT PositionID, PositionName FROM PositionMaster where status=1 and PositionType = '" + Request.QueryString["o"].ToString() + "' ORDER BY sortkey asc");
            }
            else
            {
                dllapplytype.DataSource = cls.getDataTable("SELECT PositionID, PositionName FROM PositionMaster where status=1 and PositionType = '" + Request.QueryString["o"].ToString() + "' and AreaLevel= 'State' ORDER BY sortkey asc");
            }
            dllapplytype.DataTextField = "PositionName";
            dllapplytype.DataValueField = "PositionID";
            dllapplytype.DataBind();
            dllapplytype.Items.Insert(0, "--Select--");

            DistrictDropDownSet();
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetE_OTP.aspx" + "bindPost()");
        }
    }

    protected void btnGetOTP_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtmob.Text.Trim().Length == 10)
            {

                if (Convert.ToInt64(txtmob.Text.Length) == 10)
                {
                    string sql = @"exec USP_CheckApplicationStatus '" + dllapplytype.SelectedValue + "','" + txtmob.Text.Trim() + "'";
                    DataTable dte = cls.getDataTable(sql); //Find Application Status
                    if (dte.Rows.Count > 0)
                    {
                        imgSendOtpProgress.Visible = true;
                        lblMessage.Visible = true;
                        Random r = new Random();

                        string OTP = r.Next(1000, 9999).ToString();
                        bool isSentOTP = sms.sendOTPMSG(txtmob.Text.Trim(), "Dear applicant,  " + OTP + " is your OTP for ICDS " + Request.QueryString["o"].ToString().ToUpper() + " - " + dllapplytype.SelectedItem.Text + " Vacancy. Please enter the OTP to proceed.");

                        //string OTP = "1234";
                        //bool isSentOTP = true;
                        if (isSentOTP == true) // if OTP sent to mobile , Proceed to OTP verification
                        {
                            Session["OTP"] = OTP;
                            if (Session["OTP"] != null)
                            {
                                imgSendOtpProgress.Visible = false;
                                lblmsgotp.Text = "OTP has been sent to <b>" + txtmob.Text.Trim() + "</b>";
                                txtmob.Enabled = false;
                                dllapplytype.Enabled = false;
                                trOTP.Visible = true;
                                btnVerify.Visible = true;
                                btnGetOTP.Text = "Resend OTP";
                                lblMessage.InnerText = "";
                            }
                            else
                            {
                                txtOTP.Text = "";
                                dllapplytype.Enabled = true;
                                lblmsgotp.Text = "Please Try again";
                                lblmsgotp.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                        else
                        {
                            txtmob.Enabled = true;
                            imgSendOtpProgress.Visible = false;
                            dllapplytype.Enabled = true;
                            lblmsgotp.Text = "Something went wrong, Please check your internet connection.";
                            lblmsgotp.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('You Are Not Registered For " + dllapplytype.SelectedItem.Text + " with this Mobile No.');", true);
                    }

                }
                else
                {
                    lblmsgotp.Text = "Invalid mobile number.";
                    lblmsgotp.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + lblmsgotp.Text + "');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Please enter 10 digit mobile number !!!');", true);
            }
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetE_OTP.aspx" + "btnGetOTP_Click()");
        }
    }

    int stringddlblock_Applyfor = 0;
    string appstatus = string.Empty;
    string appID = string.Empty;
    string RegNo = string.Empty;
    protected void btnVerify_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["OTP"] != null)
            {
                if (Session["OTP"].ToString() == txtOTP.Text.Trim())
                {
                    //----------------------------------Verify Mobile No Success---------------------------------
                    Session["MobileNo"] = txtmob.Text.Trim();
                    Session["AppliedDistrictId"] = ddldistrict_Applyfor.SelectedValue;
                    Session["IsResidentOfBihar"] = ddlresidentyn.SelectedValue;

                    Session["PostID"] = dllapplytype.SelectedValue;
                    Session["PostType"] = ViewState["qs"].ToString();
                    string sql = @"exec SP_CheckApplicationStatus '" + dllapplytype.SelectedValue + "','" + txtmob.Text.Trim() + "'";
                    DataTable dte = cls.getDataTable(sql); //Find Application Status
                    if (dte.Rows.Count > 0)
                    {
                        //----------------------------------On Success Data Find---------------------------------
                        appstatus = dte.Rows[0]["App_Status"].ToString();
                        appID = dte.Rows[0]["AppID"].ToString();
                        RegNo = dte.Rows[0]["RegNo"].ToString();
                        //---------------------------------------------------------------------------------------
                        Session["App_Status"] = dte.Rows[0]["App_Status"].ToString();
                        Session["AppID"] = dte.Rows[0]["AppID"].ToString();
                        Session["RegNo"] = dte.Rows[0]["RegNo"].ToString();
                        if (appstatus == "D")
                        {
                            Response.Redirect("Edit_Application.aspx");
                        }
                        else if (appstatus == "A")
                        {
                            Response.Redirect("ViewPrint.aspx");     //go to print page with RegNo
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Invalid status of candidate...');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Invalid status of candidate...');", true);
                        
                    }
                }
                else
                {
                    txtOTP.Text = string.Empty;
                    lblmsgotp.Text = "Invalid OTP...";
                    lblmsgotp.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Invalid OTP...');", true);
                    return;
                }
            }
            else
            {
                txtmob.Enabled = true;
                btnVerify.Visible = false;
                btnGetOTP.Visible = true;
                txtOTP.Text = string.Empty;
                lblmsgotp.Text = "Invalid OTP...";
                lblmsgotp.ForeColor = System.Drawing.Color.Red;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Invalid OTP...');", true);
                return;
            }
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetE_OTP.aspx" + "btnVerify_Click()");
        }
    }

    
    private void DistrictDropDownSet()
    {
        if (dllapplytype.SelectedValue == "--Select--")
        {
            districtbind();
        }
        else
        {
            string sql = @"exec USP_GetPositionLevel " + dllapplytype.SelectedValue + "";

            DataTable dte = cls.getDataTable(sql);
            if (dte.Rows.Count > 0)
            {
                if (dte.Rows[0].ItemArray[1].ToString().ToUpper() != "STATE")
                {
                    trApplyingDist.Visible = true;
                    Session["DistrictBind"] = "YES";
                    districtbind();
                }
                else
                {
                    trApplyingDist.Visible = false;
                    Session["DistrictBind"] = "NO";
                }
            }
        }
    }
    string str;
    private void districtbind()
    {
        try
        {
            str = @"SELECT DistrictID,DistrictName FROM DistrictMaster";

            if (dllapplytype.SelectedValue == "9")
                str += @" WHERE DistrictID NOT IN(1,8,12,34) ";
            else if (dllapplytype.SelectedValue == "10")
                str += @" WHERE DistrictID NOT IN(5,10,16,14,19,21,26,29,30,37) ";
            else
                str += @" ";

            DataTable dt1 = cls.getDataTable(str);
            if (dt1.Rows.Count > 0)
            {
                ddldistrict_Applyfor.DataSource = dt1;
                ddldistrict_Applyfor.DataTextField = "DistrictName";
                ddldistrict_Applyfor.DataValueField = "DistrictID";
                ddldistrict_Applyfor.DataBind();
                ddldistrict_Applyfor.Items.Insert(0, "--Select--");
                dt1.Dispose();
                setDistrict();
            }
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetOTP.aspx" + "districtbind()");
        }
    }

    protected void setDistrict()
    {
        try
        {
            string distID = "0";
            if (ddldistrict_Applyfor.SelectedValue != "--Select--")
            {
                ListItem item = ddldistrict_Applyfor.Items.FindByValue(distID);
                if (item != null)
                    ddldistrict_Applyfor.SelectedValue = distID;
                else
                {
                    string strpost = dllapplytype.SelectedItem.Text + " position is not applicatble for your district..";
                    ddldistrict_Applyfor.SelectedItem.Text = "--Select--";
                    lblMessage.Visible = false;

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + strpost + "');", true);
                }
            }
        }
        catch (SystemException ex)
        {
            cls.SetError(ex.ToString(), "GetE_OTP.aspx" + "setDistrict()");
        }
    }

}