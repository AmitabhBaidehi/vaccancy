using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


    public class clsReportFilter
    {
        public string GetWhere(string tabname, string colName, string ddlvalue, string str)
        {
            if (ddlvalue == "0")
            {
                return String.Empty;
            }
            else
            {
                //if (str == String.Empty)
                //{
                //    str = " where " + "" + tabname + "" + "." + " " + colName + "=" + ddlvalue + "";
                //}
                //else
                //{
                    str = " and  " + "" + tabname + "" + "." + " " + colName + "  = " + ddlvalue + "";
                //}
                return str;
            }
        }
        public string GET(string tabname, string colName, string ddlvalue, string str)
        {
            if (ddlvalue == "0")
            {
                return String.Empty;
            }
            else
            {
                if (str == String.Empty)
                {
                    str = " where " + "" + tabname + "" + "." + " " + colName + "=" + ddlvalue + "";
                }
                else
                {
                    str = " and  " + "" + tabname + "" + "." + " " + colName + "  = " + ddlvalue + "";
                }
                return str;
            }
        }
    }

