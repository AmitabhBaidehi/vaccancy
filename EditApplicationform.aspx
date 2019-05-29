<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master"
    AutoEventWireup="true" CodeFile="EditApplicationform.aspx.cs" Inherits="Careers_EditApplicationform" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
   <script language="javascript">
       function checkAnswers() {
           var answer = "none";
           var uniform = true;

           for (i = 0; i < document.forms[0].elements.length; i++) {
               if (document.forms[0].elements[i].checked) {
                   if (answer == "none") {
                       answer = document.forms[0].elements[i].value;
                   }
                   else {
                       if (document.forms[0].elements[i].value != answer) {
                           uniform = false;
                       }
                   }
               }
           }

           if ((uniform == true) && (answer == "yes")) {
               window.location = "yes.htm";
           }
           else if ((uniform == true) && (answer == "no")) {
               window.location = "no.htm";
           }
           else {
               alert("Answers are not uniform");
           }
       }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table class="style1">
        <tr>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table class="style1">
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td>
                            <asp:Button ID="Button1" runat="server" OnClientClick="javascript: return confirm('Are you sure you want to add this estimate data?')"  Text="Button" onclick="Button1_Click" />
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
    </table>
</asp:Content>
