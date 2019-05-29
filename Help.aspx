<%@ Page Title="" Language="C#" MasterPageFile="~/CareersMasterPage.master"
    AutoEventWireup="true" CodeFile="Help.aspx.cs" Inherits="Careers_Help" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .style1
        {
            text-align: left;
        }
        .style2
        {
            height: 1px;
            clear: both;
            overflow: hidden;
        }
        .style3
        {
            height: 1px;
            overflow: hidden;
            margin-left: 0px;
            margin-right: 0px;
            margin-top: 3px;
            margin-bottom: 4px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table width="100%">
        <tr>
            <td colspan="2" class="tdbg">
                <font color="#CC3300">Help Center</font>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center" style="text-align: center; font-size: 20px;">
                <b>Any techinical assistance (Application related) contact on </b>
            </td>
        </tr>
        <tr>
            <td align="right" style="text-align: right;">
                <b>Contact No. :</b>
            </td>
            <td align="left">
                0612-22332233<br />
            </td>
        </tr>
        <tr>
            <td style="text-align: right;">
                <b>Email ID : </b>
            </td>
            <td>
                help@com
            </td>
        </tr>
        <tr>
            <td style="text-align: right;">
                <b>Time :</b>
            </td>
            <td>
                <div class="style1">
                    <div class="msg Nth">
                        10:30 pm to 06:00 pm</div>
                </div>
                <div class="style3">
                </div>
            </td>
        </tr>
        </table>
</asp:Content>
