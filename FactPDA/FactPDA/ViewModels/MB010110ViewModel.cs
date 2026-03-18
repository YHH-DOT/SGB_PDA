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

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 생산실적등록
    /// </summary>
    public class MB010110ViewModel : BaseViewModel
    {
        public string msg; 
        // 리스트 데이터 선언
        public ObservableCollection<MB010110> Items { get; set; }

        // 선택값 중요 (MB010100에서 선택한 값)
        public MB010100 SelectedItemMaster { get; set; }

        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_BADTYPE_Items { get; set; }

        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_PDCODE_Items { get; set; }


        CODEHELP_CODE _Selected_BADTYPE = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_BADTYPE
        {
            get { return _Selected_BADTYPE; }
            set { SetProperty(ref _Selected_BADTYPE, value); }
        }

        CODEHELP_CODE _Selected_ITEMCD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_ITEMCD
        {
            get { return _Selected_ITEMCD; }
            set { SetProperty(ref _Selected_ITEMCD, value); }
        }

        public string WorkOrderNo { get; set; }
        // 자신의 선택값
        //public MB010110 SelectedItem { get; set; }
        // 작업자선택값 저장
        MB010110 _SelectedItem = new MB010110();
        public MB010110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }


        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB010110ViewModel()
        {
            Title = "생산실적등록";
            Items = new ObservableCollection<MB010110>();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장
                                                                                // 코드헬프 처리
            CODEHELP_PDCODE_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPD_ITEM = SGBCodeHelp.GetPDItem("R15", GlobalVar.EmpNo, ""); //회사 코드
            CODEHELP_PDCODE_Items.SetDataTableModel<CODEHELP_CODE>(dtPD_ITEM);

            CODEHELP_BADTYPE_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPROC_CD = SGBCodeHelp.FindList("R00", GlobalVar.EmpNo, "불량유형"); //회사 코드
            CODEHELP_BADTYPE_Items.SetDataTableModel<CODEHELP_CODE>(dtPROC_CD);
        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
        }

        // 자료저장
        public void ExecuteSaveItemsCommand()
        {
            msg = null;

            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("MB_WorkOrder", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                        .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                        .DataTableColumnInputData("WorkOrderDt", SelectedItem.WORK_DT)
                        .DataTableColumnInputData("OrderNo", "")
                        .DataTableColumnInputData("ItemCd", Selected_ITEMCD.ID)
                        .DataTableColumnInputData("Qty", SelectedItem.GOD_QTY)
                        ));



                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    try
                    {

                        WorkOrderNo = rtn.data.GetData(0).Rows[0]["RTN_KEY"].GetNullToEmpty();


                        List<SendDataV2> list2 = new List<SendDataV2>();
                        // 조회
                        list2.Add(new SendDataV2("MB_WorkData", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "I10")
                                .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                                .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                                .DataTableColumnInputData("WorkOrderNo", WorkOrderNo)
                                .DataTableColumnInputData("ItemCd", Selected_ITEMCD.ID)
                                .DataTableColumnInputData("WorkPerformDt", SelectedItem.WORK_DT)
                                .DataTableColumnInputData("Qty", SelectedItem.QTY)
                                .DataTableColumnInputData("OkQty", SelectedItem.GOD_QTY)
                                .DataTableColumnInputData("BadQty", SelectedItem.BAD_QTY)
                                .DataTableColumnInputData("BadType", Selected_BADTYPE.SEQ)
                                .DataTableColumnInputData("BadReason", "")
                                .DataTableColumnInputData("Remk", SelectedItem.REMK)
                                ));

                        ReturnData rtn2 = DataCommon.ProcCall(list2);

                        if (rtn2.success)
                        {

                        }

                    }
                    catch (Exception ex)
                    {
                        ErrMESSAGE = (ex.ToString());
                    }
                    IsDBOK = true;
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

