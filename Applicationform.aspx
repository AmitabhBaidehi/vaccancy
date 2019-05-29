<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master"
    AutoEventWireup="true" CodeFile="Applicationform.aspx.cs" Inherits="Careers_Applicationform" EnableEventValidation="false" %>

<%@ Register Assembly="RJS.Web.WebControl.PopCalendar" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="Scripts/jquery.min.js" type="text/javascript"></script>
    <script src="Scripts/moment.js" type="text/javascript"></script>
     <script type="text/Javascript">
                    function checkDec(el) {
                        var ex = /^[0-9]+\.?[0-9]*$/;
                        var eval=el.value;
                        if (ex.test(el.value) == false) {
                            el.value = el.value.substring(0, el.value.length - 1);
                        }
                        if (eval >= 101) {
                            el.value = el.value.substring(0, el.value.length - 1);
                        }
                        else {
                             
                        }
                    }
                </script>
     <script type = "text/javascript">
         function Confirm() {
             var confirm_value = document.createElement("INPUT");
             confirm_value.type = "hidden";
             confirm_value.name = "confirm_value";
             if (confirm("Please Verify Your details once, No Modification allowed after Final Submission. Are you want to submit?")) {
                 confirm_value.value = "Yes";
             } else {
                 confirm_value.value = "No";
             }
             document.forms[0].appendChild(confirm_value);
         }
    </script>
    <script type="text/javascript">
        $(function () {
            $("textarea").keyup(function () {
                var yourInput = $(this).val();
                re = /[`~!@#$%^&*()_|+\-=?;:'",.<>\{\}\[\]\\\/]/gi;
                var isSplChar = re.test(yourInput);
                if (isSplChar) {
                    var no_spl_char = yourInput.replace(/[`~!@#$%^&*()_|+\-=?;:'",.<>\{\}\[\]\\\/]/gi, '');
                    $(this).val(no_spl_char);
                }
            });
        });

        function calendarShown(sender, args) {
            sender._popupBehavior._element.style.zIndex = 10005;
        }
    </script>
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("You cannot select a day Later than today");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value()
            }
        }
    </script>


    <style type="text/css">
        .test .ajax__calendar_container {
            border: 1px solid #646464;
            background-color: lemonchiffon;
            color: red;
        }

        .MyCalendar .ajax__calendar_container th {
            padding: 0px;
        }

        .test .ajax__calendar_container td {
            background-color: lemonchiffon;
            padding: 0px;
        }

        .test .ajax__calendar_other .ajax__calendar_day, .MyCalendar .ajax__calendar_other .ajax__calendar_year {
            color: black;
        }

        .test .ajax__calendar_hover .ajax__calendar_day, .MyCalendar .ajax__calendar_hover .ajax__calendar_month, .MyCalendar .ajax__calendar_hover .ajax__calendar_year {
            color: black;
        }

        .test .ajax__calendar_active .ajax__calendar_day, .MyCalendar .ajax__calendar_active .ajax__calendar_month, .MyCalendar .ajax__calendar_active .ajax__calendar_year {
            color: black;
            font-weight: bold;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            if ($("#<%=ddlcat.ClientID%> option:selected").val() != "5") {
               $("#<%=c1.ClientID%>").show();
               $("#<%=c11.ClientID%>").show();
               $("#<%=c2.ClientID%>").show();
               $("#<%=c22.ClientID%>").show();
               $("#<%=tdt1.ClientID%>").show();
               $("#<%=tdt2.ClientID%>").show();
               $("#<%=tdt3.ClientID%>").show();
               $("#<%=tdt4.ClientID%>").show();

           }
           else {

               $("#<%=c1.ClientID%>").hide();
               $("#<%=c11.ClientID%>").hide();
               $("#<%=c2.ClientID%>").hide();
               $("#<%=c22.ClientID%>").hide();
               $("#<%=tdt1.ClientID%>").hide();
               $("#<%=tdt2.ClientID%>").hide();
               $("#<%=tdt3.ClientID%>").hide();
               $("#<%=tdt4.ClientID%>").hide();

           }
           $("#<%=ddlcat.ClientID%>").change(function () {
               if ($("#<%=ddlcat.ClientID%> option:selected").val() != "5") {

                    $("#<%=c1.ClientID%>").show();
                    $("#<%=c11.ClientID%>").show();
                    $("#<%=c2.ClientID%>").show();
                    $("#<%=c22.ClientID%>").show();
                    $("#<%=tdt1.ClientID%>").show();
                    $("#<%=tdt2.ClientID%>").show();
                    $("#<%=tdt3.ClientID%>").show();
                    $("#<%=tdt4.ClientID%>").show();

                }
                else {

                    $("#<%=c1.ClientID%>").hide();
                    $("#<%=c11.ClientID%>").hide();
                    $("#<%=c2.ClientID%>").hide();
                    $("#<%=c22.ClientID%>").hide();
                    $("#<%=tdt1.ClientID%>").hide();
                    $("#<%=tdt2.ClientID%>").hide();
                    $("#<%=tdt3.ClientID%>").hide();
                    $("#<%=tdt4.ClientID%>").hide();
                }
            });

       });
    </script>
    <script type="text/javascript">
        function validate(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }
        function isNumberDecimalKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }
    </script>
    <script type="text/javascript">
        var loadFile = function (event) {
            var output = document.getElementById('output');
            output.src = URL.createObjectURL(event.target.files[0]);
        };
    </script>
    <script type="text/javascript">
        var loadFile1 = function (event) {
            var output = document.getElementById('Img1');
            output.src = URL.createObjectURL(event.target.files[0]);
        };
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            if ($("#<%=ddlpstate.ClientID%> option:selected").val() != "5") {
                $("#<%=txtpotherstate.ClientID%>").hide();
            }
            else {

                $("#<%=txtpotherstate.ClientID%>").show();
            }

            if ($("#<%=ddlrstate.ClientID%> option:selected").val() != "5") {
                $("#<%=txtrotherstate.ClientID%>").hide();
            }
            else {

                $("#<%=txtrotherstate.ClientID%>").show();
            }

            $("#<%=ddlpstate.ClientID%>").change(function () {
                if ($("#<%=ddlpstate.ClientID%> option:selected").val() != "5") {
                    $("#<%=txtpotherstate.ClientID%>").hide();
                }
                else {

                    $("#<%=txtpotherstate.ClientID%>").show();
                }
            });

            $("#<%=ddlrstate.ClientID%>").change(function () {
                if ($("#<%=ddlrstate.ClientID%> option:selected").val() != "5") {
                    $("#<%=txtrotherstate.ClientID%>").hide();
                }
                else {

                    $("#<%=txtrotherstate.ClientID%>").show();
                }
            });
        });
    </script>

    <%--address district--%>
    <script type="text/javascript">
        $(document).ready(function () {
            if ($("#<%=ddlpdis.ClientID%> option:selected").val() != "39") {
                $("#<%=txtpotherdist.ClientID%>").hide();
            }
            else {
                $("#<%=txtpotherdist.ClientID%>").show();
            }

            if ($("#<%=ddlrdis.ClientID%> option:selected").val() != "39") {
                $("#<%=txtrotherdist.ClientID%>").hide();
            }
            else {
                $("#<%=txtrotherdist.ClientID%>").show();
            }
            $("#<%=ddlpdis.ClientID%>").change(function () {
                if ($("#<%=ddlpdis.ClientID%> option:selected").val() != "39") {
                    $("#<%=txtpotherdist.ClientID%>").hide();
                }
                else {
                    $("#<%=txtpotherdist.ClientID%>").show();
                }

                $("#<%=ddlrdis.ClientID%>").change(function () {
                    if ($("#<%=ddlrdis.ClientID%> option:selected").val() != "39") {
                        $("#<%=txtrotherdist.ClientID%>").hide();
                    }
                    else {

                        $("#<%=txtrotherdist.ClientID%>").show();
                    }
                });
            });
        });
    </script>
    <script type="text/javascript">
        function copyValue(Chk) {
            if (Chk.checked) {
                var textVal = document.getElementById('<%=txtpadd.ClientID%>').value;
                var textVal1 = document.getElementById('<%=ddlpdis.ClientID%>').value;
                var textVal2 = document.getElementById('<%=txtppin.ClientID%>').value;
                var textVal3 = document.getElementById('<%=ddlpstate.ClientID%>').value;
                var textVal4 = document.getElementById('<%=txtpotherstate.ClientID%>').value;
                var textVal5 = document.getElementById('<%=txtpotherdist.ClientID%>').value;
                document.getElementById('<%=txtp1add.ClientID%>').value = textVal;
               
                var lblDistrictNameselect = document.getElementById("<%=ddlpdis.ClientID %>");
                var lblDistrictNameselectText = lblDistrictNameselect.options[lblDistrictNameselect.selectedIndex].text;

                var lblstateNameselect = document.getElementById("<%=ddlpstate.ClientID %>");
                var lblstateNameselectText = lblstateNameselect.options[lblstateNameselect.selectedIndex].text;
                document.getElementById('<%=txtp1add.ClientID%>').value = textVal + ',' + lblDistrictNameselectText + ',' + lblstateNameselectText + ',' + textVal2;



                if ($("#<%=ddlpstate.ClientID%> option:selected").val() == "5") {
                    $("#<%=txtrotherstate.ClientID%>").show();
                    document.getElementById('<%=txtrotherstate.ClientID%>').value = textVal4;
                }
                if ($("#<%=ddlpdis.ClientID%> option:selected").val() == "39") {
                    $("#<%=txtrotherdist.ClientID%>").show();
                    document.getElementById('<%=txtrotherdist.ClientID%>').value = textVal5;
                }
            }
            else {
                document.getElementById('<%=txtp1add.ClientID%>').value = "";
                document.getElementById('<%=ddlrdis.ClientID%>').value = "";
                document.getElementById('<%=txtp1pin.ClientID%>').value = "";
                document.getElementById('<%=ddlrstate.ClientID%>').value = "";
                document.getElementById('<%=txtrotherstate.ClientID%>').value = "";
                document.getElementById('<%=txtrotherdist.ClientID%>').value = "";
            }
        }
    </script>
    <style type="text/css">
        #blur {
            background-color: White;
            moz-opacity: 0.5;
            khtml-opacity: .5;
            opacity: .5;
            filter: alpha(opacity=50);
            z-index: 120;
            height: 5%;
        }

        #progress {
            z-index: 100;
            background-color: Maroon;
            border: solid 1px black;
            padding: 5px 5px 5px 5px;
            text-align: center;
        }
    </style>
    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_initializeRequest(
            function () {
                if (document.getElementById) {
                    var progress = document.getElementById('progress');
                    var blur = document.getElementById('blur');
                    progress.style.width = '300px';
                    progress.style.height = '30px';
                    blur.style.height = document.documentElement.clientHeight;
                    progress.style.top = document.documentElement.clientHeight / 3 - progress.style.height.replace('px', '') / 2 + 'px';
                    progress.style.left = document.body.offsetWidth / 2 - progress.style.width.replace('px', '') / 2 + 'px';
                }
            }
        )
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%=txtpadd.ClientID%>").keyup(function () {
                $(this).val(($(this).val()).toUpperCase());
            });
            $("#<%=txtp1add.ClientID%>").keyup(function () {
                $(this).val(($(this).val()).toUpperCase());
            });
            $("#<%=txtemail.ClientID%>").keyup(function () {
                $(this).val(($(this).val()).toLowerCase());
            });
        });
    </script>


    <script type="text/javascript">
        function difference(d1, d2) {
            var m = moment(d1);
            var years = m.diff(d2, 'years');
            m.add(-years, 'years');
            var months = m.diff(d2, 'months');
            m.add(-months, 'months');
            var days = m.diff(d2, 'days');
            return { years: years, months: months, days: days };
        }
    </script>
    <script type="text/javascript">
        function callc() {
            var str1 = Date.parse("01/01/2019");
            var str_r = ($("#<%=txtdob.ClientID%>").val()).split("/");
            var str = Date.parse(str_r[2], str_r[1] - 1, str_r[0]);
            var result = difference(str1, str);
            if (($("#<%=ddlcat.ClientID%>").val() == "1") || ($("#<%=ddlcat.ClientID%>").val() == "2")) {
                var y = parseInt(result.years);
                if (y >= 21 && y < 42) {
                    document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                    document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                }
                else if (y == 42) {
                    if (parseInt(result.months) == 0) {
                        if (parseInt(result.days) == 0) {
                            document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                            document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                        }
                        else {
                            $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                            alert("Age Should be between in 21 to 42 fro this post");
                            document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                        }
                    }
                    else if (parseInt(result.months) > 0) {
                        $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                        alert("Age Should be between in 21 to 42 fro this post");
                        document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                    }
            }
            else {
                alert("Age Should be between in 21 to 42 fro this post");
                $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                    document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                }
        }
        else if (($("#<%=ddlcat.ClientID%>").val() == "3") || ($("#<%=ddlcat.ClientID%>").val() == "4") || ($("#<%=ddlcat.ClientID%>").val() == "6")) {
                var y = parseInt(result.years);
                if (y >= 21 && y < 40) {
                    document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                    document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                }
                else if (y == 40) {
                    if (parseInt(result.months) == 0) {
                        if (parseInt(result.days) == 0) {
                            document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                            document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                        }
                        else {
                            $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                            alert("Age Should be between in 21 to 40 for this post");
                            document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                        }
                    }
                    else if (parseInt(result.months) > 0) {
                        $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                        alert("Age Should be between in 21 to 40 for this post");
                        document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                    }
            }
            else {
                alert("Age Should be between in 21 to 40 for this post");
                $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                    document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                }

        }
        else if ($("#<%=ddlcat.ClientID%>").val() == "5") {
                if ($("#<%=rdbgender.ClientID%>").val() == "2") {
                    var y = parseInt(result.years);
                    if (y >= 21 && y < 40) {
                        document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                        document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                    }
                    else if (y == 40) {
                        if (parseInt(result.months) == 0) {
                            if (parseInt(result.days) == 0) {
                                document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                                document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                            }
                            else {
                                $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                                alert("Age Should be between in 21 to 40 for this post");
                                document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                        }
                    }
                    else if (parseInt(result.months) > 0) {
                        $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                        alert("Age Should be between in 21 to 40 for this post");
                        document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                    }
            }
            else {
                alert("Age Should be between in 21 to 40 for this post");
                $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                        document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                    }

            }
            else if ($("#<%=rdbgender.ClientID%>").val() == "1") {
                    var y = parseInt(result.years);
                    if (y >= 21 && y < 37) {
                        document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                        document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                    }
                    else if (y == 37) {
                        if (parseInt(result.months) == 0) {
                            if (parseInt(result.days) == 0) {
                                document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                            document.getElementById("<%=hf.ClientID %>").value = 'Age : ' + result.years + ' Years ' + result.months + ' Months ' + result.days + ' Days';
                        }
                        else {
                            $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                            alert("Age Should be between in 21 to 37 For this post");
                            document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                            }
                        }
                        else if (parseInt(result.months) > 0) {
                            $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                            alert("Age Should be between in 21 to 37 For this post");
                            document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                        }
                }
                else {
                    alert("Age Should be between in 21 to 37 For this post");
                    $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                    document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                }
        }
        else {
            alert("Select the Gender First");
            $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                    document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = "";
                }
        }
        else {
            alert("Select the Category First");
            $("#<%=txtdob.ClientID %>").val("").attr("BackColor", "Red");
                document.getElementById("<%=lblAgeMesg.ClientID %>").innerHTML = ""
            }
}
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:UpdatePanel runat="server">
        <ContentTemplate> --%>
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td colspan="2" class="tdbg"> <asp:Label ID="postType" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hdnID" runat="server" />
    <table style="width: 99%;" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <img src="images/right-arrow.gif" alt="" height="16px" /><strong style="color: blue; font-size: medium"> Only For Resident Of Bihar</strong><br />
                <img src="images/right-arrow.gif" alt="" height="16px" /><strong style="color: blue; font-size: medium"> Fields with </strong>
                <strong style="color: red; font-weight: 200;">*</strong>
                <strong style="color: blue; font-size: medium">is mandatory ..</strong>
            </td>
        </tr>
        <%---------------------------------------------------------------------------------------------------------------------------%>
        <tr id="namerow" runat="server">
            <td align="left">
                <br />
                <fieldset>
                    <legend>To be filled by the Candidate in CAPITAL LETTER :</legend>
                    <table style="width: 99%;">
                        <tr>
                            <td style="width: 25%;">1. Name of the Position Applied For <strong style="color: red; font-weight: 200;">*</strong> :
                            </td>
                            <td style="width: 25%;">
                                <asp:DropDownList ID="dllapplytype" runat="server" Width="275px" Enabled="false">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="dllapplytype"
                                    ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                    ValidationGroup="x"></asp:RequiredFieldValidator>
                            </td>
                            <td id="app_Dist_Lbl" runat="server" style="text-align: right;">Apply for District <strong style="color: red; font-weight: 200;">*</strong> :</td>
                            <td id="app_Dist_ddl" runat="server"  style="width: 25%; text-align: left">
                                <asp:DropDownList ID="ddldistrict_Applyfor" runat="server" Width="200px" OnSelectedIndexChanged="ddldistrict_Applyfor_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="Requiredddldistrict_Applyfor" runat="server" ForeColor="Red"
                                    ErrorMessage="Required" ControlToValidate="ddldistrict_Applyfor" InitialValue="--Select--" ValidationGroup="x"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <%------------------------------------%>
                        <tr>
                            <td>2. Name of the Candidate (In Capital Letter) <strong style="color: red; font-weight: 200;">*</strong> :
                            </td>
                            <td>
                                <asp:TextBox ID="txtname" runat="server" Width="270px" MaxLength="45"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rv" runat="server" ControlToValidate="txtname" ErrorMessage="Required"
                                    ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Custom"
                                    ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz " TargetControlID="txtname">
                                </asp:FilteredTextBoxExtender>
                            </td>
                            <td style="text-align: right; display: none" id="tdapplyforblocklbl" runat="server">Apply for Block <strong style="color: red; font-weight: 200;">*</strong> :</td>
                            <td id="tdapplyforblockddl" runat="server" style="width: 25%; text-align: left; display: none">
                                <asp:DropDownList ID="ddlblock_Applyfor" runat="server" Width="200px" AutoPostBack="true">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr id="trISRetired" runat="server">
                            <td colspan="3">
                                <strong style="font-size: medium">
                                    Have you retired from Government Organisation / Public Sector Unit  <strong style="color: red;">*
                                </strong> :
                             </td>                            
                            <td>
                                <asp:DropDownList ID="ddlRetiredFromGovt_PSU" runat="server" Width="200px" AutoPostBack="true" OnSelectedIndexChanged="ddlRetiredFromGovt_PSU_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Selected="True">--Select--</asp:ListItem>
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Value="N">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddlRetiredFromGovt_PSU" InitialValue="0" ValidationGroup="x"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <span style="color: Red">
                                    <asp:Label ID="lblMsgPhoto" runat="server" BackColor="YellowGreen"></asp:Label></span>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <%------------------------------------------------------------------------------------------------------------%>
        <asp:UpdatePanel ID="upanel1" runat="server">
            <ContentTemplate>
                <tr id="personalrow" runat="server">
                    <td align="left" colspan="2" class="">
                        <fieldset>
                            <legend>Personal Details</legend>
                            <table style="width: 98%;">
                                <tr>
                                    <td align="right" style="width: 25%">3. Category <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left" style="width: 25%">
                                        <asp:DropDownList ID="ddlcat" OnSelectedIndexChanged="ddlcat_SelectedIndexChanged" AutoPostBack="true" runat="server" Width="200px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddlcat" InitialValue="0" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>
                                    <td colspan="2" align="left" style="width: 25%">
                                        <asp:Label ID="lblcatmsg" runat="server"><span style="color:green">Please bring relevant certificate at the time of interview</span></asp:Label>
                                    </td>

                                </tr>
                                <tr>
                                    <td align="right" id="c2" runat="server">3a.  Please mention&nbsp; Caste certificate no. issued by BDO/SDO/DM/Other <span id="nine_d" runat="server" style="color: red">*</span><br />
                                    </td>
                                    <td align="left" id="c22" runat="server">
                                        <asp:TextBox ID="txtresidyn2" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxtresidyn2" runat="server" ControlToValidate="txtresidyn2"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtresidyn2">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td style="font-size: 7pt; text-align: left;" id="tdt3" runat="server">Issued Date<span id="nine_ddate" runat="server" style="color: red">*</span></td>
                                    <td align="left" id="tdt4" runat="server">
                                        <div style="position: inherit;">
                                            <asp:TextBox ID="txtccdt" runat="server" Width="190px" MaxLength="10" onkeydown="return false;"></asp:TextBox>
                                            <asp:CalendarExtender ID="CalendarExtender2" OnClientShown="calendarShown" runat="server" Format="MM/dd/yyyy"
                                                TargetControlID="txtccdt" CssClass="test" OnClientDateSelectionChanged="checkDate">
                                            </asp:CalendarExtender>
                                            <asp:RequiredFieldValidator ID="Requiredtxtccdt" runat="server" ControlToValidate="txtccdt"
                                                ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Custom"
                                                ValidChars="0123456789/" TargetControlID="txtccdt">
                                            </asp:FilteredTextBoxExtender>
                                        </div>
                                    </td>
                                </tr>
                                <%----------------%>
                                <tr>
                                    <td align="right">4.
                                        Sex <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="rdbgender" runat="server" Width="200px">
                                            <asp:ListItem Value="0">--SELECT ONE--</asp:ListItem>
                                            <asp:ListItem Value="1">Male</asp:ListItem>
                                            <asp:ListItem Value="2">Female</asp:ListItem>
                                            <asp:ListItem Value="3">Other</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="rdbgender" InitialValue="0" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <%----------------%>
                                <tr>
                                    <td align="right">5.
                                        Name of Father/Husband <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtfather" runat="server" Width="190px" MaxLength="48"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz " TargetControlID="txtfather">
                                        </asp:FilteredTextBoxExtender>
                                        <asp:RequiredFieldValidator ID="rvf" runat="server" ControlToValidate="txtfather"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <%----------------%>
                                <tr>
                                    <td align="right">6.
                                        Name of Mother <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtmother" runat="server" Width="190px" MaxLength="48"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz " TargetControlID="txtmother">
                                        </asp:FilteredTextBoxExtender>
                                        <asp:RequiredFieldValidator ID="rvmother" runat="server" ControlToValidate="txtmother"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <%--onchange="callc(); return false;"--%>
                                    <td align="right">7.
                                        Date of Birth:&nbsp; (dd/MM/yyyy) <strong style="color: red; font-weight: 200;">*</strong> :</td>
                                    <td align="left" colspan="2" style="position: relative;">
                                        <asp:TextBox ID="txtdob" runat="server" OnTextChanged="txtdob_TextChanged" AutoPostBack="true"
                                            Width="190px" MaxLength="10"  onkeydown="return false;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="textfilter1" runat="server" FilterType="Custom"
                                            ValidChars="0123456789/" TargetControlID="txtdob">
                                        </asp:FilteredTextBoxExtender>
                                        <br />
                                        <asp:CalendarExtender ID="CalendarExt1txtwfrom" OnClientShown="calendarShown" OnClientDateSelectionChanged="checkDate" runat="server" Format="dd/MM/yyyy"
                                            TargetControlID="txtdob" CssClass="test">
                                        </asp:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="rvdob" runat="server" ControlToValidate="txtdob"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>

                                    <td align="left"><strong style="color:royalblue"> * Date of Birth must be earlier than 1 january 2019</strong></td>
                                </tr>
                                <%----------------%>
                                <tr>
                                    <td align="right">8. Age as on 01.01.2019
                                    </td>
                                    <td align="left">
                                        <div style="border: thin solid #FF0000; width: 69%; height: 26px;">
                                            <asp:Label ID="lblAgeMesg" runat="server"></asp:Label>
                                            <asp:HiddenField ID="hf" runat="server" />
                                        </div>
                                    </td>
                                    <td align="left">&nbsp;</td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <%----------------%>
                                <tr>
                                    <td align="right">9. Resident of Bihar (Yes/No)
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlresidentyn" runat="server" Width="200px" Enabled="false">
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Value="N">No</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                    <td align="left">&nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" id="Td2" runat="server">9a. If yes, Please mention the Name of District <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left" id="Td3" runat="server">
                                        <asp:DropDownList ID="ddldistrict" runat="server" Width="200px" OnSelectedIndexChanged="ddldistrict_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator26" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddldistrict" InitialValue="--Select--" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>

                                </tr>
                                <tr>
                                    <td align="right" id="Td6" runat="server">9b. If yes Please mention the Name of Block <strong style="color: red; font-weight: 200;">*</strong> : 
                                    </td>
                                    <td align="left" id="Td7" runat="server">
                                        <asp:DropDownList ID="ddlblock" runat="server" Width="200px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddlblock" InitialValue="--Select--" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" id="c1" runat="server">9c. Please mention domicile certificate no. issued by BDO/SDO/DM/Other <span id="nine_c" runat="server" style="color: red">*</span><br />
                                    </td>
                                    <td align="left" id="c11" runat="server">
                                        <asp:TextBox ID="txtresidyn1" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxtresidyn1" runat="server" ControlToValidate="txtresidyn1"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtresidyn1">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td style="font-size: 7pt; text-align: left;" id="tdt1" runat="server">Issued Date<span id="nine_cdate" runat="server" style="color: red">*</span><br />
                                    </td>

                                    <td align="left" id="tdt2" style="position: relative;" runat="server">
                                        <asp:TextBox ID="txtdcdt" Style="width: 76%" runat="server" MaxLength="10" onkeydown="return false;"></asp:TextBox>
                                        <asp:CalendarExtender ID="CalendarExtender1" OnClientShown="calendarShown" runat="server" Format="MM/dd/yyyy" OnClientDateSelectionChanged="checkDate"
                                            TargetControlID="txtdcdt" CssClass="test">
                                        </asp:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="Requiredtxtdcdt" runat="server" ControlToValidate="txtdcdt"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Custom"
                                            ValidChars="0123456789/" TargetControlID="txtdcdt">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>


                                <tr>
                                    <td align="right" id="Td4" runat="server">10. Are you Handicapped (Yes/No)  <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left" id="Td5" runat="server">
                                        <asp:DropDownList ID="ddlhandicapped" OnSelectedIndexChanged="ddlhandicapped_SelectedIndexChanged" AutoPostBack="true" runat="server" Width="200px">
                                            <asp:ListItem Value="0" Selected="True">--Select--</asp:ListItem>
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Value="N">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddlhandicapped" InitialValue="0" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" id="Td8" runat="server">10 a. If yes (Please mention the certificate no.) <span id="ten_a" runat="server" style="color: red">*</span>
                                    </td>
                                    <td align="left" id="Td9" runat="server">
                                        <asp:TextBox ID="txthandicapped" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxthandicapped" runat="server" ControlToValidate="txthandicapped"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txthandicapped">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td style="font-size: 7pt; text-align: left;" id="td16" runat="server">Issued Date
                                <span id="ten_adate" runat="server" style="color: red">*</span>
                                    </td>
                                    <td align="left" id="td17" style="position: relative;" runat="server">
                                        <asp:TextBox ID="txthandicappedissuedate" Style="z-index: -1000" runat="server" Width="190px" MaxLength="10" onkeydown="return false;"></asp:TextBox>
                                        <asp:CalendarExtender ID="CalendarExtender3" OnClientShown="calendarShown" runat="server" Format="MM/dd/yyyy" OnClientDateSelectionChanged="checkDate"
                                            TargetControlID="txthandicappedissuedate" CssClass="test">
                                        </asp:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="Requiredtxthandicappedissuedate" runat="server" ControlToValidate="txthandicappedissuedate"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="Filteredtxthandicappedissuedate" runat="server" FilterType="Custom"
                                            ValidChars="0123456789/" TargetControlID="txthandicappedissuedate">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>

                                <tr>
                                    <td align="right" id="Td10" runat="server">11. Do you belong from Freedom Fighter Category? (Yes/No)  <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left" id="Td11" runat="server">
                                        <asp:DropDownList ID="ddlfreedomfighter" OnSelectedIndexChanged="ddlfreedomfighter_SelectedIndexChanged" AutoPostBack="true" runat="server" Width="200px">
                                            <asp:ListItem Value="0" Selected="True">--Select--</asp:ListItem>
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Value="N">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddlfreedomfighter" InitialValue="0" ValidationGroup="x"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" id="Td12" runat="server">11 a. If yes (Please mention the certificate no.)<span id="eleven_a" runat="server" style="color: red">*</span>
                                    </td>
                                    <td align="left" id="Td13" runat="server">
                                        <asp:TextBox ID="txtfreedomfighter" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxtfreedomfighter" runat="server" ControlToValidate="txtfreedomfighter"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtfreedomfighter">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td style="font-size: 7pt; text-align: left;" id="td18" runat="server">Issued Date<span id="eleven_adate" runat="server" style="color: red">*</span></td>

                                    <td align="left" id="td19" style="position: relative;" runat="server">
                                        <asp:TextBox ID="txtfreefighterissuedate" runat="server" Width="190px" MaxLength="10" onkeydown="return false;"></asp:TextBox>
                                        <asp:CalendarExtender ID="Calendartxtfreefighterissuedate" OnClientShown="calendarShown" runat="server" Format="MM/dd/yyyy" OnClientDateSelectionChanged="checkDate"
                                            TargetControlID="txtfreefighterissuedate" CssClass="test">
                                        </asp:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="Requiredtxtfreefighterissuedate" runat="server" ControlToValidate="txtfreefighterissuedate"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTexttxtfreefighterissuedate" runat="server" FilterType="Custom"
                                            ValidChars="0123456789/" TargetControlID="txtfreefighterissuedate">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">12.
                                        Proof of Identification <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlIndetification" runat="server" Width="200px">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Voter ID</asp:ListItem>
                                            <asp:ListItem Value="2">Adhar Card</asp:ListItem>
                                            <asp:ListItem Value="3">DL</asp:ListItem>
                                            <asp:ListItem Value="4">PAN</asp:ListItem>
                                            <asp:ListItem Value="5">Any Other Valid Id Card</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="ddlIndetification"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x" InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>

                                </tr>
                                <tr>
                                    <td align="right">12 a.  ID Proof No. (If applicable) <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtresidyn3" runat="server" Width="190px" MaxLength="20"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxtresidyn3" runat="server" ControlToValidate="txtresidyn3" ErrorMessage="Required" ForeColor="Red" SetFocusOnError="true"
                                            Display="Dynamic" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Custom"
                                            ValidChars="abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
                                            TargetControlID="txtresidyn3" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td align="left"></td>
                                    <br />
                                </tr>
                                <tr>
                                    <td align="right">13.
                                        Email ID</td>
                                    <td align="left">
                                        <asp:TextBox ID="txtemail" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="evtxtemail" runat="server" ControlToValidate="txtemail"
                                            ErrorMessage="Please enter correct email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                            ForeColor="Red"></asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left"></td>
                                </tr>
                                <tr>
                                    <td align="right">14.
                                        Mobile No <strong style="color: red; font-weight: 200;">*</strong> :</td>
                                    <td align="left">
                                        <asp:TextBox ID="txtmob" runat="server" Width="190px" MaxLength="10" onkeypress="return keyDownNumber()" Enabled="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvtxtmob" runat="server" ControlToValidate="txtmob"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="x"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers"
                                            TargetControlID="txtmob" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td align="left"></td>
                                </tr>
                                <tr align="right" style="text-align: right">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td align="right" style="text-align: right;">
                                        <asp:Button ID="btnPersonal" runat="server" CssClass="button purple" Text="Save & Next" CausesValidation="true" ValidationGroup="x" OnClick="btnPersonal_Click" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </ContentTemplate>
        </asp:UpdatePanel>
        <%------------------------------------------------------------------------------------------------------------%>
        <asp:UpdatePanel ID="upanel2" runat="server">
            <ContentTemplate>
                <tr id="addressrow" runat="server">
                    <td align="left" colspan="2">
                        <fieldset>
                            <legend>Address</legend>
                            <table style="width: 99%;">
                                <tr>
                                    <td colspan="2" align="center" style="border-right-style: solid; border-right-width: thin">
                                        <b>15(a). </b>Permanent Address <strong style="color: red; font-weight: 200;">*</strong> : <b style="float: right;">
                                            <asp:CheckBox ID="chkaddress" runat="server" onclick="copyValue(this)"
                                                ForeColor="Black" Text="Same Address" /></b>
                                    </td>
                                    <td colspan="2" align="center">
                                        <b>15(b). </b>Correspondence Address <strong style="color: red; font-weight: 200;">*</strong> :
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">Address:
                                    </td>
                                    <td align="left" style="border-right-style: solid; border-right-width: thin">
                                        <asp:TextBox ID="txtpadd" runat="server" Width="200px" TextMode="MultiLine" MaxLength="490"></asp:TextBox><asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtpadd" ErrorMessage="Required"
                                            ForeColor="Red" ValidationGroup="y"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="right">Address:
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtp1add" runat="server" Width="200px" TextMode="MultiLine" MaxLength="490"></asp:TextBox>
                                           <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtp1add" ErrorMessage="Required"
                                            ForeColor="Red" ValidationGroup="y"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="trPAState" runat="server">
                                    <td align="right">State:
                                    </td>
                                    <td align="left" style="border-right-style: solid; border-right-width: thin">
                                        <asp:DropDownList ID="ddlpstate" runat="server" Width="200px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="ddlpstate"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="y" InitialValue="0"
                                            SetFocusOnError="true"></asp:RequiredFieldValidator>
                                        <br />
                                        <asp:TextBox ID="txtpotherstate" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtpotherstate">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td align="right" style="display:none">State:
                                    </td>
                                    <td style="display:none">
                                        <asp:DropDownList ID="ddlrstate" runat="server" Width="200px">
                                        </asp:DropDownList>
                                        <br />
                                        <asp:TextBox ID="txtrotherstate" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtrotherstate">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr id="trPADistrict" runat="server">
                                    <td align="right">District Name :
                                    </td>
                                    <td align="left" style="border-right-style: solid; border-right-width: thin">
                                        <asp:DropDownList ID="ddlpdis" runat="server" Width="200px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="ddlpdis"
                                            ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="y" ForeColor="Red"
                                            InitialValue="0"></asp:RequiredFieldValidator>
                                        <br />
                                        <asp:TextBox ID="txtpotherdist" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtpotherdist">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td align="right" style="display:none">District Name :
                                    </td>
                                    <td align="left" style="display:none">
                                        <asp:DropDownList ID="ddlrdis" runat="server" Width="200px">
                                        </asp:DropDownList>
                                        <br />
                                        <asp:TextBox ID="txtrotherdist" runat="server" Width="190px" MaxLength="45"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtendertxtrotherdist" runat="server" FilterType="Custom"
                                            ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtrotherdist">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">Pin Code:
                                    </td>
                                    <td align="left" style="border-right-style: solid; border-right-width: thin">
                                        <asp:TextBox ID="txtppin" runat="server" Width="190px" MaxLength="6" onkeypress="return keyDownNumber()"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtppin"
                                            ErrorMessage="Required" ForeColor="Red" ValidationGroup="y" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                                            TargetControlID="txtppin" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                    <td align="right" style="display:none">PinCode:
                                    </td>
                                    <td align="left" style="display:none">
                                        <asp:TextBox ID="txtp1pin" runat="server" Width="190px" MaxLength="6" onkeypress="return keyDownNumber()"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers"
                                            TargetControlID="txtp1pin" Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr align="right" style="text-align: right">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td align="right" style="text-align: right;">
                                        <asp:Button ID="btnEditPersonalDetails" runat="server" CssClass="button purple" Text="Back" OnClick="btnEditPersonalDetails_Click" />
                                        <asp:Button ID="addressbtn" runat="server" CssClass="button purple" OnClick="addressbtn_Click" Text="Save & Next" CausesValidation="true" ValidationGroup="y" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </ContentTemplate>
        </asp:UpdatePanel>
        <%--//--------------------------------------------------------------------------------------%>
        <asp:UpdatePanel ID="upanle3" runat="server">
            <ContentTemplate>
                <tr id="edurow" runat="server">
                    <td align="left" colspan="2">
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="0">
                            <ProgressTemplate>
                                <div id="blur">
                                    <div id="progress">
                                        Please wait...
                                    </div>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <%--<asp:UpdatePanel ID="upedu" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>--%>
                        <fieldset>
                            <legend>16.Details of Academic(<b>from matriculation to professional qualification</b>)</legend>

                            <asp:GridView ID="gvdequal" runat="server" AutoGenerateColumns="false" Style="border: 1px solid gray; width: 100%;" CssClass="mGrid">
                                <Columns>

                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="11" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                        <HeaderTemplate>
                                            Qualification
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="lblQualificationID" Value='<%# Eval("QualificationID") %>' runat="server" />
                                            <asp:Label ID="lblQualificationName" runat="server" Text='<%# Eval("QualificationName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="11" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                        <HeaderTemplate>
                                            Board/Univer/Institute <strong style="color: red; font-weight: 200;">*</strong>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtedu" runat="server" Width="80%" MaxLength="180"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="txtedu"
                                                ErrorMessage="*" ForeColor="Red" Font-Size="X-Small" ValidationGroup="z" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtendertxtedu" runat="server" FilterType="Custom"
                                                ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtedu">
                                            </asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="11" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                        <HeaderTemplate>
                                            Specialization/Subject <strong style="color: red; font-weight: 200;">*</strong>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtbord" runat="server" Width="80%" MaxLength="47"></asp:TextBox><asp:RequiredFieldValidator
                                                ID="evtxtbord" runat="server" ControlToValidate="txtbord" ErrorMessage="*" SetFocusOnError="True"
                                                ValidationGroup="z" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtendertxtbord" runat="server" FilterType="Custom"
                                                ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789,() " TargetControlID="txtbord">
                                            </asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="11" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                        <HeaderTemplate>
                                            Passing Year <strong style="color: red; font-weight: 200;">*</strong>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:TextBox ID="txteduyear" MaxLength="4" runat="server" Width="80%" onkeypress="return keyDownNumber()"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValiyear" runat="server" ControlToValidate="txteduyear"
                                                ErrorMessage="*" SetFocusOnError="True" ValidationGroup="z" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                                TargetControlID="txteduyear">
                                            </asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="11" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderWidth="1" HeaderStyle-BorderColor="Black" ItemStyle-BorderWidth="1" ItemStyle-BorderColor="Black">
                                        <HeaderTemplate>
                                            <b>%</b><strong style="color: red; font-weight: 200;">*</strong>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtprecent" runat="server" MaxLength="5"  onkeyup="checkDec(this);"
                                                Width="80%"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="Requiredtxtprecent" runat="server" ControlToValidate="txtprecent"
                                                ErrorMessage="*" SetFocusOnError="True" ValidationGroup="z" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Custom"
                                                ValidChars="0123456789."
                                                TargetControlID="txtprecent" Enabled="True">
                                            </asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <%-------------------------------------------------%>
                                </Columns>
                            </asp:GridView>
                            <table style="width: 100%">
                                <tr>
                                    <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;</td>
                                    <td>                                        
                                        <asp:Button ID="btnEditAddress" runat="server" CssClass="button purple" Text="Back" OnClick="btnEditAddress_Click" />
                                        <asp:Button ID="qualificationbtn" runat="server" Text="Save & Next" OnClick="qualificationbtn_Click" Font-Bold="true" ValidationGroup="z"
                                            CssClass="button purple" /></td>
                                </tr>
                            </table>
                        </fieldset>

                        <%--  </ContentTemplate>
                </asp:UpdatePanel>--%>
                    </td>

                </tr>
            </ContentTemplate>
        </asp:UpdatePanel>
        <%---------------------------------------------------------------------------------------------------%>
        <asp:UpdatePanel ID="upanel3" runat="server">
            <ContentTemplate>
                <tr id="workrow" runat="server">
                    <td align="left" colspan="2">
                        <fieldset>
                            <legend>17.Details of Work Experience </legend>
                            <table style="width: 98%;">
                                <tr>
                                    <td align="right" id="Td14" runat="server"><b>Working with ICDS ( Experience >1 year) <strong style="color: red; font-weight: 200;">*</strong> :</b>
                                        <asp:DropDownList ID="ddlexpwithICDS" runat="server" Width="200px">
                                            <asp:ListItem Value="0" Selected="True">--Select--</asp:ListItem>
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Value="N">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredddlexpwithICDS" runat="server" ForeColor="Red"
                                            ErrorMessage="Required" ControlToValidate="ddlexpwithICDS" InitialValue="0" ValidationGroup="z1"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" id="Td15" runat="server">&nbsp;
                                    </td>

                                </tr>
                                <tr>
                                    <td>
                                        <img src="images/arrow.gif" alt="Right arrow" width="25px" height="25px" />
                                        <asp:HiddenField ID="lblExperienceID" runat="server" />
                                        <strong style="font-size: large"><asp:Label ID="lblExperienceName" runat="server"></asp:Label></strong>
                                    </td>
                                </tr>
                                <tr>
                                    <asp:UpdatePanel ID="upwork" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="gveWork" runat="server" AutoGenerateColumns="False" ShowFooter="True"
                                                Width="100%">
                                                <Columns>
                                                    <asp:BoundField DataField="RowNumber" HeaderText="Sl. No." />
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Name of Employer
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtwemp" runat="server" Width="95%" MaxLength="140"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="Requidtxtemp" runat="server" ControlToValidate="txtwemp" ErrorMessage="*"
                                                                ForeColor="Red" SetFocusOnError="True" ValidationGroup="z1"></asp:RequiredFieldValidator>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtendertxtwemp" runat="server" FilterType="Custom"
                                                                ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtwemp">
                                                            </asp:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Designation
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtwDesig" runat="server" Width="95%" MaxLength="47"></asp:TextBox><asp:RequiredFieldValidator
                                                                ID="rvtxtDesig" runat="server" ControlToValidate="txtwDesig" ErrorMessage="*"
                                                                ForeColor="Red" SetFocusOnError="True" ValidationGroup="z1"></asp:RequiredFieldValidator>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtendertxtwDesig" runat="server" FilterType="Custom"
                                                                ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtwDesig">
                                                            </asp:FilteredTextBoxExtender>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:TemplateField>
                                                <HeaderTemplate>
                                                    Area of work experience
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtworkexp" runat="server" Width="95%" MaxLength="140"></asp:TextBox><asp:RequiredFieldValidator
                                                        ID="Reexperiencetxtworkexp" runat="server" ControlToValidate="txtworkexp" ErrorMessage="*"
                                                        ForeColor="Red" SetFocusOnError="True" ValidationGroup="z1"></asp:RequiredFieldValidator>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtendertxtworkexp" runat="server" FilterType="Custom"
                                                        ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " TargetControlID="txtworkexp">
                                                    </asp:FilteredTextBoxExtender>

                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            From(MM/DD/YYYY)
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div style="position: relative;">
                                                                <asp:TextBox ID="txtwfrom" OnTextChanged="txtwfrom_TextChanged" AutoPostBack="true" runat="server" MaxLength="10" onkeydown="return false;" Width="95%"></asp:TextBox>
                                                                <asp:RequiredFieldValidator
                                                                    ID="Requtxtfrom" runat="server" ControlToValidate="txtwfrom" ErrorMessage="*"
                                                                    ForeColor="Red" SetFocusOnError="True" ValidationGroup="z1"></asp:RequiredFieldValidator>
                                                                <asp:CalendarExtender ID="CalendarExt1txtwfrom" OnClientDateSelectionChanged="checkDate" OnClientShown="calendarShown" runat="server" Format="MM/dd/yyyy"
                                                                    TargetControlID="txtwfrom" CssClass="test">
                                                                </asp:CalendarExtender>
                                                                <asp:FilteredTextBoxExtender ID="textfilterw1" runat="server" FilterType="Custom"
                                                                    ValidChars="0123456789/" TargetControlID="txtwfrom">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            To(MM/DD/YYYY)
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div style="position: relative;">
                                                                <asp:TextBox ID="txtwto" runat="server" onkeydown="return false;" MaxLength="10" Width="95%"
                                                                    OnTextChanged="txtwto_TextChanged" AutoPostBack="true"></asp:TextBox><asp:RequiredFieldValidator
                                                                        ID="RequTo" runat="server" ControlToValidate="txtwto" ErrorMessage="*" ForeColor="Red"
                                                                        SetFocusOnError="True" ValidationGroup="z1"></asp:RequiredFieldValidator>
                                                                <asp:CalendarExtender ID="CalendarExt1txtwto"  OnClientDateSelectionChanged="checkDate" OnClientShown="calendarShown" runat="server" Format="MM/dd/yyyy"
                                                                    TargetControlID="txtwto" CssClass="test">
                                                                </asp:CalendarExtender>
                                                                <asp:FilteredTextBoxExtender ID="textfilterw2" runat="server" FilterType="Custom"
                                                                    ValidChars="0123456789/" TargetControlID="txtwto">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Total experience in month
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtwtotalexp" runat="server" Width="95%" MaxLength="7" ReadOnly="true"></asp:TextBox><asp:RequiredFieldValidator
                                                                ID="Reqtxttotalexp" runat="server" ControlToValidate="txtwtotalexp" ErrorMessage="*"
                                                                ForeColor="Red" SetFocusOnError="True" ValidationGroup="z1"></asp:RequiredFieldValidator>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtendertxtwtotalexp" runat="server" FilterType="Custom"
                                                                ValidChars="0123456789 " TargetControlID="txtwtotalexp">
                                                            </asp:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td colspan="2">Total Months :
                                                                    <asp:Label ID="lblwtotalmonth" runat="server"></asp:Label></td>

                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Button ID="btnAddGVwork" runat="server" CssClass="button grey" Font-Bold="true"
                                                                           OnClick="btnAddGVwork_Click" Text="Add New" /></td>
                                                                    <td>
                                                                        <asp:Button ID="btnRemGVwork" runat="server" CssClass="button grey" Font-Bold="true"
                                                                            OnClick="btnRemGVwork_Click" Text="Remove" /></td>
                                                                </tr>
                                                            </table>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <%-- --------------------------------------------------------------------------------------------------------------------------------------------------------%>
                                    <table style="width: 100%">
                                        <tr>
                                            <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;</td>
                                            <td> <asp:Label id="lblnoteligible" style="color:green" runat="server"></asp:Label>                                               
                                                <asp:Button ID="btnEditQualification" OnClick="btnEditQualification_Click" runat="server" Text="Back" Font-Bold="true" 
                                                    CssClass="button purple" />
                                                <asp:Button ID="btnworkexp" OnClick="btnworkexp_Click" runat="server" Text="Save & Next" Font-Bold="true" ValidationGroup="z1"
                                                    CssClass="button purple" /></td>
                                        </tr>
                                    </table>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </ContentTemplate>
        </asp:UpdatePanel>
        <%---------------------------------------------------------------------------------------------------%>
        <asp:UpdatePanel ID="upanel4" runat="server">
            <ContentTemplate>
                <tr id="langrow" runat="server">
                    <td align="left" colspan="2">
                        <fieldset>
                            <legend>Languages Known</legend>
                            <table style="width: 98%;">
                                <tr>
                                    <td>[For&nbsp; each language indicate proficiency: good, fair, or poor in speaking ,
                                                reading, and writing]
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;&nbsp;
                                                <table width="99%">
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                        <td>
                                                            <b>Reading</b>
                                                        </td>
                                                        <td>
                                                            <b>Writing</b>
                                                        </td>
                                                        <td>
                                                            <b>Speaking</b>
                                                        </td>
                                                        <td id="tdTyping" runat="server">
                                                            <b>Typing</b>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <b>English <strong style="color: red; font-weight: 200;">*</strong> :</b>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddler" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator20" runat="server" ControlToValidate="ddler"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlew" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlew"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddles" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ControlToValidate="ddles"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td id="tdTypingEN" runat="server">
                                                            <asp:DropDownList ID="ddltypingEN" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="ddltypingEN"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <b>Hindi <strong style="color: red; font-weight: 200;">*</strong> :</b>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlhr" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator23" runat="server" ControlToValidate="ddlhr"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlhw" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator21" runat="server" ControlToValidate="ddlhw"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlhs" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator22" runat="server" ControlToValidate="ddlhs"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td id="tdTypingHN" runat="server">
                                                            <asp:DropDownList ID="ddltypingHN" runat="server">
                                                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                <asp:ListItem Value="2">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="ddltypingHN"
                                                                ErrorMessage="Required" ForeColor="Red" InitialValue="0" SetFocusOnError="True"
                                                                ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Good Computer Knowledge/Skill </b><strong style="color: red; font-weight: 200;">*</strong> :</td>
                                                        <td>
                                                            <asp:DropDownList ID="ddllangComp" OnSelectedIndexChanged="ddllangComp_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                                                <asp:ListItem Value="0" Selected="True">Select One</asp:ListItem>
                                                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                                <asp:ListItem Value="N">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredddllangComp" runat="server" ForeColor="Red"
                                                                ErrorMessage="Required" ControlToValidate="ddllangComp" InitialValue="0" ValidationGroup="z2"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td colspan="2">
                                                            <asp:Label ID="lbllangcompmsg" runat="server"><span style="color:green">Please bring relevant certificate at the time of interview</span></asp:Label>
                                                        </td>

                                                    </tr>
                                                    <%------------------------------------%>

                                                    <tr align="right" style="text-align: right">
                                                        <td></td>
                                                        <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;</td>
                                                        <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;</td>
                                                        <td></td>
                                                        <td></td>
                                                        <td align="right" style="text-align: right;">
                                                            <asp:Button ID="btnEditExperience" OnClick="btnEditExperience_Click" runat="server" Text="Back" Font-Bold="true" 
                                                    CssClass="button purple" />
                                                            <asp:Button ID="btnlang" OnClick="btnlang_Click" runat="server" CssClass="button purple" Text="Save & Next" CausesValidation="true" ValidationGroup="z2" />
                                                        </td>
                                                    </tr>
                                                </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </ContentTemplate>
        </asp:UpdatePanel>
        <%---------------------------------------------------------------------------------------------------%>
        <tr id="declaretionrow" runat="server">
            <td align="left">
                <fieldset>
                    <legend>18. Declaration</legend>
                    <table style="width: 98%;">
                        <tr>
                            <td align="justify">
                                <asp:CheckBox ID="chkagree" runat="server" Text="I Agree"  />
                                <strong style="color: red; font-weight: 200;">*</strong> :
                            </td>
                        </tr>
                        <tr>
                            <td align="justify" style="text-align: justify; font-size: 14px">I hereby declare that all the above information submitted is correct. I undertake
                                        to submit a self attested copy of relevant documents along with originals, in
                                        supports of all the information provided above at the time of interview/counselling, if shortlisted. I
                                        understand that in the event of any information being found suppressed/false or
                                        incorrect or any ineligibility being detected before or after joining, my candidature/appointment
                                        is liable to be cancelled and legal action may be taken against me.
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 25%; text-align: right;">Photo <strong style="color: red; font-weight: 200;">*</strong> :</td>
                                        <td style="width: 25%">
                                            <div style="margin-bottom: 1px; width: 100%">
                                                <div style="float: left; width: 50%">
                                                    <img id="output" alt="Please Upload Recent Color Pasport Size Photo"
                                                        style="height: 100px; width: 117px" src="../images/UploadPhoto.JPG" />
                                                </div>
                                                <div style="float: left; width: 40%">
                                                    <asp:Image ID="Image7" runat="server" Height="100px" ImageUrl="images/U1.png"
                                                        Width="100px" />
                                                </div>
                                            </div>
                                            <asp:FileUpload ID="fuPhoto" runat="server" onchange="loadFile(event)"
                                                Width="80%" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ForeColor="Red"
                                                ControlToValidate="fuPhoto" ErrorMessage="*" ValidationGroup="z3"></asp:RequiredFieldValidator>
                                        </td>
                                        <td style="width: 25%; text-align: -webkit-right;">Signature <strong style="color: red; font-weight: 200;">*</strong> :</td>
                                        <td style="width: 25%">
                                            <div style="width: 100%">
                                                <div style="float: left; width: 50%;">
                                                    <img id="Img1" alt="Scan Copy Of the Candidate Signature in Running HandWriting" style="height: 100px; width: 117px" src="../images/Signature.jpg" />
                                                </div>
                                                <div style="float: right; width: 40%;">
                                                    <asp:Image ID="Image6" runat="server" Height="100px"
                                                        ImageUrl="images/U2.png" Width="100px" />
                                                </div>
                                                <div>
                                                    <asp:FileUpload ID="fuSign" runat="server" onchange="loadFile1(event)" Width="80%" />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ForeColor="Red"
                                                        ControlToValidate="fuSign" ErrorMessage="*" ValidationGroup="z3"></asp:RequiredFieldValidator>
                                                </div>
                                                <asp:Button
                                                    ID="btnUpdateSign" runat="server" OnClick="btnUpdateSign_Click" Text="Upload Sign"
                                                    Visible="False" /><asp:Label ID="lblMsgSign" runat="server" BackColor="YellowGreen"></asp:Label>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <%---------------------------------------------------------------------------------------------------%>
        <tr id="captcharow" runat="server">
            <td style="text-align: center;">
                <asp:UpdatePanel ID="UP1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td style="width: 30%"></td>
                                <td style="width: 30%" valign="middle">
                                    <div style="height: 50px; width: 100%; background-image: url('images/bgcaptcha.png'); font-size: xx-large; border: 1px solid #999; text-align: center;"
                                        id="tdcaptcha" runat="server">
                                    </div>
                                </td>
                                <td>
                                    <asp:ImageButton ID="btnRefresh" runat="server"
                                        OnClick="btnRefresh_Click" ImageUrl="../images/refresh.png" Width="50" />
                                    <asp:Button ID="btncancel" runat="server" CssClass="button blue" Text="Cancel" OnClick="btncancel_Click"
                                        Visible="false" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 30%; text-align: -webkit-right;">Please Enter the Captcha <strong style="color: red; font-weight: 200;">*</strong> :                                
                                </td>
                                <td style="width: 30%">
                                    <asp:TextBox ID="txtcap" runat="server"
                                        Style="width: 100%; text-align: -webkit-center;" TextMode="MultiLine"></asp:TextBox>
                                </td>
                                <td></td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <asp:Panel ID="Panel2" runat="server" SkinID="">
        <table width="99%" runat="server" id="Table1">
            <tr id="Tr1" runat="server">
                <td id="Td1" runat="server">
                    <table width="98%">
                        <tr>
                            <td valign="top"></td>
                        </tr>
                        <tr>
                            <td align="right" style="text-align: right;">
                                <asp:Button ID="btnapp" runat="server" Text="Apply" CssClass="button purple" OnClick="btnapp_Click"
                                    Visible="False" />
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="text-align: center;">
                                <asp:Label ID="lblmsg" runat="server" CssClass="error display" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                        <tr id="divfinalSubmit" runat="server">
                            <td align="right" style="text-align: center;">
                                <asp:Button ID="btnEditLanguage" OnClick="btnEditLanguage_Click" runat="server" Text="Back" Font-Bold="true" 
                                                    CssClass="button purple" />
                                <asp:Button ID="btnsubmit" runat="server" CssClass="button purple" OnClick="btnsubmit_Click" Text="Submit" OnClientClick="Confirm()" CausesValidation="true" ValidationGroup="z3" />
                            </td>
                        </tr>
                        </table>
                    </td>
            </tr>
        </table>
    </asp:Panel>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
