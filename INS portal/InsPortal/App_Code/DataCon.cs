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




/// <summary>
/// Summary description for DataCon
/// </summary>
public class DataCon
{
    //public static OleDbConnection con;
    //public static OleDbCommand cmd;
    //public static OleDbDataAdapter da;
    //public static OleDbDataReader dr;
    //public static DataSet ds;
    //public static string connection;
    //public static OleDbCommandBuilder cmb;

    public static OleDbConnection con;
    public static OleDbCommand cmd;
    public static OleDbDataAdapter da;
    public static OleDbDataReader dr;
    public static DataSet ds;
    public static OleDbCommandBuilder cmb;


    public DataCon()
    {


        con = new OleDbConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString.ToString());

        cmd = new OleDbCommand();
        da = new OleDbDataAdapter(cmd);
        ds = new DataSet();
        cmd.Connection = con;

    }


    //public static string oracelconnection()
    //{

    //    //return ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

    //}
}