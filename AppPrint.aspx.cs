using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using System.Web.Services;
public partial class Careers_AppPrint : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        string a=ddlCountry.SelectedValue;
        string b=ddlCountry.SelectedItem.Text;
        string c = ddlState.SelectedValue;
        string d = ddlState.SelectedItem.Text; 
        string g = ddlregion.SelectedValue;
        string f = ddlregion.SelectedItem.Text;
    }
}