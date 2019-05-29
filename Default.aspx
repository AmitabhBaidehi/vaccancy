<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Admin_Default" %>

<asp:Content ID="Content3" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td colspan="2" class="tdbg">
                <font color="#CC3300"><span id="heading" runat="server"></span></font>
            </td>
        </tr>
        <tr>
            <td>
                <img src="images/right-arrow.gif" alt="" height="16px" /><strong style="color: blue; font-size: medium"> Important</strong>
                 <ul>
                    <li>Please Verify Your details once before final submission of your application, No modification allowed after Final Submission.<br/></li>
                    <li>You can Edit your application before Final Submission.<br/></li>
                    <li>You can Re-Print your application after Final Submission.</li>
                </ul>
            </td>
            <td>
                <table cellspacing="0" cellpadding="0" border="1" width="100%" >
                    <table style="margin-right: 5px; text-align: right; border: 1px solid black" align="right" id="nnmtable" runat="server">
                        <thead>
                            <tr>
                                <td style="text-align: center; border: 1px solid black; font-weight: bold">State</td>
                                <td style="text-align: center; border: 1px solid black; font-weight: bold">District</td>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td style="text-align: center; border: 1px solid black"><a href="<%=PdfUrl_S_Adv%>" target="_blank" class="linka">Advertisement</a></td>
                                <td style="text-align: center; border: 1px solid black"><a href="<%=PdfUrl_D_Adv%>" target="_blank" class="linka">Advertisement</a></td>
                            </tr>
                            <tr>
                                <td style="text-align: center; border: 1px solid black"><a href="<%=PdfUrl_S_TOR%>" target="_blank" class="linka">Guidlines & TOR</a></td>
                                <td style="text-align: center; border: 1px solid black"><a href="<%=PdfUrl_D_TOR%>" target="_blank" class="linka">Guidlines & TOR</a></td>
                            </tr>
                            <tr>
                                <td style="text-align: center; border: 1px solid black"><a href="<%=PdfUrl_S_Cor%>" target="_blank" class="linka">Corrigendum </a></td>
                                <td style="text-align: center; border: 1px solid black"><a href="<%=PdfUrl_D_Cor%>" target="_blank" class="linka">Corrigendum </a></td>
                            </tr>
                        </tbody>
                    </table>
                    <table style="margin-right: 50px; text-align: right; border: 1px solid black" align="right" id="pmmvytable" runat="server">
                        <thead>
                            <tr>
                                <td style="text-align: center; border: 1px solid black; font-weight: bold">State</td>
                                <td style="text-align: center; border: 1px solid black; font-weight: bold">District</td>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td style="text-align: center; border: 1px solid black"><a href='<%=PdfUrl_S_Adv%>' target="_blank" class="linka">Advertisement</a></td>
                                <td style="text-align: center; border: 1px solid black"><a href='<%=PdfUrl_D_Adv%>' target="_blank" class="linka">Advertisement</a></td>
                            </tr>
                            <tr>
                                <td style="text-align: center; border: 1px solid black"><a href='<%=PdfUrl_S_TOR%>' target="_blank" class="linka">Guidlines & TOR</a></td>
                                <td style="text-align: center; border: 1px solid black"><a href='<%=PdfUrl_D_TOR%>' target="_blank" class="linka">Guidlines & TOR</a></td>
                            </tr>
                            <tr>
                                <td style="text-align: center; border: 1px solid black"><a href='<%=PdfUrl_S_Cor%>' target="_blank" class="linka">Corrigendum </a></td>
                                <td style="text-align: center; border: 1px solid black"><a href='<%=PdfUrl_D_Cor%>' target="_blank" class="linka">Corrigendum </a></td>
                            </tr>
                        </tbody>
                    </table>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0"  width="100%" >
                     <%--<tr>
                        <td style="text-align:right"><a href='<%=PdfUrl_TOR%>' target="_blank" class="linka">Term of Reference (TOR) for Different
                        Position </a></td>
                    </tr>--%>
                    <tr>
                        <td style="text-align:right"><a href="pdf/Photo_Signature gildeline.pdf" class="linka" target="_blank">Guidelines for scanning the Photograph & Signature</a></td>
                    </tr>
                    <tr id="nnmtr" runat="server">
                        <td align="left" style="width: 99%; text-align: left;" colspan="2" >
                            <strong style="font-size: large;">
                                <a class="linka" href="GetOTP.aspx?o=NNM" target="_blank">Online Application For NNM</a>
                            </strong>
                        </td>
                    </tr>
                    <tr id="pmmvytr" runat="server">
                        <td align="left" style="width: 99%; text-align: left;" colspan="2" >
                            <strong style="font-size: large">
                                <a class="linka" href="GetOTP.aspx?o=PMMVY">Online Aplication For PMMVY</a>
                            </strong>
                        </td>
                    </tr>
                    <tr id="Tr1" runat="server">
                        <td align="left" style="width: 99%; text-align: left;">
                            <strong style="font-size: large">
                                <a class="linka" href="pdf/ICDS Vacancy 2019 Online Apllication Form Fill Up Guidelines.pdf">Important Guidelines for filling up Application form </a>
                            </strong>
                        </td>
                    </tr>
                    <tr Id="nnmReprint" runat="server">
                        <td align="left" style="width: 95%; text-align: left;">
                            <a class="linka" href="GetE_OTP.aspx?o=NNM" target="_blank">Re-Print Application Form </a>
                        </td>
                    </tr>
                    <tr id="pmmvyReprint" runat="server">
                        <td align="left" style="width: 95%; text-align: left;">
                            <a class="linka" href="GetE_OTP.aspx?o=PMMVY" target="_blank">Re-Print Application Form </a>
                        </td>
                    </tr>
                    <tr Id="nnmedittr" runat="server">
                        <td align="left" style="width: 95%; text-align: left;">
                            <a class="linka" href="GetE_OTP.aspx?o=NNM" target="_blank">Edit Application Form before final submission</a> 
                        </td>
                    </tr>
                    <tr id="pmmvyedittr" runat="server">
                        <td align="left" style="width: 95%; text-align: left;">
                            <a class="linka" href="GetE_OTP.aspx?o=PMMVY" target="_blank">Edit Application Form before final submission</a>
                        </td>
                    </tr>
                    <%-- <tr>
                        <td style="width: 95%; margin-right: 50px; text-align: left;" align="left">
                            <a href="#" class="linka" target="_blank">Shorlisted Candidate For Interview</a></td>
                    </tr>
                    <tr>
                        <td style="width: 95%; margin-right: 50px; text-align: left;" align="left">
                            <a href="#" class="linka" target="_blank">Merit List</a>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 95%; margin-right: 50px; text-align: left;" align="left">
                            <a href="#" class="linka" target="_blank">Final Result(SPMU:Consultant,Accountant,Project Associate)</a>&nbsp&nbsp&nbsp&nbsp
                            <a href="#" class="linka" target="_blank">Final Result(DPA,DC)</a>
                        </td>
                    </tr>--%>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="text-align: center; border: 1px solid black; font-weight: bold; width: 100%" id="nnmdate" runat="server">
                    <thead>
                        <tr>
                            <td rowspan="2" style="text-align: center; border: 1px solid black; font-weight: bold">क्र०सं०</td>
                            <td rowspan="2" style="text-align: center; border: 1px solid black; font-weight: bold">नियोजन हेतु निर्धारित कार्य </td>
                            <td colspan="2" style="text-align: center; border: 1px solid black; font-weight: bold">निर्धारित समय सीमा</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">District</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">State</td>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">1.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">ऑनलाइन आवेदन  करने की  तिथि</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">27.05.2019 से 17.06.2019</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">27.05.2019 से 17.06.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">2.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">जिलास्तरीय चयन समिति द्वारा औपचारिक रूप से चयनित अभ्यर्थियों  प्रमाण पत्रों के मिलान हेतु सूचना पत्र (CALL LETTER)  भेजने की तिथि </td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">20.06.2019 से 21.06.2019</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">24.06.2019 से 25.06.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">3.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">मूल प्रमाण पत्रों की जांच एवं साक्षात्कार की तिथि</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">05.07.2019 से 06.07.2019</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">09.07.2019 से 11.07.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">4.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">परिणाम (Result) प्रकाशन  की तिथि  </td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">09.07.2019</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">15.07.2019</td>
                        </tr>
                    </tbody>
                </table>

                 <table style="text-align: center; border: 1px solid black; font-weight: bold; width: 100%" id="pmmvydate" runat="server">
                    <thead>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">क्र०सं०</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">नियोजन हेतु निर्धारित कार्य </td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">निर्धारित समय सीमा</td>
                        </tr>
                        
                    </thead>
                    <tbody>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">1.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">विज्ञापन का दैनिक समाचार पत्रों में प्रकाशन</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">27.05.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">2.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">ऑनलाइन आवेदन प्राप्त करने की अंतिम तिथि</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">18.06.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">3.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">प्राप्त आवेदन की screening, योग्यता के आधार पर मेधासूची का निर्माण एवं प्रकाशन की अंतिम तिथि</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">23.06.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">4.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">मेधाक्रम अनुसार प्रमाण पत्रों की जाँच एवं साक्षत्कार</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">28-29.06.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">5.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">अंतिम रूप से मेधासूची का निर्माण एवं प्रकाशन</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">30.06.2019</td>
                        </tr>
                        <tr>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">6.</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">चयनित अभ्यर्थी हेतु नियुक्ति/नियोजन पत्र निर्गत करने की अंतिम तिथि</td>
                            <td style="text-align: center; border: 1px solid black; font-weight: bold">02.07.2019</td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <br/><br/>
                <div style="margin: 0px 130px 0px 170px">
                    <table width="100%">
                        <tr>
                            <td colspan="2" class="tdbg">
                                <font color="#CC3300">Help Center</font>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center" style="text-align: center; font-size: 20px;">
                                <b>For Any query regarding 
                                    <asp:Label ID="lblPost" runat="server"></asp:Label>
                                    vacancy  </b>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">
                                <b></b>
                            </td>
                            <td align="center" style="text-align: center">
                                <b>Email ID :
                                    <asp:Label ID="lblHelpDeskMail" runat="server"></asp:Label></b>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="text-align: right;">&nbsp;</td>
                            <td align="left" style="text-align: center">
                                <b style="text-align: center; font-size: medium;">Contact No.&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : 0612 - 2547960 (For Any Query Related to Online Application)</b><br />
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">&nbsp;</td>
                            <td style="text-align: center; font-size: medium; font-weight: bold;">
                                <b>Time :&nbsp; 10:00 AM to 06:00 PM</b>
                                <font color="#800000">(On Offical Day Only)</font></td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">&nbsp;
                            </td>
                            <td>&nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

