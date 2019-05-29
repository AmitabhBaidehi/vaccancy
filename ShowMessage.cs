using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using MsgBox;
/// <summary>
/// Summary description for ShowMessage
/// </summary>
public class ShowMessage
{
	public ShowMessage()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void DisplayMessage(string title,string message,Control controlname,string filename)
    {
        //Instaniate a new MessageBox
        MessageBox msgBox = new MessageBox();

        // Set the MessageBox, template file, title and message
        // msgBox.Template = Server.MapPath("MessageBox.tpl");
        msgBox.Template = HttpContext.Current.Server.MapPath(filename);
        msgBox.Title = title;//"Alert";
        msgBox.Message = message;//"Are you sure you want to continue.";

        // Add 2 buttons 
        msgBox.Buttons.Add(new MsgBox.Button("OK", "btn-primary", "Ok()"));
        msgBox.Buttons.Add(new MsgBox.Button("Cancel", "", "Cancel()"));

        // Custom template variable
        msgBox.Variable.Add("Icon", "Msg/msg_icon_1.png");

        // Place the control into a Pabel control
        //msgContainer.Controls.Add(msgBox);
        controlname.Controls.Add(msgBox);
    }
}