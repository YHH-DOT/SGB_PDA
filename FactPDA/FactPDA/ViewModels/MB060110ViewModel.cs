using FactPOP.Models;
using FactPOP.Win.Utils;
using FactPDA.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;
using Xamarin.Forms;
using FactPDA.Views;
using System.ComponentModel;
using System.Windows.Input;
using System.Linq;
using System.Dynamic;

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 입고등록
    /// </summary>
    public class MB060110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB060110> Items { get; set; }

        // 매출담당자
        public ObservableCollection<CODEHELP_TEAM> CODEHELP_USER_LIST_Items { get; set; }

        public List<string> selist { get; set; }

        // 선택값 중요 (MB060100에서 선택한 값)
        public MB060100 SelectedItemMaster { get; set; }

        public string P_OrderNo { get; set; }
        public string ItemCd { get; set; }

        // 에러메세지
        public string Msg = "";

        //선택수량값
        //public decimal dOutqty = 0;

        // 선택값 저장
        MB060110 _SelectedItem = new MB060110();
        public MB060110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 유저선택값 저장
        CODEHELP_TEAM _Selected_USER_CD = new CODEHELP_TEAM();
        public CODEHELP_TEAM Selected_USER_CD
        {
            get { return _Selected_USER_CD; }
            set { SetProperty(ref _Selected_USER_CD, value); }
        }

        //멤버변수
        public string msg;

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB060110ViewModel()
        {
            Title = "출고등록";

            // 코드헬프 처리
            CODEHELP_USER_LIST_Items = new ObservableCollection<CODEHELP_TEAM>();
            DataTable dtPROC_CD = SGBCodeHelp.GetTeamCodeHelp("R01", GlobalVar.EmpNo); //회사 코드
            CODEHELP_USER_LIST_Items.SetDataTableModel<CODEHELP_TEAM>(dtPROC_CD);


            Items = new ObservableCollection<MB060110>();
            //MItems = new ObservableCollection<MB060100>();
            SelectedItem = new MB060110();
            selist = new List<string>();

            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장

        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
          
        }

        // 자료저장
        public void ExecuteSaveItemsCommand()
        {
            if (IsBusy)
                return;

            msg = null;

            IsBusy = true;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("MB_SalesOrderData", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                        .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                        .DataTableColumnInputData("OrderCls",1)
                        .DataTableColumnInputData("CustomerCd", SelectedItemMaster.CustomerCd)
                        .DataTableColumnInputData("PICCd", "")
                        .DataTableColumnInputData("Qty", 0)
                        .DataTableColumnInputData("PayYN", "Y")
                        .DataTableColumnInputData("PayDt", SelectedItem.PayDt)
                        .DataTableColumnInputData("VAT", 0)
 
                        .DataTableColumnInputData("Remk", SelectedItem.REMK)


                    ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    P_OrderNo = rtn.data.GetData(0).Rows[0]["RTN_KEY"].GetNullToEmpty();
                    ItemCd = rtn.data.GetData(0).Rows[0]["RTN_KEY2"].GetNullToEmpty();



                    List<SendDataV2> list2 = new List<SendDataV2>();
                    // 디테일 인서트
                    list2.Add(new SendDataV2("MB_SalesOrderData", new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "I20")
                            .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                            .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                            .DataTableColumnInputData("InsertType",2)
                            .DataTableColumnInputData("OrderNo", P_OrderNo)
                            //.DataTableColumnInputData("Seq", )
                            .DataTableColumnInputData("ItemCd", SelectedItemMaster.ItemCd)
                            .DataTableColumnInputData("DQty", SelectedItemMaster.NQty)
                            .DataTableColumnInputData("DPrice", SelectedItemMaster.Price)
                            .DataTableColumnInputData("DAmt", SelectedItemMaster.Amt)
                            .DataTableColumnInputData("DVat", SelectedItemMaster.VAT)
                            .DataTableColumnInputData("AOrderNo", SelectedItemMaster.AOrderNo)
                            .DataTableColumnInputData("ASeq", SelectedItemMaster.ASeq)
                            .DataTableColumnInputData("UseDt", SelectedItem.UseDt)

                            ));

                    ReturnData rtn2 = DataCommon.ProcCall(list2);

                    if (rtn2.success)
                    {
                        IsDBOK = true;
                    }
                    else
                    {
                        IsDBOK = false;
                        ErrMESSAGE = rtn2.errorMessage;

                        msg = ErrMESSAGE;
                    }
                }
                else
                {
                    IsDBOK = false;
                    ErrMESSAGE = rtn.errorMessage;

                    msg = ErrMESSAGE;
                }
            }
            catch (Exception ex)
            {
                ErrMESSAGE = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }

        }

     
    }
}

