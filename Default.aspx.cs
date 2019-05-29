using System;

public partial class Admin_Default : System.Web.UI.Page
{
    public string PdfUrl_S_Adv = string.Empty;
    public string PdfUrl_D_Adv = string.Empty;
    public string PdfUrl_S_TOR = string.Empty;
    public string PdfUrl_TOR = string.Empty;
    public string PdfUrl_D_TOR = string.Empty;
    public string PdfUrl_S_Cor = string.Empty;
    public string PdfUrl_D_Cor = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["MobileNo"] = null;
            Session["PostType"] = null;
            Session["OTP"] = null;
            Session["AppliedDistrictId"] = null;
            Session["IsResidentOfBihar"] = null;
            Session["PostID"] = null;
            Session["DistrictBind"] = null;
            Session["AppID"] = null;
            Session["RegNo"] = null;

            if (Request.QueryString["o"] == null)
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
            else if (Request.QueryString["o"].ToString().ToUpper() == "PMMVY")
            {
                PdfUrl_S_Adv = "pdf/PMMVY/Advertisement/State Advt.pdf";            
                PdfUrl_S_TOR = "pdf/PMMVY/Guidelines/State Position ToR and Guideline.pdf";
                PdfUrl_S_Cor = "#";

                PdfUrl_D_Adv = "pdf/PMMVY/Advertisement/Dist Advt.pdf";
                PdfUrl_D_TOR = "pdf/PMMVY/Guidelines/District Position ToR and Guideline.pdf";            
                PdfUrl_D_Cor = "#";

                PdfUrl_TOR = "#";

                lblPost.Text = "PMMVY";
                nnmtr.Visible = false;
                nnmedittr.Visible = false;
                nnmReprint.Visible = false;
                pmmvytr.Visible = true;
                pmmvyedittr.Visible = true;
                pmmvyReprint.Visible = true;
                pmmvytable.Visible = true;
                nnmtable.Visible = false;
                nnmdate.Visible = false;
                pmmvydate.Visible = true;
                heading.InnerText = "Online Application For PMMVY 2019";
                lblHelpDeskMail.Text = "pmmvyhr2019@gmail.com";
            }
            else if (Request.QueryString["o"].ToString().ToUpper() == "NNM")
            {
                PdfUrl_S_Adv = "pdf/NNM/Advertisement/State Advt.pdf";
                PdfUrl_S_TOR = "pdf/NNM/TOR/State Position ToR and Guideline.pdf";
                PdfUrl_S_Cor = "#";

                PdfUrl_D_Adv = "pdf/NNM/Advertisement/Dist Advt.pdf";
                PdfUrl_D_TOR = "pdf/NNM/Guidelines/DistrictGuidlines.pdf";
                PdfUrl_D_Cor = "#";

                PdfUrl_TOR = "pdf/NNM/TOR/2621_1TOR for DPMU.pdf";

                lblPost.Text = "NNM";
                nnmtr.Visible = true;
                nnmedittr.Visible = true;
                nnmReprint.Visible = true;
                pmmvytr.Visible = false;
                pmmvyedittr.Visible = false;
                pmmvyReprint.Visible = false;
                pmmvytable.Visible = false;
                nnmtable.Visible = true;
                pmmvydate.Visible = false;
                nnmdate.Visible = true;
                heading.InnerText = "Online Application For NNM 2019";
                lblHelpDeskMail.Text = "hrnnmbihar@gmail.com";
            }
            else
            {
                Response.Redirect("http://icdsbih.gov.in/");
            }
        }
    }
}