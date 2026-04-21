using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Org.BouncyCastle.Asn1.Ocsp;


/// <summary>
/// Summary description for main
/// </summary>
public class Main : Connection
{
    public Main()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    //public DataSet Insert_schooldtls(string schoolid,string schoolname,string registrationno,string website,string country,string state,string city,string address,string logoimg,string thumbimg,string crtdby)
    //{
    //    OleDbConnection cn = getConnection();
    //    try
    //    {
    //        DataSet ds = new DataSet();
    //        OleDbCommand cmd = new OleDbCommand("SP_SCHOOL_REGISTRATION", cn);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        cmd.Parameters.AddWithValue("@PRCTYPE", "SAVE_MOD_SCHOOLDTLS");
    //        cmd.Parameters.AddWithValue("@SCHOOLID", schoolid);
    //        cmd.Parameters.AddWithValue("@SCHOOLNAME", schoolname);
    //        cmd.Parameters.AddWithValue("@REGISTRATIONNO", registrationno);
    //        cmd.Parameters.AddWithValue("@WEBSITE", website);
    //        cmd.Parameters.AddWithValue("@COUNTRY", country);
    //        cmd.Parameters.AddWithValue("@STATE", state);
    //        cmd.Parameters.AddWithValue("@CITY", city);
    //        cmd.Parameters.AddWithValue("@ADDRESS", address);
    //        cmd.Parameters.AddWithValue("@LOGOIMAGE", logoimg);
    //        cmd.Parameters.AddWithValue("@LOGINTYPE", logoimg);
    //        cmd.Parameters.AddWithValue("@CRTDBY", crtdby);
    //        OleDbDataAdapter oledbadp = new OleDbDataAdapter();
    //        oledbadp.SelectCommand = cmd;
    //        oledbadp.Fill(ds);

    //        CloseConnection(ref cn);
    //        return ds;
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        CloseConnection(ref cn);
    //    }

    //}

