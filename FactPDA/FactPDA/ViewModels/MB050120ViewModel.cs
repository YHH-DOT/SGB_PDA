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
using static FactPDA.SGBCodeHelp;

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 입고등록
    /// </summary>
    public class MB050120ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB050120> Items { get; set; }

        // 입고담당자
        public ObservableCollection<CODEHELP_TEAM> CODEHELP_USER_LIST_Items { get; set; }

        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_BADTYPE_Items { get; set; }

        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_PDCODE_Items { get; set; }

        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_CUSTOMER_Items { get; set; }

        // 선택값 중요 (MB050100에서 선택한 값)
        public MB050100 SelectedItemMaster { get; set; }

        public string POInItemNo { get; set; }


        // 작업자선택값 저장
        MB050120 _SelectedItem = new MB050120();
        public MB050120 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_ITEMCD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_ITEMCD
        {
            get { return _Selected_ITEMCD; }
            set { SetProperty(ref _Selected_ITEMCD, value); }
        }

        //멤버변수
        public string msg;

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }


        CODEHELP_TEAM _Selected_USER_CD = new CODEHELP_TEAM();
        public CODEHELP_TEAM Selected_USER_CD
        {
            get { return _Selected_USER_CD; }
            set { SetProperty(ref _Selected_USER_CD, value); }
        }

        CODEHELP_CODE _Selected_BADTYPE = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_BADTYPE
        {
            get { return _Selected_BADTYPE; }
            set { SetProperty(ref _Selected_BADTYPE, value); }
        }


        CODEHELP_CODE _Selected_CUSTOMER = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_CUSTOMER
        {
            get { return _Selected_CUSTOMER; }
            set { SetProperty(ref _Selected_CUSTOMER, value); }
        }

        // 생성자
        public MB050120ViewModel()
        {
            Title = "입고등록";

            // 코드헬프 처리
            CODEHELP_USER_LIST_Items = new ObservableCollection<CODEHELP_TEAM>();
            DataTable dtPROC_CD = SGBCodeHelp.GetTeamCodeHelp("R01", GlobalVar.EmpNo); //회사 코드
            CODEHELP_USER_LIST_Items.SetDataTableModel<CODEHELP_TEAM>(dtPROC_CD);

            CODEHELP_BADTYPE_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPROC_CD2 = SGBCodeHelp.FindList("R00", GlobalVar.EmpNo, "불량유형"); //회사 코드
            CODEHELP_BADTYPE_Items.SetDataTableModel<CODEHELP_CODE>(dtPROC_CD2);

            CODEHELP_PDCODE_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPD_ITEM = SGBCodeHelp.GetPDItem("R01", GlobalVar.EmpNo, ""); //회사 코드
            CODEHELP_PDCODE_Items.SetDataTableModel<CODEHELP_CODE>(dtPD_ITEM);

            CODEHELP_CUSTOMER_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtCS_ITEM = SGBCodeHelp.CustomerData("R13", GlobalVar.EmpNo, ""); //회사 코드
            CODEHELP_CUSTOMER_Items.SetDataTableModel<CODEHELP_CODE>(dtCS_ITEM);


            Items = new ObservableCollection<MB050120>();
            SelectedItem = new MB050120();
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
                list.Add(new SendDataV2("MB_POInItemData", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                        .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                        .DataTableColumnInputData("POInDate", SelectedItem.POInDate)
                        .DataTableColumnInputData("POInGroupCd", Selected_USER_CD.GR_ID)
                        .DataTableColumnInputData("POInUserId", Selected_USER_CD.US_ID)
                        .DataTableColumnInputData("POInCustCd", Selected_CUSTOMER.ID)
                        .DataTableColumnInputData("TotQty", 0)
                        .DataTableColumnInputData("TotAmt", 0)
                        .DataTableColumnInputData("Remk", SelectedItem.REMK)
                    ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    POInItemNo = rtn.data.GetData(0).Rows[0]["RTN_KEY"].GetNullToEmpty();



                    List<SendDataV2> list2 = new List<SendDataV2>();
                    // 조회
                    list2.Add(new SendDataV2("MB_POInItemData", new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "I11")
                            .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                            .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                            .DataTableColumnInputData("POInDate", SelectedItem.POInDate)
                            .DataTableColumnInputData("POInItemNo", POInItemNo)
                            //.DataTableColumnInputData("POrderNo", SelectedItemMaster.POrderNo)
                            //.DataTableColumnInputData("POSeq", SelectedItemMaster.Seq)
                            .DataTableColumnInputData("ItemCd", Selected_ITEMCD.ID)
                            .DataTableColumnInputData("Qty", SelectedItem.GQTY)
                            .DataTableColumnInputData("BadQty", SelectedItem.BQTY)
                            .DataTableColumnInputData("BadType", Selected_BADTYPE.SEQ)
                            .DataTableColumnInputData("Price", SelectedItem.PRICE)
                            .DataTableColumnInputData("Amt", SelectedItem.AMT)
                            .DataTableColumnInputData("Vat", SelectedItem.VAT)
                            .DataTableColumnInputData("Remk", SelectedItem.REMK)
                            .DataTableColumnInputData("InsertType", "2")
                            ));

                    ReturnData rtn2 = DataCommon.ProcCall(list2);

                    if(rtn2.success)
                    {
                        IsDBOK = true;
                    }
                    else
                    {
                        IsDBOK = false;
                        ErrMESSAGE = rtn2.errorMessage;

                        msg = ErrMESSAGE;
                    }
                    //IsDBOK = true;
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

