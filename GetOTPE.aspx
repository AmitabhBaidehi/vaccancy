<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master" AutoEventWireup="true" CodeFile="GetOTPE.aspx.cs" Inherits="GetOTP" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:UpdatePanel runat="server">
        <ContentTemplate>--%>
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td colspan="2" class="tdbg">
                <font color="#CC3300">&nbsp;</font>
            </td>
        </tr>
        <tr>
            <td>
                <div>
                    <table width="100%">
                        <thead title="Verify Mobile"></thead>
                        <tbody>
                            <tr>
                                <td colspan="2">
                                    <img src="images/right-arrow.gif" alt="" height="16px" /><strong style="color: blue; font-size: medium"> Only for Resident of Bihar ..</strong><br />
                                    <img src="images/right-arrow.gif" alt="" height="16px" /><strong style="color: blue; font-size: medium"> Fields with </strong>
                                    <strong style="color: red; font-weight: 200;">*</strong>
                                    <strong style="color: blue; font-size: medium">is mandatory ..</strong>
                                </td>
                            </tr>
                            <tr><td style="text-align:center" colspan="2">
                                <b><span id="lblMessage" style="color:red;" runat="server" /></b>
                                </td></tr>
                            <tr>
                                <td>
                                    <br />
                                    Resident of Bihar (Yes/No) :</td>
                                <td>
                                    <div style="width: 50%; float: left">
                                        <br />
                                        <asp:DropDownList ID="ddlresidentyn" OnSelectedIndexChanged="ddlresidentyn_SelectedIndexChanged" AutoPostBack="true" runat="server" Width="300px">
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Value="N">No</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div style="width: 30%; float: left">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddlresidentyn" InitialValue="0" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>Name of the Position Applied For :</td>
                                <td>
                                    <div style="width: 50%; float: left">
                                        <asp:DropDownList ID="dllapplytype" OnSelectedIndexChanged="dllapplytype_SelectedIndexChanged" AutoPostBack="true" runat="server" Width="300px">
                                        </asp:DropDownList>
                                    </div>
                                    <div style="width: 10%; float: left">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="dllapplytype"
                                            ErrorMessage="Required" ForeColor="Red" InitialValue="--Select--" SetFocusOnError="True"
                                            ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </div>
                                    <div style="width: 30%; float: left"> 
                                         <asp:Label ID="lblmsgotp" runat="server" ForeColor="green" Font-Bold="true" />
                                    </div>
                                </td>
                            </tr>
                            <%----------------------------------------------------%>
                            <tr>
                                <td>Apply for District <strong style="color: red; font-weight: 200;">*</strong> :</td>
                                    <td>
                                        <div style="width: 50%; float: left">
                                        <asp:DropDownList ID="ddldistrict_Applyfor" runat="server" Width="300px" Enabled="false">
                                        </asp:DropDownList>
                                        </div>
                                        <div style="width: 10%; float: left">
                                        <asp:RequiredFieldValidator ID="Requiredddldistrict_Applyfor" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddldistrict_Applyfor" InitialValue="--Select--" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        </div>
                                    </td>
                            </tr>
                            <%----------------------------------------------------%>
                            <tr>
                                <td>Mobile <strong style="color: red; font-weight: 200;">*</strong> : </td>
                                <td>
                                    <div style="width: 40%; float: left">
                                        <asp:TextBox ID="txtmob" runat="server" Width="295px" MaxLength="10" onkeypress="return keyDownNumber()" Height="27px" placeholder="10 digit mobile number"></asp:TextBox>
                                    </div>
                                    <div style="width: 20%; float: left">
                                        <asp:Button ID="btnGetOTP" runat="server" CssClass="button purple"
                                            Text="Send OTP" ValidationGroup="x" OnClick="btnGetOTP_Click" />
                                    </div>
                                    <div style="width: 10%; float: left">
                                        <asp:RequiredFieldValidator ID="rvtxtmob" runat="server" ControlToValidate="txtmob"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </div>
                                    <div style="width: 25%; float: left" id="imgSendOtpProgress" runat="server">
                                        <img alt="" src="../images/loader.gif" style="height: 20px;" />
                                        Sending OTP... 
                                    </div>
                                </td>
                            </tr>
                            <tr id="trOTP" runat="server">
                                <td>OTP <strong style="color: red; font-weight: 200;">*</strong> :  </td>
                                <td>
                                    <div style="width: 40%; float: left">
                                        <asp:TextBox ID="txtOTP" runat="server" Width="295px" MaxLength="10" onkeypress="return keyDownNumber()" Height="27px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtOTP"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="y"></asp:RequiredFieldValidator>
                                    </div>
                                    <div style="width: 20%; float: left">
                                        <asp:Button ID="btnVerify" runat="server" CssClass="button purple"
                                            Text="Verify OTP" ValidationGroup="y" OnClick="btnVerify_Click" />
                                    </div>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <div style="margin: 0px 130px 0px 170px">
                    <table width="100%">
                        <caption>
                            <br />

                            <tr>
                                <td class="tdbg" colspan="2"><font color="#CC3300">Help Center <font color="#CC3300">Help Center</font> </font></td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2" style="text-align: center; font-size: 20px;"><b>For Any query regarding NNM / PMMVY vacancy </b></td>
                            </tr>
                            <tr>
                                <td style="text-align: right;"><b></b></td>
                                <td align="center" style="text-align: center"><b>Email ID : ####@####.com</b> </td>
                            </tr>
                            <tr>
                                <td align="right" style="text-align: right;">&nbsp;</td>
                                <td align="left" style="text-align: center"><b style="text-align: center; font-size: medium;">Contact No.&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : xxxx - xxxxx (For Any Query Related to Interview)</b><br />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="text-align: right;"><b>&nbsp;</b> </td>
                                <!-- <td align="center" style="text-align: center">
                            
                                      <b style="text-align: center">:</b><b> 09504449394 (Query Regarding TOR) </b>
                                    </td>-->
                            </tr>
                            <tr>
                                <td style="text-align: right;">&nbsp;</td>
                                <td style="text-align: center; font-size: medium; font-weight: bold;"><b>Time :&nbsp; 10:00 AM to 06:00 PM</b> <font color="#800000">(On Offical Day Only)</font></td>
                            </tr>
                            <tr>
                                <td style="text-align: right;">&nbsp; </td>
                                <td>&nbsp; </td>
                            </tr>
                        </caption>
                    </table>
                </div>
            </td>
        </tr>
        </caption>
                </caption>
    </table>
    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