    public DataSet checkuser(string userid, string password, string logintype)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("SystemUsersManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "LOGIN");
            cmd.Parameters.AddWithValue("@UserId", userid);
            cmd.Parameters.AddWithValue("@Password", password);
            //cmd.Parameters.AddWithValue("@LOGINTYPE", logintype);
            SqlDataAdapter oledbadp = new SqlDataAdapter();
            oledbadp.SelectCommand = cmd;
            oledbadp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #region //Region
    public DataSet regionGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("Region", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void region_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("Region", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void regionUpdate(string id, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("Region", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void regionInsert(string id, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("Region", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet RegionSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("Region", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //Region
    #region //Country
    public DataSet countryGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("Country", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void country_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("Country", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void countryUpdate(string id, string regionId, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("Country", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@REGION_ID", regionId);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void countryInsert(string id, string regionId, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("Country", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@REGION_ID", regionId);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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

    public DataSet countrySelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("Country", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //Country

    #region //States
    public DataSet getAllStates()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("StateManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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

    public void stateCode_active_inactive(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("ProductsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@ProductId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void stateCode_active_inactive_Accounts(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("AccountsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "UPDATE_STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@AccountId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    
         public void stateCode_active_inactive_order(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("OrdersManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@OrderId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void stateCode_active_inactive_Contact(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("ContactManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "UPDATE_STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@ContactId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void stateCode_active_inactive_StockInventory(Guid id, string stateCdoe)
    {
        string cs = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        using (SqlConnection cn = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand("PurchaseLineManagement", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Action", SqlDbType.NVarChar).Value = "UPDATE_STATUS";
                cmd.Parameters.Add("@StateCode", SqlDbType.Int).Value = Convert.ToInt32(stateCdoe);
                cmd.Parameters.Add("@PurchaseInventoryProductID", SqlDbType.UniqueIdentifier).Value = id;

                SqlParameter msgParam = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
                msgParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(msgParam);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
    public void stateCode_active_inactive_PurchaseInventory(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("PurchaseManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "UPDATE_STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@PurchaseId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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

    public void stateCode_active_inactive_ProductIssue(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("ProductionIssueManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "UPDATE_STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@ProductionIssueId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void stateCode_active_inactive_Warehouse(Guid id, string stateCode)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("WarehouseManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "UPDATE_STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCode);
            cmd.Parameters.AddWithValue("@WarehouseId", id);

            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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

    public void stateCode_active_inactive_AddUser(Guid id, string stateCode)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("SystemUsersManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "UPDATE_STATUS");
            cmd.Parameters.AddWithValue("@IsDisabled", stateCode);
            cmd.Parameters.AddWithValue("@SystemUserId", id);

            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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

    public void stateCode_active_inactive_Invoices(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("InvoicesManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@InvoiceId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void stateCode_active_inactive_ProductInventory(Guid id, string stateCdoe)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("ProductInventoryManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "STATUS");
            cmd.Parameters.AddWithValue("@StateCode", stateCdoe);
            cmd.Parameters.AddWithValue("@InvoiceId", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void state_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("States", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void stateUpdate(string id, string regionId, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("States", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@COUNTRY_ID", regionId);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void stateInsert(string id, string regionId, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("States", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@COUNTRY_ID", regionId);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet stateSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("States", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //State

    #region //City
    public DataSet cityGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("city", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void city_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("city", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void cityUpdate(string id, string regionId, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("city", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@State_ID", regionId);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void cityInsert(string id, string regionId, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("city", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@State_ID", regionId);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet citySelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("city", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //State

    #region //Course
    public DataSet getAllCities()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("CityManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void course_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("course", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void courseUpdate(string id, string name, string fees, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("course", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.Parameters.AddWithValue("@FEES", fees);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void courseInsert(string id, string name, string fees, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("course", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.Parameters.AddWithValue("@FEES", fees);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet courseSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("course", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //Course

    #region //Sugessions
    public DataSet sugessionsGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("Sugessions", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void sugessions_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("sugessions", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void sugessionsUpdate(string id, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("sugessions", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void sugessionsInsert(string id, string name)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("sugessions", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet sugessionsSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("sugessions", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //Region

    #region //Refferal
    public DataSet getAllPinCodes()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("PinCodeManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet GetAllAccounts()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("AccountsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet GetAllUnit()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("ProductsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Unit");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet GetAllAccountsforPurchase(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("AccountsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL_for_vendor");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet GetAllWarehouseforPurchase(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("AccountsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL_for_Warehouse");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet GetAllContacts(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("ContactManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet GetAllOrders1()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("OrdersManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet GetAllOrders()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();

            SqlCommand cmd = new SqlCommand("OrdersManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");

            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;

          
         

            sqldp.Fill(ds);

            return ds;
        }
        catch
        {
            
            throw;
        }
        finally
        {
            
            if (cn.State != ConnectionState.Closed)
            {
                CloseConnection(ref cn);
            }
        }
    }


    public void refferal_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("refferal", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void refferalUpdate(string id, string name, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("refferal", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void refferalInsert(string id, string name, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("refferal", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NAME", name);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet refferalSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("refferal", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //Region

    #region //Mentropayment
    public DataSet mentropaymentGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("mentropayment", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void mentropayment_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("mentropayment", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void mentropaymentUpdate(string id, string mentorId, string totalAmount, string amountPaid, string paidDate, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("mentropayment", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Mentor_ID", mentorId);
            cmd.Parameters.AddWithValue("@TOTAL_AMOUNT", totalAmount);
            cmd.Parameters.AddWithValue("@AMOUNT_PAID", amountPaid);
            cmd.Parameters.AddWithValue("@PAIDDATE", paidDate);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void mentropaymentInsert(string id, string mentorId, string totalAmount, string amountPaid, string paidDate, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("mentropayment", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Mentor_ID", mentorId);
            cmd.Parameters.AddWithValue("@TOTAL_AMOUNT", totalAmount);
            cmd.Parameters.AddWithValue("@AMOUNT_PAID", amountPaid);
            cmd.Parameters.AddWithValue("@PAIDDATE", paidDate);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet mentropaymentSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("mentropayment", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //Mentropayment

    #region //Mentorinfo
    public DataSet mentorinfoGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("mentorinfo", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void mentorinfo_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("mentorinfo", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void mentorinfoUpdate(string id, string firstName, string middleName, string lastName, string Contact1, string contact2,
        string location, string email, string paymentRule, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("mentorinfo", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@FIRST_NAME", firstName);
            cmd.Parameters.AddWithValue("@MIDDLE_NAME", middleName);
            cmd.Parameters.AddWithValue("@LAST_NAME", lastName);
            cmd.Parameters.AddWithValue("@CONTACT_1", Contact1);
            cmd.Parameters.AddWithValue("@CONTACT_2", contact2);
            cmd.Parameters.AddWithValue("@LOCATION", location);
            cmd.Parameters.AddWithValue("@EMAIL_ID", email);
            cmd.Parameters.AddWithValue("@DESCRIPTION_PAYMENTRULE", paymentRule);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void mentorinfoInsert(string id, string firstName, string middleName, string lastName, string Contact1, string contact2,
        string location, string email, string paymentRule, string remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("mentorinfo", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@FIRST_NAME", firstName);
            cmd.Parameters.AddWithValue("@MIDDLE_NAME", middleName);
            cmd.Parameters.AddWithValue("@LAST_NAME", lastName);
            cmd.Parameters.AddWithValue("@CONTACT_1", Contact1);
            cmd.Parameters.AddWithValue("@CONTACT_2", contact2);
            cmd.Parameters.AddWithValue("@LOCATION", location);
            cmd.Parameters.AddWithValue("@EMAIL_ID", email);
            cmd.Parameters.AddWithValue("@DESCRIPTION_PAYMENTRULE", paymentRule);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);

            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet mentorinfoSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("mentorinfo", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //Mentropayment

    public DataSet getAllAccounts(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("AccountsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_BY_ORG");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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

    public DataSet getAllAccountsforOrder(string orgId,string selectedType)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("OrdersManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_BY_OrderTypeAccount");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            cmd.Parameters.AddWithValue("@OrderType", selectedType);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet getAllContact(string orgId)
    {
        SqlConnection cn = getConnection();
        DataSet ds = new DataSet();
        try
        {
            SqlCommand cmd = new SqlCommand("ContactManagement", cn); // Fixed Name
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_BY_ORG");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            SqlDataAdapter sqldp = new SqlDataAdapter(cmd);
            sqldp.Fill(ds);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            CloseConnection(ref cn); // Only here
        }
        return ds;
    }
    public DataSet getAllWarehouse()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("WarehouseManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet getAllWarehouseByOrg(string orgId)
    {
        DataSet ds = new DataSet();
        using (SqlConnection cn = getConnection())
        {
           
            using (SqlCommand cmd = new SqlCommand("WarehouseManagement", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT_BY_ORG");
                cmd.Parameters.AddWithValue("@OrganizationId", new Guid(orgId));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                try
                {
                 
                    if (cn.State == ConnectionState.Closed) cn.Open();

                    da.Fill(ds);
                }
                catch (Exception ex)
                {
                  throw ex;
                }
                finally
                {
                    if (cn.State == ConnectionState.Open) cn.Close();
                }
            }
        }
        return ds;
    }
    public DataSet getAllOrders(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("OrdersManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL_ORDER_FOR_ORDER_LIST");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet getAllPurchaseInventory(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("PurchaseManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECTALL");
            SqlParameter pId = new SqlParameter("@PurchaseId", SqlDbType.UniqueIdentifier);
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            pId.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(pId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet getAllproductissueslist(string organizationId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("ProductionIssueManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;

           
            cmd.Parameters.AddWithValue("@Action", "SELECT");

       
            cmd.Parameters.AddWithValue("@ProductionIssueId",SqlDbType.UniqueIdentifier).Value = DBNull.Value;
            cmd.Parameters.AddWithValue("@OrganizationId ", organizationId);
            SqlDataAdapter sqldp = new SqlDataAdapter(cmd);
            sqldp.Fill(ds);

            return ds;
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
    public DataSet getAllInvoices(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("InvoicesManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet getAllWarehouses(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("WarehouseManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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

    public DataSet getAllProductInventory(string warehouseId,string organizationId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("ProductInventoryManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");
            if (!string.IsNullOrEmpty(warehouseId))
                cmd.Parameters.AddWithValue("@WarehouseId", warehouseId);
            else
                cmd.Parameters.AddWithValue("@WarehouseId", DBNull.Value);
            cmd.Parameters.AddWithValue("@OrganizationId", organizationId);


            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
   
    public DataSet getAllstockInventory(string warehouseId ,string organizationId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("PurchaseLineManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Action", "STOCK");

            if (!string.IsNullOrEmpty(warehouseId))
                cmd.Parameters.AddWithValue("@WarehouseId", warehouseId);
            else
                cmd.Parameters.AddWithValue("@WarehouseId", DBNull.Value);
            cmd.Parameters.AddWithValue("@OrganizationId ", organizationId);

            SqlParameter msgParam = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
            msgParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(msgParam);

            SqlDataAdapter sqldp = new SqlDataAdapter(cmd);
            sqldp.Fill(ds);

            return ds;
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
    #region //Product
    public DataSet getAllProducts(string organizationId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("ProductsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");
            cmd.Parameters.AddWithValue("@OrganizationId ", organizationId);

            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet getAllProductsfoFG(string organizationId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("ProductsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL_FG");
            cmd.Parameters.AddWithValue("@OrganizationId ", organizationId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet getAllPurchaseProducts(string orgId)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("ProductsManagement", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL_Purchase");
            cmd.Parameters.AddWithValue("@OrganizationId", orgId);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void enquiryForm_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("EnquiryForm", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void enquiryFormUpdate(string ID, string DOE, string Course_ID, string Client_FirstName, string Client_MiddleName, string Client_LastName
                , string City_ID, string Contact_1, string Contact_2, string Email_ID, string DOB, string Gender, string Graduation
                , string Graduation_CourseType, string PostGraduation, string PostGraduation_CourseType,
                string Technology_Experience, string Years_Of_Exp, string Mode_Of_Business, string Refferal_ID
                , string Is_Enrolled, string Course_Discontinue, string Remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("EnquiryForm", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", ID);
            cmd.Parameters.AddWithValue("@DOE", DOE);
            cmd.Parameters.AddWithValue("@Course_ID", Course_ID);
            cmd.Parameters.AddWithValue("@Client_FirstName", Client_FirstName);
            cmd.Parameters.AddWithValue("@Client_MiddleName", Client_MiddleName);
            cmd.Parameters.AddWithValue("@Client_LastName", Client_LastName);
            cmd.Parameters.AddWithValue("@City_ID", City_ID);
            cmd.Parameters.AddWithValue("@Contact_1", Contact_1);
            cmd.Parameters.AddWithValue("@Contact_2", Contact_2);
            cmd.Parameters.AddWithValue("@Email_ID", Email_ID);
            cmd.Parameters.AddWithValue("@DOB", DOB);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            cmd.Parameters.AddWithValue("@Graduation", Graduation);
            cmd.Parameters.AddWithValue("@Graduation_CourseType", Graduation_CourseType);
            cmd.Parameters.AddWithValue("@PostGraduation", PostGraduation);
            cmd.Parameters.AddWithValue("@PostGraduation_CourseType", PostGraduation_CourseType);
            cmd.Parameters.AddWithValue("@Technology_Experience", Technology_Experience);
            cmd.Parameters.AddWithValue("@Years_Of_Exp", Years_Of_Exp);
            cmd.Parameters.AddWithValue("@Mode_Of_Business", Mode_Of_Business);
            cmd.Parameters.AddWithValue("@Refferal_ID", Refferal_ID);
            cmd.Parameters.AddWithValue("@Is_Enrolled", Is_Enrolled);
            cmd.Parameters.AddWithValue("@Course_Discontinue", Course_Discontinue);
            cmd.Parameters.AddWithValue("@Remarks_IfAny", Remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void enquiryFormInsert(string ID, string DOE, string Course_ID, string Client_FirstName, string Client_MiddleName, string Client_LastName
                , string City_ID, string Contact_1, string Contact_2, string Email_ID, string DOB, string Gender, string Graduation
                , string Graduation_CourseType, string PostGraduation, string PostGraduation_CourseType,
                string Technology_Experience, string Years_Of_Exp, string Mode_Of_Business, string Refferal_ID
                , string Is_Enrolled, string Course_Discontinue, string Remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("EnquiryForm", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", ID);
            cmd.Parameters.AddWithValue("@DOE", DOE);
            cmd.Parameters.AddWithValue("@Course_ID", Course_ID);
            cmd.Parameters.AddWithValue("@Client_FirstName", Client_FirstName);
            cmd.Parameters.AddWithValue("@Client_MiddleName", Client_MiddleName);
            cmd.Parameters.AddWithValue("@Client_LastName", Client_LastName);
            cmd.Parameters.AddWithValue("@City_ID", City_ID);
            cmd.Parameters.AddWithValue("@Contact_1", Contact_1);
            cmd.Parameters.AddWithValue("@Contact_2", Contact_2);
            cmd.Parameters.AddWithValue("@Email_ID", Email_ID);
            cmd.Parameters.AddWithValue("@DOB", DOB);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            cmd.Parameters.AddWithValue("@Graduation", Graduation);
            cmd.Parameters.AddWithValue("@Graduation_CourseType", Graduation_CourseType);
            cmd.Parameters.AddWithValue("@PostGraduation", PostGraduation);
            cmd.Parameters.AddWithValue("@PostGraduation_CourseType", PostGraduation_CourseType);
            cmd.Parameters.AddWithValue("@Technology_Experience", Technology_Experience);
            cmd.Parameters.AddWithValue("@Years_Of_Exp", Years_Of_Exp);
            cmd.Parameters.AddWithValue("@Mode_Of_Business", Mode_Of_Business);
            cmd.Parameters.AddWithValue("@Refferal_ID", Refferal_ID);
            cmd.Parameters.AddWithValue("@Is_Enrolled", Is_Enrolled);
            cmd.Parameters.AddWithValue("@Course_Discontinue", Course_Discontinue);
            cmd.Parameters.AddWithValue("@Remarks_IfAny", Remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet enquiryFormSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("EnquiryForm", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //EnquiryForm

    #region //IncomeHeader
    public DataSet incomeHeaderGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("IncomeHeader", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void incomeHeader_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("IncomeHeader", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void incomeHeaderUpdate(string ID, string Enquiry_ID, string Actual_CourseFee
                , string Dues_Cleared, string Course_Completed, string AmountRefund, string CalendarYear, string Remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("IncomeHeader", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", ID);
            cmd.Parameters.AddWithValue("@Enquiry_ID", Enquiry_ID);
            cmd.Parameters.AddWithValue("@Actual_CourseFee", Actual_CourseFee);
            cmd.Parameters.AddWithValue("@Dues_Cleared", Dues_Cleared);
            cmd.Parameters.AddWithValue("@Course_Completed", Course_Completed);
            cmd.Parameters.AddWithValue("@AmountRefund", AmountRefund);
            cmd.Parameters.AddWithValue("@CalendarYear", CalendarYear);
            cmd.Parameters.AddWithValue("@Remarks_IfAny", Remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void incomeHeaderInsert(string ID, string Enquiry_ID, string Actual_CourseFee
                , string Dues_Cleared, string Course_Completed, string AmountRefund, string CalendarYear, string Remarks)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("IncomeHeader", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", ID);
            cmd.Parameters.AddWithValue("@Enquiry_ID", Enquiry_ID);
            cmd.Parameters.AddWithValue("@Actual_CourseFee", Actual_CourseFee);
            cmd.Parameters.AddWithValue("@Dues_Cleared", Dues_Cleared);
            cmd.Parameters.AddWithValue("@Course_Completed", Course_Completed);
            cmd.Parameters.AddWithValue("@AmountRefund", AmountRefund);
            cmd.Parameters.AddWithValue("@CalendarYear", CalendarYear);
            cmd.Parameters.AddWithValue("@Remarks_IfAny", Remarks);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet incomeHeaderSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("IncomeHeader", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //IncomeHeader

    #region //IncomeLine
    public DataSet incomeDetailsGetAllDate()
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("IncomeDetails", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "ALL");
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public void incomeDetails_active_inactive(string id, string status)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("IncomeDetails", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "STATUS");
            cmd.Parameters.AddWithValue("@ACTIVE", status);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);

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
    public void incomeDetailsUpdate(string ID, string Income_ID, string CourseFees_Paid, string CourseFees_ReceivedDate)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("IncomeDetails", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", ID);
            cmd.Parameters.AddWithValue("@Income_ID", Income_ID);
            cmd.Parameters.AddWithValue("@CourseFees_Paid", CourseFees_Paid);
            cmd.Parameters.AddWithValue("@CourseFees_ReceivedDate", CourseFees_ReceivedDate);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public void incomeDetailsInsert(string ID, string Income_ID, string CourseFees_Paid, string CourseFees_ReceivedDate)
    {
        SqlConnection cn = getConnection();
        try
        {
            SqlCommand cmd = new SqlCommand("IncomeDetails", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "INSERT");
            cmd.Parameters.AddWithValue("@Id", ID);
            cmd.Parameters.AddWithValue("@Income_ID", Income_ID);
            cmd.Parameters.AddWithValue("@CourseFees_Paid", CourseFees_Paid);
            cmd.Parameters.AddWithValue("@CourseFees_ReceivedDate", CourseFees_ReceivedDate);
            cmd.ExecuteNonQuery();
            CloseConnection(ref cn);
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
    public DataSet incomeDetailsSelecOne(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("IncomeDetails", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet incomeDetailsPENDING(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("IncomeDetails", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "PENDING");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    public DataSet incomeDetailsFOR_UPDATE(string id)
    {
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("IncomeDetails", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PRCTYPE", "SELECT_ONE_FOR_UPDATE");
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);

            CloseConnection(ref cn);
            return ds;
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
    #endregion //IncomeHeader

    public string getMaxId(string tableName)
    {
        string id = string.Empty;
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("getMaxId", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TableName", tableName);
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                id = ds.Tables[0].Rows[0]["Id"].ToString();
            }
            CloseConnection(ref cn);
            return id;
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
    public string checkDuplicateValue(string query)
    {
        string id = string.Empty;
        SqlConnection cn = getConnection();
        try
        {
            DataSet ds = new DataSet();

            SqlCommand cmd = new SqlCommand(query, cn);
            cmd.CommandType = CommandType.Text;
            //cmd.Parameters.AddWithValue("@SCHOOLID", sid);
            SqlDataAdapter sqldp = new SqlDataAdapter();
            sqldp.SelectCommand = cmd;
            sqldp.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                id = "1";
            }
            else
            {
                id = "0";
            }
            CloseConnection(ref cn);
            return id;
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
    public string changeDateFormatddMMyyyy(string date)
    {
        string dd = string.Empty;
        DateTime dt;
        SqlConnection cn = getConnection();
        try
        {
            if (DateTime.TryParseExact(date, "dd-MM-yyyy hh:mm:ss", null, DateTimeStyles.None, out dt) == true)
            {
                dt = DateTime.ParseExact(date, "dd-MM-yyyy hh:mm:ss", CultureInfo.InvariantCulture);
                dd = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            CloseConnection(ref cn);
        }
        return dd;
    }
    public string changeDateFormatMMddyyyy(string date)
    {
        string dd = string.Empty;
        string MM = string.Empty;
        string yyyy = string.Empty;
        DateTime dt;
        string[] dd1 = date.Split('/');
        try
        {
            dd = dd1[0];
            MM = dd1[1];
            yyyy = dd1[2];
            //string date1 = ""+MM+"/"+dd"/"+yyyy+"";
            if (DateTime.TryParseExact(date, "dd-MM-yyyy hh:mm:ss", null, DateTimeStyles.None, out dt) == true)
            {
                dt = DateTime.ParseExact(date, "dd-MM-yyyy hh:mm:ss", CultureInfo.InvariantCulture);
                dd = dt.ToString("" + MM + "/" + dd + "/" + yyyy + "", CultureInfo.InvariantCulture);

            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dd;
    }



}