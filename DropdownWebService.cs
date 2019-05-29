using System;
using System.Collections;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.Specialized;
using AjaxControlToolkit;
using System.Configuration;
using System.Data;
using System.Text;

/// <summary>
/// Summary description for DropdownWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService()]
public class DropdownWebService : System.Web.Services.WebService
{   
    [WebMethod]
    public CascadingDropDownNameValue[] BindPostdropdown(string knownCategoryValues, string category)
    {
        SqlConnection concountry = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString"].ConnectionString);
        concountry.Open();
        SqlCommand cmdcountry = new SqlCommand("select ApplyTypeID, ApplyType from ApplyTypeMaster where status='A' order by ApplyTypeID", concountry);
        SqlDataAdapter dacountry = new SqlDataAdapter(cmdcountry);
        cmdcountry.ExecuteNonQuery();
        DataSet dscountry = new DataSet();
        dacountry.Fill(dscountry);
        concountry.Close();
        List<CascadingDropDownNameValue> countrydetails = new List<CascadingDropDownNameValue>();
        foreach (DataRow dtrow in dscountry.Tables[0].Rows)
        {
            string ApplyTypeID = dtrow["ApplyTypeID"].ToString();
            string ApplyType = dtrow["ApplyType"].ToString();
            countrydetails.Add(new CascadingDropDownNameValue(ApplyTypeID +". " +ApplyType, ApplyTypeID));
        }
        return countrydetails.ToArray();
    }
     [WebMethod]
    public CascadingDropDownNameValue[] BindPostDistrict(string knownCategoryValues, string category)
    {
       
        StringDictionary countrydetails = AjaxControlToolkit.CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        List<CascadingDropDownNameValue> statedetails = new List<CascadingDropDownNameValue>();
        int ApplyTypeID = Convert.ToInt32(countrydetails["Post"]);
        if (ApplyTypeID == 9 || ApplyTypeID == 10)
        {
            /*SqlConnection constate = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString"].ConnectionString);
            constate.Open();
            SqlCommand cmdstate = new SqlCommand("Select DistrictID,DistrictName from DistrictMaster where status='A' and ApplyTypeID=" + ApplyTypeID + " or ApplyType=" + ApplyTypeID + " order by DistrictName asc", constate);
            // cmdstate.Parameters.AddWithValue("@CountryID", CountryID);
            cmdstate.ExecuteNonQuery();
            SqlDataAdapter dastate = new SqlDataAdapter(cmdstate);
            DataSet dsstate = new DataSet();
            dastate.Fill(dsstate);
            constate.Close();

            foreach (DataRow dtstaterow in dsstate.Tables[0].Rows)
            {
                string DistrictID = dtstaterow["DistrictID"].ToString();
                string DistrictName = dtstaterow["DistrictName"].ToString();
                statedetails.Add(new CascadingDropDownNameValue(DistrictName, DistrictID));
            }*/
            statedetails.Add(new CascadingDropDownNameValue("District Level", "1"));
        }
        else
        {
            statedetails.Add(new CascadingDropDownNameValue("State Level", "1"));
        }
        return statedetails.ToArray();
    }
   [WebMethod]
    public CascadingDropDownNameValue[] BindCountrydropdown(string knownCategoryValues, string category)
    {
        StringDictionary distdetails = AjaxControlToolkit.CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        int ApplyTypeID = Convert.ToInt32(distdetails["Post"]);
        if (ApplyTypeID == 9 || ApplyTypeID == 10)
        {
        }
        SqlConnection concountry = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString"].ConnectionString);
        concountry.Open();
        SqlCommand cmdcountry = new SqlCommand("Select DistrictID,DistrictName from DistrictMaster where status='A' and ApplyTypeID=" + ApplyTypeID + " or ApplyType=" + ApplyTypeID + " order by DistrictName asc", concountry);
        SqlDataAdapter dacountry = new SqlDataAdapter(cmdcountry);
        cmdcountry.ExecuteNonQuery();
        DataSet dscountry = new DataSet();
        dacountry.Fill(dscountry);
        concountry.Close();
        List<CascadingDropDownNameValue> countrydetails = new List<CascadingDropDownNameValue>();
        foreach(DataRow dtrow in dscountry.Tables[0].Rows)
        {
            string DistrictID = dtrow["DistrictID"].ToString();
            string DistrictName = dtrow["DistrictName"].ToString();
            countrydetails.Add(new CascadingDropDownNameValue(DistrictName, DistrictID));
        }
        return countrydetails.ToArray();
    }
   [WebMethod(EnableSession = true)]
   public CascadingDropDownNameValue[] BindStatedropdown(string knownCategoryValues, string category)
   {
       int dis1;
       StringDictionary countrydetails = AjaxControlToolkit.CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);       
       dis1 = Convert.ToInt32(countrydetails["Country"]);
       Session["dis1"] = dis1;
       SqlConnection constate = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString"].ConnectionString);
       constate.Open();
       SqlCommand cmdstate = new SqlCommand("Select DistrictID,DistrictName from DistrictMaster where status='A' and DistrictID !='" + dis1 + "' order by DistrictName asc", constate);
      // cmdstate.Parameters.AddWithValue("@CountryID", CountryID);
       cmdstate.ExecuteNonQuery();
       SqlDataAdapter dastate = new SqlDataAdapter(cmdstate);
       DataSet dsstate = new DataSet();
       dastate.Fill(dsstate);
       constate.Close();
       List<CascadingDropDownNameValue> statedetails = new List<CascadingDropDownNameValue>();
       foreach (DataRow dtstaterow in dsstate.Tables[0].Rows)
       {
           string DistrictID1 = dtstaterow["DistrictID"].ToString();
           string DistrictName = dtstaterow["DistrictName"].ToString();
           statedetails.Add(new CascadingDropDownNameValue(DistrictName,DistrictID1 ));
       }
       return statedetails.ToArray();
   }
   [WebMethod(EnableSession = true)]
   public CascadingDropDownNameValue[] BindRegiondropdown(string knownCategoryValues, string category)
   {
       int dis2;
       StringDictionary statedetails = AjaxControlToolkit.CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
       dis2 = Convert.ToInt32(statedetails["State"]);
       SqlConnection conregion = new SqlConnection(ConfigurationManager.ConnectionStrings["iConnectionString"].ConnectionString);
       conregion.Open();
       SqlCommand cmdregion = new SqlCommand("Select DistrictID,DistrictName from DistrictMaster where status='A' and DistrictID !='" + dis2 + "' and DistrictID !='" + Session["dis1"] + "' order by DistrictName asc", conregion);
      // cmdregion.Parameters.AddWithValue("@StateID", dis2);
       cmdregion.ExecuteNonQuery();
       SqlDataAdapter daregion = new SqlDataAdapter(cmdregion);
       DataSet dsregion = new DataSet();
       daregion.Fill(dsregion);
       conregion.Close();
       List<CascadingDropDownNameValue> regiondetails = new List<CascadingDropDownNameValue>();
       foreach (DataRow dtregionrow in dsregion.Tables[0].Rows)
       {
           string regionID = dtregionrow["DistrictID"].ToString();
           string regionname = dtregionrow["DistrictName"].ToString();
           regiondetails.Add(new CascadingDropDownNameValue(regionname,regionID));

       }
       return regiondetails.ToArray();
   }
    [WebMethod]
   public string FillCapctha()
   {
       try
       {
           Random random = new Random();
           string combination = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
           StringBuilder captcha = new StringBuilder();
           for (int i = 0; i < 6; i++)
               captcha.Append(combination[random.Next(combination.Length)]);
           //tdcaptcha.InnerText = captcha.ToString();
           //DateTime.Now.Ticks.ToString();
           return captcha.ToString();
       }
       catch
       {

           throw;
       }
   }
}

