<%@ Page Title="" Language="C#" MasterPageFile="CareersMasterPage.master" AutoEventWireup="true" CodeFile="ViewPrint.aspx.cs" Inherits="Admin_ViewPrint" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../Careers/icdsadvt.css" rel="stylesheet" type="text/css" />
    <script src="../Scripts/jquery.min.js" type="text/javascript"></script>
    <script src="../jquery.js" type="text/javascript"></script>
    <script type="text/javascript">

        function PrintDiv() {

            var divContents = $("#<%=pnlvw.ClientID%>").html();
            //var divContents = $(".page").html();
            var printWindow = window.open('', '', 'height=200,width=400');
            printWindow.document.write('</head><body >');
            printWindow.document.write(divContents);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            printWindow.print();

        }
    </script>
    <style type="text/css">
        
        .caps{
            text-transform:uppercase;
            
            
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style type="text/css">
        span {
            font-size: 12pt;
        }
    </style>
    <div style="border: thin solid #000000; margin: 0% 0% 0% 0%" id="pnlvw" runat="server">
        <table style="width: 100%;border:1px solid black">
            <tr>
                <td class="tdbg" colspan="3" style="font-weight:bold;text-align: center; font-size: 12pt;">Government of Bihar</td>
            </tr>
            <tr>
                <td class="tdbg" colspan="3" style="font-weight:bold;text-align: center; font-size: 12pt;">Directorate of Integrated Child Development Services(ICDS)</td>
            </tr>
            <tr>
                <td class="tdbg" colspan="3" style="font-weight:bold;text-align: center;">Online Application for <asp:Label ID="lblPostType" runat="server"></asp:Label> 2019</td>
            </tr>
            <tr>
                <td Style="font-size: 10pt;font-weight:bold">Registration No. : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="lblreg" runat="server" Style="font-size: 10pt;font-weight:bold"></asp:Label>
                </td>
                <td>&nbsp;
                    <img id="bcimg" runat="server" border="0" /></td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: center"><b>Candidate Details</b></td>
            </tr>
           <%---------------%>
            <tr>
                <td style="width: 35%;">
                    <b>1.</b> Name of the Position :
                </td>
                <td style="width: 40%;">
                    <asp:Label ID="lblpost" runat="server" Style="font-size: 12pt;"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="lblapplieddist" runat="server" Style="font-size: 12pt;"></asp:Label>
                </td>
                <td style="width: 25%; height: 20px; text-align: right; padding-right: 35px;" rowspan="2">
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <asp:Image ID="Image1" ImageUrl='<%# Eval("PhotoUrl") %>' runat="server" style="border: 2px solid #000000; height: 114px; width: 150px;" /></ItemTemplate>
                    </asp:Repeater>
                    
                </td>
            </tr>
            <%---------------%>
            <tr>
                <td style="width: 35%;"><b>2.</b> Name of the Candidate :</td>
                <td style="width: 40%;">
                    <asp:Label ID="lblname" runat="server" CssClass="caps"></asp:Label>
                </td>
            </tr>
            <%---------------%>
          
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: center"><b>Personal Details</b></td>
            </tr>
            <tr>
                <td style=""><b>3.</b> Category :</td>
                <td>
                    <asp:Label ID="lblCategory" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr>
                <td align="left" style=""><b>4.</b> Gender :
                </td>
                <td align="left">
                    <asp:Label ID="lblsex" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr>
                <td><b>5.</b> Name of Father/Husband :
                </td>
                <td>
                    <asp:Label ID="lblfathhusb" runat="server" CssClass="caps"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr>
                <td><b>6.</b> Name of Mother :
                </td>
                <td>
                    <asp:Label ID="lblMothers" runat="server" CssClass="caps"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr>
                <td><b>7.</b> Date of Birth :
                </td>
                <td>
                    <asp:Label ID="lbldob" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr>
                <td><b>8.</b> Age as on 01.01.2019 :
                </td>
                <td>
                    <asp:Label ID="lblagea" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>

            <tr>
                <td>
                    <b>9.</b> Resident of Bihar :
                </td>
                <td align="left">
                    <asp:Label ID="lblResid" runat="server"></asp:Label>
                </td>
                <td align="left" width="35%">&nbsp;</td>
            </tr>
            <tr>
                <td><b>9<i>(A)</i></b> Name of District
                </td>
                <td>
                    <asp:Label ID="lbldistrictname" runat="server"></asp:Label>
                </td>

            </tr>
            <tr>
                <td><b>9<i>(B)</i></b> Name of Block 
                </td>
                <td>
                    <asp:Label ID="lblblockname" runat="server"></asp:Label>
                </td>
            </tr>
            <tr id="domiciletr" runat="server">
                <td><b>9<i>(C)</i></b> Domicile Certificate No. and Date of Issue :
                </td>
                <td>
                    <asp:Label ID="lblresiddomicile" runat="server"></asp:Label>
                </td>
                <td><asp:Label ID="lblrddate" runat="server"></asp:Label></td>
            </tr>
            <tr id="castetr" runat="server">
                <td><b>9<i>(D)</i></b> Caste Certificate No. and Date of Issue :
                </td>
                <td style="">
                    <asp:Label ID="lblresidcaste" runat="server"></asp:Label>
                </td>
                <td><asp:Label ID="lblccdate" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td><b>10.</b> Handicapped  
                </td>
                <td align="left" id="Td5" runat="server">
                    <asp:Label ID="lblhandicapped" runat="server"></asp:Label>
                </td>
            </tr>
            <tr id="handitr" runat="server">
                <td><b>10<i>(A)</i></b> Handicapped Certificate No. 
                </td>
                <td>
                    <asp:Label ID="lblhandicappedcerti" runat="server"></asp:Label>
                </td>
            </tr>

            <tr>
                <td><b>11.</b> Belongs To Freedom Fighter Category :  
                </td>
                <td>
                    <asp:Label ID="lblfreedom" runat="server"></asp:Label>
                </td>
            </tr>
            <tr id="freedomtr" runat="server">
                <td><b>11<i>(A)</i></b> Freedom Fighter Certificate No.
                </td>
                <td>
                    <asp:Label ID="lblfreedomcerti" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <b>12.</b> Proof of Identification :
                </td>
                <td style="">
                    <asp:Label ID="lblident" runat="server"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; - &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblident0" runat="server" style="text-transform:uppercase"></asp:Label>
                </td>
            </tr>
            <tr>
                <td><b>13.</b> Email ID :
                </td>
                <td style="">
                    <asp:Label ID="lblemailid" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr>
                <td><b>14.</b> Mobile No :</td>
                <td style="">
                    <asp:Label ID="lblmobileno" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr>
                <td colspan="3">
                    <table class="mGrid" style="border: 1px solid gray; width: 100%;">
                        <tr>
                            <td align="center" colspan="2" style="text-align: left;" bgcolor="#E2E2E2"><b>15. <i>(A)</i></b> Permanent Address
                            </td>
                            <td align="center" colspan="2" style="text-align: left;" bgcolor="#E2E2E2"><b>15. <i>(B)</i></b> Correspondence Address
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="2" style="text-align: left;">
                                Address :&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblpadd" runat="server"></asp:Label>
                            </td>
                            <td align="left" colspan="2" style="text-align: left;">Address :&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblpadd1" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="2" style="text-align: left;">Pin:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblppin" runat="server"></asp:Label>
                            </td>
                            <td align="left" colspan="2" style="text-align: left;"><%--Pin:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblppin1" runat="server"></asp:Label>--%>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="2" style="text-align: left;">District :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblpdist" runat="server"></asp:Label>
                            </td>
                            <td align="left" colspan="2" style="text-align: left;"><%--District :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblpdist1" runat="server"></asp:Label>--%>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="2" style="text-align: left;">State :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblpstate" runat="server"></asp:Label></td>
                            <td align="left" colspan="2" style="text-align: left;"><%--State :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblpstate1" runat="server"></asp:Label>--%></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: left"><b>16. Details of Academic(from matriculation to professional qualification)</b></td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:GridView ID="GvEdu" runat="server" AutoGenerateColumns="False" 
                        Style="border: 1px solid gray; width: 100%;" CssClass="mGrid">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="Sl.No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Qualification
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblGraduation" runat="server" Text='<%# Eval("QualificationName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Name of Board/University/Institution
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblboad" runat="server" Text='<%# Eval("InstUnivBoard") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Specialization/Subject
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblSpecialization" runat="server" Text='<%# Eval("Special") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Passing Year
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblpassyear" runat="server" Text='<%# Eval("PassYr") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    (%) of marks
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblprecent" runat="server" Text='<%# Eval("Percentage") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: left"><b>17. Details of Work Experience</b></td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: left;font-weight:bold;">Working with ICDS ( Experience >1 years)  : &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="icdsexpir" runat="server" Text="Label"></asp:Label></td></tr>
            <tr>
                <td colspan="3">
                    <asp:GridView ID="gveWork" runat="server" AutoGenerateColumns="False" Style="border: 1px solid gray; width: 100%;text-align:center" CssClass="mGrid">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="Sl.No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black" />
                            <asp:TemplateField HeaderStyle-Width="30%" ItemStyle-Width="30%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Required Experience
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblGraduation" runat="server" Text='<%# Eval("ExperienceName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Name of Employer
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblwempl" runat="server" Text='<%# Eval("Employer") %>'></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="10%" ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Designation
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblwork" runat="server" Text='<%# Eval("Designation") %>'></asp:Label>
                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Area of Work Exp
                                </HeaderTemplate>
                                <ItemTemplate>
                                    &nbsp;&nbsp;<asp:Label ID="lblwexperince" runat="server" Text='<%# Eval("AreaOfWork") %>'></asp:Label>
                                </ItemTemplate>
                                
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderStyle-Width="10%" ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    From
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblwfrom" runat="server" Text='<%# Eval("DateFrom") %>'></asp:Label>
                                </ItemTemplate>
                                
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="10%" ItemStyle-Width="10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    To
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblto" runat="server" Text='<%# Eval("DateTo") %>'></asp:Label>
                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                <HeaderTemplate>
                                    Total Exp in
                                    <br />
                                    month
                                </HeaderTemplate>
                                <ItemTemplate>&nbsp;&nbsp;<asp:Label ID="lbltotalexpauto" text-align="center" runat="server" Text='<%# Eval("TotalExpMnth") %>'></asp:Label>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: right; font-size: 14pt; font-weight: bold;">Total Months :</td>
                <td id="tdtotal" runat="server" style="text-align: center; font-size: 12pt;">
                    <asp:Label ID="lbltotalexpir" runat="server" Text="Label"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: left"><b>Languages Known</b></td>
            </tr>
            <tr>
                <td colspan="3">
                    <table class="mGrid" style="border:1px ridge gray" width="100%">
                        <tr>
                            <td style="border:1px ridge gray">&nbsp;<b><i>Languages Known</i></b></td>
                            <td style="border:1px ridge gray">
                                <b>Reading</b>
                            </td>
                            <td style="border:1px ridge gray">
                                <b>Writing</b>
                            </td>
                            <td style="border:1px ridge gray">
                                <b>Speaking</b>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-left: 10px;border:1px ridge gray">
                                <b>English</b>
                            </td>
                            <td style="padding-left: 5px;border:1px ridge gray">
                                <asp:Label ID="lbler" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;border:1px ridge gray">
                                <asp:Label ID="lblew" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;border:1px ridge gray">
                                <asp:Label ID="lbles" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-left: 10px;border:1px ridge gray">
                                <b>Hindi</b>
                            </td>
                            <td style="padding-left: 5px;border:1px ridge gray">
                                <asp:Label ID="lblhr" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;border:1px ridge gray">
                                <asp:Label ID="lblhw" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;border:1px ridge gray">
                                <asp:Label ID="lblhs" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-left: 10px;border:1px ridge gray">
                                <b>Good Computer Knowledge/Skill :</b>
                            </td>
                            <td style="padding-left: 5px;border:1px ridge gray" colspan="3">
                                <asp:Label ID="lblcomputerknowledge" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: left"><b>18. Declaration by the Candidate</b></td>
            </tr>
            <tr>
                <td colspan="3" style="font-size:14px; text-align:justify">I hereby declare that all the above information submitted is correct. I undertake
                                to submit a self attested copy of relevant documents along with originals, in
                                supports of all the information provided above at the time of interview/counselling, if shortlisted. I
                                understand that in the event of any information being found suppressed/false or
                                incorrect or any ineligibility being detected before or after joining, my candidature/appointment
                                is liable to be cancelled and legal action may be taken against me.</td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td>Date : &nbsp;&nbsp;<asp:Label ID="date" runat="server" Text=""></asp:Label></td>
                <td></td>
                <td></td>
            </tr>
           <%-- <tr>
                <td>Place : &nbsp;&nbsp;<asp:Label ID="place" runat="server" Text=""></asp:Label></td>
                <td></td>
                <td></td>
            </tr>--%>
            <tr>
                <td></td>
                <td></td>
                <td><asp:Repeater ID="Repeater2" runat="server">
                        <ItemTemplate>
                            <asp:Image ID="Image1" ImageUrl='<%# Eval("SignUrl") %>' runat="server" style="border: 2px solid #000000; height: 50px; width: 150px;" /></ItemTemplate>
                    </asp:Repeater></td>
            </tr>
            <tr>
                <td></td>
                <td style="text-align: center">
                   
                </td>
                <td>Signature Of the Candidate</td>
            </tr>
            
            <tr>
                <td class="tdbg" colspan="3" style="font-weight:bold;text-align: center; font-size: 12pt;">2nd Floor,Indira Bhawan,R.C.Singh Road,Patna-800001,Bihar</td>
            </tr>
        </table>
    </div>
    <div>
        <table>
            <tr>
                <td></td>
                <td style="text-align: center">
                    <asp:ImageButton ID="ImageButton1" runat="server" ToolTip="print" ImageUrl="~/images/printer.png"
                        OnClientClick="PrintDiv()" />
                </td>
                <td></td>
            </tr>
        </table>
    </div>
</asp:Content>
