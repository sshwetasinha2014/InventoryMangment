using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for Connection
/// </summary>
public class Connection
{
    public Connection()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public SqlConnection getConnection()
    {
        SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnectionString"].ToString());
        cn.Open();
        return cn;
    }

    public void CloseConnection(ref SqlConnection cn)
    {
        cn.Close();
        cn.Dispose();
    }

    //============================SAMPLE CODES=================================//


    public OleDbCommand GetCommand(string strSQLStmt, ref OleDbConnection objConnection)
    {
        return (new OleDbCommand(strSQLStmt, objConnection));
    }

    public SqlDataAdapter GetDataAdapter(string strSQLStmt, ref SqlConnection objConnection)
    {
        return (new SqlDataAdapter(strSQLStmt, objConnection));
    }


    // BIND DROPDAWN//
    public void BindDropDownList(string SQL, string FieldText, string FieldValue, ref System.Web.UI.WebControls.DropDownList DropDownList)
    {
        try
        {

            SqlConnection con = getConnection();
            SqlDataAdapter ad;
            ad = new SqlDataAdapter(SQL, con);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            DropDownList.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                DropDownList.DataTextField = FieldText;
                DropDownList.DataValueField = FieldValue;
                DropDownList.DataSource = dt;
                DropDownList.DataBind();
                DropDownList.Items.Insert(0, "--Select Size--");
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
        catch (OleDbException ex)
        {
            System.Web.HttpContext.Current.Response.Write(ex.Message.ToString());
        }
    }

    public DataSet getdataset2(string str)
    {
        try
        {
            SqlConnection cn = getConnection();
            SqlDataAdapter da = new SqlDataAdapter(str, cn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            CloseConnection(ref cn);
            return ds;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}