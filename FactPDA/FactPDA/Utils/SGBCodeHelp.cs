using FactPOP.Models;
using FactPOP.Win.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net.Http;

namespace FactPDA
{
    public class SGBCodeHelp
    {
        public static DataTable FindList(params string[] param)
        {

            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("MB_CommonCodeData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", param[0])
                    .DataTableColumnInputData("LoginId", param[1])
                    .DataTableColumnInputData("CodeNm", param[2])
                ));

                // 자료조회
                ReturnData rtn = new ReturnData();

                rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    return table;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {

            }
        }

        public static DataTable GetPDItem(params string[] param)
        {

            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("MB_ItemData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", param[0])
                    .DataTableColumnInputData("LoginId", param[1])
                    .DataTableColumnInputData("ItemCd", param[2])
                ));

                // 자료조회
                ReturnData rtn = new ReturnData();

                rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    return table;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {

            }
        }

        public static DataTable GetEQUIItem(params string[] param)
        {

            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("MB_CescoData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", param[0])
                ));

                // 자료조회
                ReturnData rtn = new ReturnData();

                rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    return table;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {

            }
        }


        public static DataTable GetTeamCodeHelp(params string[] param)
        {

            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("MB_UserData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", param[0])
                    .DataTableColumnInputData("LoginId", param[1])
                ));

                // 자료조회
                ReturnData rtn = new ReturnData();

                rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    return table;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {

            }
        }

        public static DataTable GetHygieneCycleSelectList(params string[] param)
        {

            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("MB_HygieneData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", param[0])
                    .DataTableColumnInputData("LoginId", param[1])
                ));

                // 자료조회
                ReturnData rtn = new ReturnData();

                rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    return table;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {

            }
        }


        public static DataTable CustomerData(params string[] param)
        {

            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("MB_CustomerData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", param[0])
                    .DataTableColumnInputData("LoginId", param[1])
                ));

                // 자료조회
                ReturnData rtn = new ReturnData();

                rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    return table;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {

            }
        }
    }

}
