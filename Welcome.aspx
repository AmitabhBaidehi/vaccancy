<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master"
    AutoEventWireup="true" CodeFile="Welcome.aspx.cs" Inherits="Careers_Welcome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="icdsadvt.css" rel="stylesheet" type="text/css" />
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table width="100%">
        <tr>
            <td align="center" style="text-align: center;">
                <asp:ImageButton ID="ImageButton1" runat="server" ToolTip="print" ImageUrl="~/images/printer.png"
                    OnClick="ImageButton1_Click" />
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlvw" runat="server" Width="900px">
        <table width="100%" cellpadding="4" cellspacing="4" style="border: 3px double #000000">
            <tr>
                <td align="center" colspan="3">
                    <asp:Label ID="lblAppFor" runat="server" Font-Bold="True" Font-Size="14pt" Font-Underline="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%" valign="middle" style="text-align: left;">
                    &nbsp; &nbsp;<b style="font-size: 12pt;"> Registration No. :</b>&nbsp;
                </td>
                <td align="left" width="25%" valign="middle" style="text-align: left; font-size: large;">
                    <b>
                        <asp:Label ID="lblreg" runat="server"></asp:Label></b>
                </td>
                <td align="right" style="width: 40%; text-align: right;" width="40%">
                    <img id="bcimg" runat="server" border="0"></img>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span style="font-size: medium;"><b>1.</b> Proposed Position :&nbsp;</span>
                </td>
                <td align="left" width="v">
                    <asp:Label ID="lblpost" runat="server"></asp:Label>
                </td>
                <td align="center" valign="top" width="40%" rowspan="10" style="width: 40%;
                    text-align: center;">
                    <img runat="server" alt="Photo" id="Photo" height="220" width="190" style="border: 2px solid #000000;" />
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <b>
                        <asp:Label ID="lblpostdistt" runat="server"></asp:Label></b>
                </td>
                <td align="left" width="v">
                    <asp:Label ID="lblpostsubdistname" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span style="font-size: medium;"><b>2.</b> Name :&nbsp;</span>
                </td>
                <td align="left" width="35%">
                    <asp:Label ID="lblname" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span style="font-size: medium;"><b>3.</b> Father&#39;s Name : &nbsp;</span>
                </td>
                <td align="left" width="35%">
                    <asp:Label ID="lblfname" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="60%" colspan="2">
                    <span style="font-size: medium;"><b>4.</b> Address</span>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="2" width="60%">
                    <table style="border: 1px solid gray; " class="mGrid" width="100%">
                        <tr>
                            <td align="center" style="text-align: center;" colspan="2" width="50%">
                                <span style="font-size: medium;">&nbsp;<b>a)</b> Permanent :&nbsp;</span>
                            </td>
                            <td align="center" style="text-align: center;" colspan="2" width="50%">
                                <span style="font-size: medium;"><b>b)</b> Present:</span>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">
                                <span style="font-size: medium;">Address :</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblpadd" runat="server"></asp:Label>
                            </td>
                            <td width="25%">
                                <span style="font-size: medium;">Address :</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblpadd1" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">
                                <span style="font-size: medium;">Pin:</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblppin" runat="server"></asp:Label>
                            </td>
                            <td width="25%">
                                <span style="font-size: medium;">Pin:</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblppin1" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">
                                <span style="font-size: medium;">District :</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblpdist" runat="server"></asp:Label>
                            </td>
                            <td width="25%">
                                <span style="font-size: medium;">District :</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblpdist1" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">
                                <span style="font-size: medium;">State :</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblpstate" runat="server"></asp:Label>
                            </td>
                            <td width="25%">
                                <span style="font-size: medium;">State :</span>
                            </td>
                            <td width="25%">
                                <asp:Label ID="lblpstate1" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span style="font-size: medium;"><b>5.</b> Telephone : &nbsp; &nbsp; </span>
                </td>
                <td align="left" width="35%">
                    <asp:Label ID="lbltelephone" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    &nbsp; &nbsp; &nbsp;<span style="font-size: medium;">Mobile : &nbsp; &nbsp;</span>
                </td>
                <td align="left" width="35%">
                    <asp:Label ID="lblmob" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    &nbsp; &nbsp;&nbsp; <span style="font-size: medium;">Email&nbsp; : &nbsp;</span>
                </td>
                <td align="left" width="35%">
                    <asp:Label ID="lblemail" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span style="font-size: medium;"><b>6.</b> Date of Birth: &nbsp; &nbsp;</span>
                </td>
                <td align="left" width="35%">
                    <asp:Label ID="lbldob" runat="server"></asp:Label>
                    &nbsp;&nbsp; <b>7.&nbsp; Nationality :</b>&nbsp;&nbsp;
                    <asp:Label ID="lblnat" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="3" width="100%">
                    <span style="font-size: medium;"><b>8.</b> Education :(from Matric to professional
                        )</span>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3" width="100%">
                    <asp:GridView runat="server" AutoGenerateColumns="False" ID="GvEdu" 
                        Width="100%" CssClass="mGrid"
                        PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt" BorderStyle="Ridge"
                        BorderWidth="1px">
                        <AlternatingRowStyle CssClass="alt" />
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium; width: 10px;">Sno</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblsno" runat="server" Text='<%# Eval("RowNumber") %>' 
                                        Width="10px"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="20px" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium; width: 100px;">LevelExam</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblEduID" runat="server" Text='<%# Eval("EduName") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="200px" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium; width: 150px;">Board/Institution</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblInstUnivBoard" runat="server" 
                                        Text='<%# Eval("InstUnivBoard") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="200px" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium; width: 100px;">Year of
                                    <br />
                                    Passing</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblPassYr" runat="server" Text='<%# Eval("PassYr") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="100px" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium; width: 150px;">(%) of marks<br /> obtained</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblObtMarks" runat="server" Text='<%# Eval("ObtMarks") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="100px" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium; width: 150px;">Remarks</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblRemarkss" runat="server" Text='<%# Eval("Remarks") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="150px" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="2" width="60%">
                    <span style="font-size: medium;"><b>9.</b> Membership of Professional Associations :
                        &nbsp;</span>
                </td>
                <td align="left" width="40%">
                    <asp:Label ID="lblmembership" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="2" width="60%">
                    <span style="font-size: medium;"><b>10.</b> Other Training : &nbsp;</span>
                </td>
                <td align="left" width="40%">
                    <asp:Label ID="lblother" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="3" class="style2">
                    &nbsp; &nbsp; &nbsp;</td>
            </tr>
            <tr>
                <td align="left" colspan="3" width="100%">
                    <span style="font-size: medium;"><b>11.</b> Work Exprience/Employment Record:</span>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3" width="100%">
                    <asp:GridView ID="GvExp" runat="server" AutoGenerateColumns="False" 
                        Width="100%" CssClass="mGrid"
                        PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="Sno" HeaderStyle-Width="100px" />
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">DateFrom</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblDateFrom" runat="server" Text='<%# Eval("DateFrom") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">DateTo</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblDateTo" runat="server" Text='<%# Eval("DateTo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Employer</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblEmployer" runat="server" Text='<%# Eval("Employer") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Position Held</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblPosition" runat="server" Text='<%# Eval("Position") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Responsibility handled</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblResponsibility" runat="server" Text='<%# Eval("Responsibility") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span style="font-size: medium;"><b>12. Languages :</b> &nbsp;</span>
                </td>
                <td align="left" colspan="2" width="75%">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3" width="100%">
                    <table width="100%" class="mGrid">
                        <tr>
                            <td>
                                &nbsp; <b>Language</b>
                            </td>
                            <td>
                                <b>Writing</b>
                            </td>
                            <td>
                                <b>Speaking</b>
                            </td>
                            <td>
                                <b>Reading</b>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>English</b>
                            </td>
                            <td>
                                <asp:Label ID="lblew" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lbles" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lbler" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>Hindi</b>
                            </td>
                            <td>
                                <asp:Label ID="lblhw" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblhs" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblhr" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>Local Language</b>
                            </td>
                            <td>
                                <asp:Label ID="lblllgw" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lbllgs" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lbllgr" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="3" width="100%">
                    <span style="font-size: medium;"><b>13.</b> Work Undertaken that Best Illustrates Capability
                        to Handle the Tasks assigned</span>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3" width="100%">
                    <asp:GridView ID="gveWork" runat="server" AutoGenerateColumns="False" 
                        Width="100%" CssClass="mGrid" >
                       
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderStyle-Width="100px" 
                                HeaderText="Sno">
                            <HeaderStyle Width="100px" />
                            </asp:BoundField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: small;">Name of assignment
                                    <br />
                                    or project</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblProjectName" runat="server" Text='<%# Eval("ProjectName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Year</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblYeary" runat="server" Text='<%# Eval("Year") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Location</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblLocation" runat="server" Text='<%# Eval("Location") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Client</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblClient" runat="server" Text='<%# Eval("Client") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Main project features</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbProjectFeature" runat="server" 
                                        Text='<%# Eval("ProjectFeature") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Position held</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbwPosition" runat="server" Text='<%# Eval("Position") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <span style="font-size: medium;">Activities performed</span>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbwActivities" runat="server" Text='<%# Eval("Activities") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="3" width="100%">
                    <table width="100%" style="border: 1px solid gray; border-width: thin;" class="mGrid">
                        <tr>
                            <td align="center">
                                <span style="font-size: medium; text-align: justify"><b>14. Preferd District</b></span>
                            </td>
                            <td style="text-align: center;">
                                <b>1.</b> &nbsp;&nbsp;
                                <asp:Label ID="lblpfdis1" runat="server"></asp:Label>
                            </td>
                            <td style="text-align: center;">
                                <b>2.</b> &nbsp;&nbsp;
                                <asp:Label ID="lblpfdis2" runat="server"></asp:Label>
                            </td>
                            <td style="text-align: center;">
                                <b>3.</b> &nbsp;&nbsp;
                                <asp:Label ID="lblpfdis3" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="left" colspan="3" valign="top" width="100%">
                    &nbsp;
                    <asp:CheckBox ID="chkagree" runat="server" Checked="True" Enabled="False" />
                    &nbsp; &nbsp; I, the undersigned, cerfity that to the best of knowledge and belief, this 
                    CV Correctly descrives myself, my qualifications, and my exprience . I 
                    understand that any wilful misstatement described herein may lead to my 
                    disqualification or dismissal, if engaged.
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3" width="100%">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td align="right" colspan="3" style="text-align: right;">
                    <table style="width: 90%">
                        <tr>
                            <td>
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                            </td>
                            <td align="left" style="text-align: left;">
                                <span style=""><b>Signature</b></span>
                            </td>
                            <td align="right" colspan="4" style="text-align: right; ">
                                <span style="margin-right: 25px; margin-right:100px;"><b>Signature</b></span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                            </td>
                            <td>
                                &nbsp; &nbsp; &nbsp;
                            </td>
                            <td align="right" style="text-align: right;">
                                <img runat="server" alt="sing" id="Sign" height="50" width="190" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="right" colspan="3" style="text-align: right;">
                </td>
            </tr>
            <tr>
                <td align="right" colspan="3">
                    <table class="style1">
                        <tr>
                            <td align="right" valign="top">
                                <b>Note:</b>
                            </td>
                            <td valign="top" valign="top">
                                Education of the profile of the consultant will be done in accordance with procurement
                                guideline of the individual consultant as specified in chapter V (para 5.1 to 5.
                                6) of the guideline for selection and employment of consultant under IBRD loans
                                and IDA Credits &amp; Grants by World Bank Borrowers, January, 2011
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                &nbsp;</td>
                            <td valign="top" valign="top" style="text-align:center;">
                               <font color="#CC3300" 
                                    style="color: #000000; font-size: 12px; font-weight: bold; font-style: italic">  Send The Same Printed Copy Of This Application</font></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
