<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master"
    AutoEventWireup="true" CodeFile="Copy of ViewPrintfinal.aspx.cs" Inherits="Admin_ViewPrint" %>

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
            printWindow.document.write('<div><b><table style="width:100%"><tr><td style="text-align:center">Goverment of Bihar</td></tr><tr>');
            printWindow.document.write('<td style="text-align:center">Directorate of integrated Child Development Services(ICDS)</td>');
            printWindow.document.write('</tr><tr><td style="text-align:center">2nd Floor,Indira Bhawan,R.C.Singh Road,Patna-800001,Bihar</td>');
            printWindow.document.write('<tr><td><hr></hr></td></tr>');
            printWindow.document.write('</tr><tr><td></td></tr></table></b></div>');
            printWindow.document.write(divContents);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            printWindow.print();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style type="text/css">
span
{
	font-size:medium;
}
</style>
    <div style="border: thin solid #000000; margin:0% 1% 0% 1%" id="pnlvw" runat="server">
    
        <table>
            <tr>
                <td class="tdbg" colspan="3" style="text-align:center;">
                    Online Application</td>
            </tr>
            <tr>
                <td>
                    <b style="font-size: 12pt; padding-left:10px;">Registration No. :</b>
                </td>
                <td style="font-size: 12pt; padding-left:10px;"><b>
                    <asp:Label ID="lblreg" runat="server" style="font-size: medium;"></asp:Label>
                    </b>
                </td>
                <td>
                    &nbsp;
                    <img id="bcimg" runat="server" border="0" /></td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: center">
                    Candidate Details</td>
            </tr>
            <tr>
                <td style="width: 35%; padding-left:10px;">
                <b>1.</b> Name of the Position :</td>
                <td style="width: 40%; padding-left:10px;">
                    <asp:Label ID="lblpost" runat="server" style="font-size: medium;"></asp:Label>
                </td>
                <td style="width: 25%; :20px; text-align:right; padding-right:35px;" rowspan="4">
                    <img id="Photo" runat="server" alt="Photo" style="border: 2px solid #000000; height: 114px;
                        width: 150px;" />
                </td>
            </tr>
            <tr>
                <td style="width: 35%; padding-left:10px;">
                   <b>2.</b> Name of the Candidate 
                    :</td>
                <td style="width: 40%; padding-left:10px;">
                    <asp:Label ID="lblname" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 35%">
                </td>
                <td style="width: 40%">
                </td>
            </tr>
            <tr>
                <td style="width: 35%">
                </td>
                <td style="width: 40%">
                </td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align: center">
                    Personal Details</td>
            </tr>
            <tr>
                <td style="padding-left:10px;">
                    <b>3.</b> 
                    Category(Gen/EBC/BC/SC/ST/BC(F)) :</td>
                <td style="padding-left:10px;">
                    <asp:Label ID="lblCategory" runat="server"></asp:Label>
                </td>
                <td>
                </td>
            </tr>
              <tr>
                            <td align="left" style="padding-left:10px;">
                                <b>4.</b>Sex (Male/Female) :
                            </td>
                            <td align="left" style="padding-left:10px;">
                                <asp:Label ID="lblsex" runat="server"></asp:Label>
                            </td>
                              <td>
                                 </td>
                        </tr>
                         <tr>
                            <td style="padding-left:10px;">
                                <b>5.</b>Name of Father/Husband :
                            </td>
                            <td style="padding-left:10px;">
                                <asp:Label ID="lblfathhusb" runat="server"></asp:Label>
                            </td>
                             <td >
                                 </td>
                        </tr>
                          <tr>
                            <td style="padding-left:10px;">
                                <b>6.</b>Name of Mother :
                            </td>
                            <td style="padding-left:10px;">
                                <asp:Label ID="lblMothers" runat="server"></asp:Label>
                            </td>
                              <td>
                                 </td>
                        </tr>
                        <tr>
                            <td style="padding-left:10px;">
                                <b>7.</b> Date of Birth(DD/MM/yyyy) :
                            </td>
                            <td style="padding-left:10px;">
                                <asp:Label ID="lbldob" runat="server"></asp:Label>
                            </td>
                            <td>
                               </td>
                        </tr>
                          <tr>
                            <td style="padding-left:10px;">
                                <b>8.</b> Age as on 01.01.2016(Automatic Calculation) :
                            </td>
                            <td style="padding-left:10px;">
                                <asp:Label ID="lblagea" runat="server"></asp:Label>
                            </td>
                              <td>
                                </td>
                        </tr>
                          <%--<tr>
                            <td>
                                <b>.</b>Nationality :
                            </td>
                            <td>
                                <asp:Label ID="lblnat" runat="server"></asp:Label>
                            </td>
                              <td>
                                 </td>
                                 </tr>--%>
                              <tr>
                                  <td style="padding-left:10px;">
                                      <b>9.</b> Resident of Bihar 
                                      (Yes/No) :
                                  </td>
                                  <td align="left" style="padding-left:10px;">
                                      <asp:Label ID="lblResid" runat="server"></asp:Label>
                                  </td>
                                  <td align="left" style="padding-left:20px;" width="35%">
                                      &nbsp;</td>
                              </tr>
                              <tr>
                                  <td style="padding-left:10px;">
                                      <b>9a.</b>If yes (Please mention 
                                      domicile certificate No.and date issued by BDO/SDO/DM)
                                      Only applicable for reserver category :
                                  </td>
                                  <td style="padding-left:10px;">
                                      <asp:Label ID="lblresiddomicile" runat="server"></asp:Label>
                                  </td>
                                  <td>
                                     </td>
                              </tr>
                              <tr>
                                  <td style="padding-left:10px;">
                                     <b>9b.</b>If yes (Please mention 
                                      Caste certificate no.and date issued by BDO/SDO/DM)
                                      Only applicable for reserver category :
                                  </td>
                                  <td style="padding-left:10px;">
                                      <asp:Label ID="lblresidcaste" runat="server"></asp:Label>
                                  </td>
                                  <td>
                                     </td>
                              </tr>
                              <tr>
                                  <td style="padding-left:10px;">
                                      <b>10.</b>Proof of 
                                      Identification(Voter ID/Adhar Card/DL/PAN/any other proof of issued by Govt.) :
                                  </td>
                                  <td style="padding-left:10px;">
                                      <asp:Label ID="lblident" runat="server"></asp:Label>&nbsp&nbsp&nbsp&nbsp&nbsp
                                      <asp:Label ID="lblident0" runat="server"></asp:Label>
                                  </td>
                                  <td>
                                      </td>
                              </tr>
                              <tr>
                                  <td style="padding-left:10px;">
                                      <b>11.</b>PAN No.(If applicable) 
                                      :
                                  </td>
                                  <td style="padding-left:10px;">
                                      <asp:Label ID="lblpan" runat="server"></asp:Label>
                                  </td>
                                  <td>
                                      </td>
                              </tr>
                              <tr>
                                  <td style="padding-left:10px;">
                                      <b>12.</b>Email ID :
                                  </td>
                                  <td style="padding-left:10px;">
                                      <asp:Label ID="lblemailid" runat="server"></asp:Label>
                                  </td>
                                  <td>
                                    </td>
                              </tr>
                              <tr>
                                  <td style="padding-left:10px;">
                                      <b>13.</b>Mobile No :
                                  </td>
                                  <td style="padding-left:10px;">
                                      <asp:Label ID="lblmobileno" runat="server"></asp:Label>
                                  </td>
                                  <td>
                                     </td>
                              </tr>
                              <tr>
                                  <td colspan="3">
                                     <table class="mGrid" style="border: 1px solid gray; width:100%;">
                                          <tr>
                                              <td align="center" colspan="2" style="text-align: center;" bgcolor="#E2E2E2">
                                                  <b>14(A).</b> Permanent Address
                                              </td>
                                              <td align="center" colspan="2" style="text-align: center;" bgcolor="#E2E2E2">
                                                  <b>14(B).</b> Correspondence Address
                                              </td>
                                          </tr>
                                          <tr>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">Address :</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblpadd" runat="server"></asp:Label>
                                              </td>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">Address :</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblpadd1" runat="server"></asp:Label>
                                              </td>
                                          </tr>
                                          <tr>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">Pin:</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblppin" runat="server"></asp:Label>
                                              </td>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">Pin:</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblppin1" runat="server"></asp:Label>
                                              </td>
                                          </tr>
                                          <tr>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">District :</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblpdist" runat="server"></asp:Label>
                                              </td>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">District :</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblpdist1" runat="server"></asp:Label>
                                              </td>
                                          </tr>
                                          <tr>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">State :</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblpstate" runat="server"></asp:Label>
                                              </td>
                                              <td>
                                                  <span style="font-size: medium; padding:10px;">State :</span>
                                              </td>
                                              <td style="padding:5px;">
                                                  <asp:Label ID="lblpstate1" runat="server"></asp:Label>
                                              </td>
                                          </tr>
                                      </table>
                                  </td>
                              </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align:center">
                <b>15.</b>
                Details of Academic(from gradution to professional qualification)
                </td>
            </tr>
            <tr>
                <td colspan="3" style="border: 1px solid gray;">
                    <asp:GridView ID="GvEdu" runat="server" AutoGenerateColumns="False" ShowFooter="True"
                        style="border: 1px solid gray; width:100%;" CssClass="mGrid">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="Sl.No.">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Qualification
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblGraduation" runat="server" Text='<%# Eval("EduName") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Name of Board/University/Institution
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblboad" runat="server" Text='<%# Eval("InstUnivBoard") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Specialization
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblSpecialization" runat="server" Text='<%# Eval("Special") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Passing Year
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblpassyear" runat="server" Text='<%# Eval("PassYr") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    (%) of marks
                                    <br />
                                    <table style="text-align: center;" width="100%">
                                        <tr>
                                            <td style="width:33%; text-align:center">
                                                Total
                                            </td>
                                            <td style="width:33%; text-align:center">
                                                Obtain
                                            </td>
                                            <td style="width:34%; text-align:center">
                                                %
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <table style="text-align: center;" width="100%">
                                        <tr>
                                            <td style="width:33%; text-align:center">
                                                <asp:Label ID="lbltotal" runat="server" Text='<%# Eval("TotalMarks") %>'></asp:Label>
                                            </td>
                                            <td style="width:33%; text-align:center">
                                                <asp:Label ID="lblobtain" runat="server" Text='<%# Eval("ObtMarks") %>'></asp:Label>
                                            </td>
                                            <td style="width:34%; text-align:center">
                                                <asp:Label ID="lblprecent" runat="server" Text='<%# Eval("Percentage") %>'></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Grade
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblgrad" runat="server" Text='<%# Eval("Grad") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align:center">
                <b>16.</b>
                Details of Work Experience
                </td>
            </tr>
            <tr>
                <td colspan="3" style="border: 1px solid gray;">
                    <asp:GridView ID="gveWork" runat="server" AutoGenerateColumns="False" ShowFooter="True"
                        style="border: 1px solid gray; width:100%;" CssClass="mGrid">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="Sl.No." />
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Name of Employer
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblwempl" runat="server" Text='<%# Eval("Employer") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Designation
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblwork" runat="server" Text='<%# Eval("Position") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Area of work experience
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblwexperince" runat="server" Text='<%# Eval("Responsibility") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    From
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblwfrom" runat="server" Text='<%# Eval("DateFrom") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    To
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblto" runat="server" Text='<%# Eval("DateTo") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Total experience in
                                    <br />
                                    month(Automatic Calculate)
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbltotalexpauto" runat="server" Text='<%# Eval("TotalExpMnth") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
            <td colspan="2" style="text-align: right; font-size:14px; font-weight:bold;">Total Months :</td>
            <td id="tdtotal" runat="server" style="text-align: center; font-size: medium;"></td>
            </tr>
             <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align:center">
                <b>17.</b>
                Languages Known
                </td>
            </tr>
            <tr>
            <td colspan="3">
            <table class="mGrid" width="100%">
                        <tr>
                            <td>
                                &nbsp;Languages Known</td>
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
                            <td style="padding-left: 10px;">
                                <b>English</b>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lblew" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lbles" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lbler" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-left: 10px;">
                                <b>Hindi</b>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lblhw" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lblhs" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lblhr" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                         <tr>
                            <td style="padding-left: 10px;">
                                <b>Other Language</b>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lblotherlaguage1" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;">
                               
                            </td>
                            <td style="padding-left: 5px;">
                               
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-left: 10px;">
                                <b>Other</b>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lblllgw" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lbllgs" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="padding-left: 5px;">
                                <asp:Label ID="lbllgr" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </table>
            </td>
            </tr>
            <tr>
                <td colspan="3" bgcolor="#E2E2E2" style="text-align:center">
                <b>18.</b>Declaration by the Candidate
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    I hereby declare that all the above information submitted is correct.I undertake 
                    to submit a self attested copy of relevant documents along with 
                    originals,in supports of all the information provided above at the time of 
                    interview,if shortlisted.I understand that in the event of any information being 
                    found suppressed/false or incorrect or any ineligibility being detected before 
                    or after joining,my candidature/appointment is liable to be cancelled and legal 
                    action may be taken against me.</td>
            </tr>
            <tr>
            <td></td><td></td><td></td>
            </tr>
            <tr>
            <td>Date :</td><td></td><td></td>
            </tr>
            <tr>
            <td>Place :</td><td></td><td></td>
            </tr>
            <tr>
            <td></td><td></td><td>
                <img id="Sign" runat="server" alt="sing" height="50" width="150" /></td>
            </tr>
            <tr>
            <td></td><td style="text-align: center">
            <asp:ImageButton ID="ImageButton1" runat="server" ToolTip="print" ImageUrl="~/images/printer.png"
              OnClientClick="PrintDiv()" />
            </td><td>Signature Of the Candidate</td>
            </tr>
        </table>
    </div>
</asp:Content>
