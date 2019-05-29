<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master"
    AutoEventWireup="true" CodeFile="AppPrint.aspx.cs" Inherits="Careers_AppPrint" EnableEventValidation="false"   %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
   <script src="../Scripts/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
function getAge(dateString) {
    var today = new Date();
    var birthDate = new Date(dateString);
    var age = today.getFullYear() - birthDate.getFullYear();
    var m = today.getMonth() - birthDate.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
        age--;
    }
    return age;
}

alert(getAge('2010/04/29'));
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>--%>
            <div>
                <table align="center">
                    <tr>
                        <td colspan="2">
                            <b>Cascading Dropdown Sample</b>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Select Country:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlCountry" runat="server" Width="200px">
                            </asp:DropDownList>
                            <asp:CascadingDropDown ID="CountryCascading" runat="server" Category="Country" TargetControlID="ddlCountry"
                                LoadingText="Loading District..." PromptText="Select District 1" ServiceMethod="BindCountrydropdown"
                                ServicePath="DropdownWebService.asmx">
                            </asp:CascadingDropDown>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Select State:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlState" runat="server" Width="200px">
                            </asp:DropDownList>
                            <asp:CascadingDropDown ID="StateCascading" runat="server" Category="State" TargetControlID="ddlState"
                                ParentControlID="ddlCountry" LoadingText="Loading District..." PromptText="Select District 2"
                                ServiceMethod="BindStatedropdown" ServicePath="DropdownWebService.asmx">
                            </asp:CascadingDropDown>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Select Region:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlregion" runat="server" Width="200px">
                            </asp:DropDownList>
                            <asp:CascadingDropDown ID="RegionCascading" runat="server" Category="Region" TargetControlID="ddlregion"
                                ParentControlID="ddlState" LoadingText="Loading District..." PromptText="select District 3"
                                ServiceMethod="BindRegiondropdown" ServicePath="DropdownWebService.asmx">
                            </asp:CascadingDropDown>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Button" />
                        </td>
                    </tr>
                </table>
            </div>
     <%--   </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
