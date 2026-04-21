using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Security;
using System.Text;
using System.IO;
using System.Web.UI.WebControls;
using System.Data.SqlClient;


/// <summary>
/// Summary description for main
/// </summary>
public class Common : Connection
{
    public static string _strRetMsg = string.Empty;
    public static string _strCodeSlno = string.Empty;
    public string strRetMsg = "";
    public string SMPCODE = "";
    public Common()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public void check_year_folder(string schoolid, int yyyy_sys, int mm_sys)
    {
        string folderauction = "../gall_content/" + schoolid + "";
        DirectoryInfo myDirectoryInfomain = new DirectoryInfo(HttpContext.Current.Server.MapPath(folderauction));
        if (myDirectoryInfomain.Exists)
        {
            string folder = "../gall_content/" + yyyy_sys + "";
            DirectoryInfo myDirectoryInfo = new DirectoryInfo(HttpContext.Current.Server.MapPath(folder));
            if (myDirectoryInfo.Exists)
            {
                string folder1 = "../gall_content/" + yyyy_sys + "/" + mm_sys + "";
                DirectoryInfo myDirectoryInfo1 = new DirectoryInfo(HttpContext.Current.Server.MapPath(folder1));
                if (myDirectoryInfo1.Exists)
                {

                }
                else
                {
                    myDirectoryInfo1.Create();
                }
            }
            else
            {
                myDirectoryInfo.Create();
                string folder2 = "../gall_content/" + yyyy_sys + "/" + mm_sys + "";
                DirectoryInfo myDirectoryInfo2 = new DirectoryInfo(HttpContext.Current.Server.MapPath(folder2));
                myDirectoryInfo2.Create();
            }
        }
        else
        {
            myDirectoryInfomain.Create();
            string folder3 = "../gall_content/" + schoolid + "/" + yyyy_sys + "/" + mm_sys + "";
            DirectoryInfo myDirectoryInfo3 = new DirectoryInfo(HttpContext.Current.Server.MapPath(folder3));
            myDirectoryInfo3.Create();
        }
    }
    public string GenComSlno(string strpProcType, string schoolid) // returns generated code in string format
    {
        new DataCon();
        OleDbDataAdapter adp = new OleDbDataAdapter();
        DataSet dsData = new DataSet();

        if (DataCon.con.State == ConnectionState.Closed)
        {
            DataCon.con.Open();
        }
        DataCon.cmd.CommandType = CommandType.Text;
        if (schoolid != "")
        {
            DataCon.cmd.CommandText = " SELECT * FROM IDCOUNTER WHERE CHRPROCESS = '" + strpProcType.ToUpper() + "' AND SCHOOLID='" + schoolid + "' ";
        }
        else
        {
            DataCon.cmd.CommandText = " SELECT * FROM TABCOMSLNOGEN WHERE CHRPROCESS = '" + strpProcType.ToUpper() + "' ";
        }

        dsData.Clear();
        dsData.Reset();
        DataCon.da.Fill(dsData, "DSSLNO");

        if (dsData.Tables[0].Rows.Count <= 0)
        {
            _strRetMsg = " 4001: Error during generating process id. ";
            return "";
        }
        int intLastCounter; // last counter generated
        int intNewCounter; // new generated counter to be used
        int intCounterLen;
        string strCounterMidString = string.Empty; // stores how many zeros to be added
        string strPrefix = string.Empty; // stores prifix to be added in code
        intLastCounter = int.Parse(dsData.Tables["DSSLNO"].Rows[0]["INTCOUNTER"].ToString());
        intCounterLen = int.Parse(dsData.Tables["DSSLNO"].Rows[0]["INTCOUNTERLEN"].ToString());
        strPrefix = dsData.Tables["DSSLNO"].Rows[0]["CHRPREFIX"].ToString();
        intNewCounter = intLastCounter + 1; // adding one in last counter saved
        int intCodeCounterLoop = intCounterLen - intNewCounter.ToString().Length; // calculated loop to be run

        for (int Cnt = 0; Cnt < intCodeCounterLoop; Cnt++)
        {
            strCounterMidString = strCounterMidString + "0";
        }
        _strCodeSlno = strPrefix + strCounterMidString + intNewCounter;


        string strSQL = "";
        if (schoolid != "")
        {
            strSQL = "EXEC COMNOGEN '" + strpProcType + "','" + intNewCounter + "','" + schoolid + "','UPDATESUB'";
        }
        else
        {
            strSQL = "EXEC COMNOGEN '" + strpProcType + "','" + intNewCounter + "','" + _strCodeSlno + "',''";
        }
        SaveDetails(strSQL);

        _strRetMsg = "SUCCESSFULL";

        if (DataCon.con.State == ConnectionState.Open)
        {
            DataCon.con.Close();
        }
        return schoolid + _strCodeSlno;
    }
    public static void SaveDetails(string strSQL)
    {
        new DataCon();
        if (DataCon.con.State == ConnectionState.Closed)
        {
            DataCon.con.Open();
        }
        DataCon.cmd.Connection = DataCon.con;
        DataCon.cmd.Parameters.Clear();
        DataCon.cmd.CommandType = CommandType.Text;
        DataCon.cmd.CommandText = strSQL;
        DataCon.cmd.ExecuteNonQuery();
        if (DataCon.con.State == ConnectionState.Open)
        {
            DataCon.con.Close();
        }
    }
    public string encrry(string value, string key)
    {
        MACTripleDES mac3 = new MACTripleDES();
        MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
        string gg = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value)) + "-" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(key));
        return gg;
    }
    public string decry1(string value1, string key)
    {
        string datavalue = "";
        string storedhash = "";
        MACTripleDES mac3 = new MACTripleDES();
        MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
        mac3.Key = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(key));
        datavalue = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value1.Split(System.Convert.ToChar("-"))[0]));
        storedhash = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value1.Split(System.Convert.ToChar("-"))[1]));

        if (storedhash != key)
        {
            string sss = "data corrupted";
            return sss;
        }
        else
        {
            return datavalue;
        }
    }
    public string getdatetime()
    {
        string datetime_img = "";
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("SP_SCHOOL_REGISTRATION", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "GETDATE_IMG");
            datetime_img = Convert.ToString(cmd.ExecuteScalar());
            return datetime_img;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            CloseConnection(ref cn);
        }
    }
    public void bindgrid(DataSet ds, ref System.Web.UI.WebControls.GridView GridName)
    {
        // Pehle check karein ki DataSet null toh nahi ya usme koi table hai bhi ya nahi
        if (ds != null && ds.Tables.Count > 0)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridName.DataSource = ds;
                GridName.DataBind();
            }
            else
            {
                // Jab structure hai par data nahi, tab empty row dikhayein
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                GridName.DataSource = ds;
                GridName.DataBind();

                int columnCount = GridName.Rows[0].Cells.Count;
                GridName.Rows[0].Cells.Clear();
                GridName.Rows[0].Cells.Add(new TableCell());
                GridName.Rows[0].Cells[0].ColumnSpan = columnCount;
                GridName.Rows[0].Cells[0].Text = "<div style='color:Red;font-weight:bolder;font:13px arial,helvetica;text-align: center; padding:20px;'>No Record Found..!</div>";
            }
        }
        else
        {
            // Agar DataSet hi null hai ya table hi nahi mili
            GridName.DataSource = null;
            GridName.DataBind();
        }
    }
    public string getfilepath(string path)
    {

        string getimg = path;
        string getimage = "";
        string[] splitfname = getimg.Split('$');
        int indexjpg = splitfname.GetLowerBound(0);
        string findjpg = splitfname[indexjpg];

        string[] slpschid = findjpg.Split('_');

        if (slpschid.Length == 2)
        {
            getimage = "../gall_content/" + slpschid[0] + "/" + slpschid[1] + "/" + getimg;
        }
        else if (slpschid.Length == 3)
        {
            getimage = "../gall_content/" + slpschid[0] + "/" + slpschid[1] + "/" + slpschid[2] + "/" + getimg;
        }


        return getimage;
    }
    // BIND DROPDAWN//
    public void Bind_Region_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "Id";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    public void Bind_Country_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "Id";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    public void Bind_State_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "StateId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void Bind_City_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "CityId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void Bind_PinCode_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "PinCodeId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void Bind_Account_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "AccountId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
                
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void Bind_Unit_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "UnitId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;

            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void Bind_warehouse_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "WarehouseId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;

            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    public void Bind_Order_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "OrderNumber";
                DropDownList.DataValueField = "OrderId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;

            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void Bind_Contact_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "FirstName";
                DropDownList.DataValueField = "ContactId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void Bind_Product_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "ProductId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
 
    public void Bind_Product_DropDownListforPurchaseproduct(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "ProductId";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    public void Bind_Mentor_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "Id";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public void Bind_Refferal_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "Id";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public void Bind_Course_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "Id";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    public void Bind_Enquiry_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "Id";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public void Bind_IncomeHeader_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "Name";
                DropDownList.DataValueField = "Id";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }



    public void Bind_CLASSNAME_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "SUBJECT";
                DropDownList.DataValueField = "INTSLNO";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Select--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    // BIND DROPDAWN//
    public void Bind_subject_DropDownList(DataSet ds, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {
            DropDownList.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropDownList.DataTextField = "SUBJECT";
                DropDownList.DataValueField = "INTSLNO";
                DropDownList.DataSource = ds;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Subject--");
                DropDownList.Items[0].Value = "0";
                DropDownList.SelectedIndex = 0;
            }
            else
            {
                DropDownList.Items.Insert(0, "--Subject--");
                DropDownList.Items[0].Value = "0";
                DropDownList.Items.Add("No Data");
                DropDownList.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
 

[Serializable]   // 🔥 MUST for ViewState
public class ProductionLine
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal Quantity { get; set; }
}
}