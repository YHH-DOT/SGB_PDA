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
    /// 작업지시서조회
    /// </summary>
    public class MB010100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB010100> Items { get; set; }

        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_PROC_CD_Items { get; set; }


        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 조회 명령 선언
        //public Command LoadItemsCommand2 { get; set; }

        // 선택값 저장
        MB010100 _SelectedItem = new MB010100();
        public MB010100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_PROC_CD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_PROC_CD
        {
            get { return _Selected_PROC_CD; }
            set { SetProperty(ref _Selected_PROC_CD, value); }
        }

        // 생성자
        public MB010100ViewModel()
        {
            Title = "작업지시서조회";

            // 코드헬프 처리
            CODEHELP_PROC_CD_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPROC_CD = SGBCodeHelp.FindList("R00", GlobalVar.EmpNo, "완료여부"); //회사 코드
            CODEHELP_PROC_CD_Items.SetDataTableModel<CODEHELP_CODE>(dtPROC_CD);

            // 데이터 조회
            Items = new ObservableCollection<MB010100>();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());
            //LoadItemsCommand2 = new Command(() => ExecuteLoadItemsCommand2());
        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            //조회를 하면 선택값 초기화
            SelectedItem.IsSelected = false;
            try
            {
                Items.Clear();
                List<SendDataV2> list = new List<SendDataV2>();

                // 조회
                list.Add(new SendDataV2("MB_WorkData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                    .DataTableColumnInputData("StartDt", SelectedItem.PDIR_STDT)
                    .DataTableColumnInputData("EndDt", SelectedItem.PDIR_ENDT)
                    .DataTableColumnInputData("ComYn", Selected_PROC_CD.SEQ)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB010100>(table);
                    CntDBCOUNT = table.Rows.Count;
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

        // 데이터 조회
        //public void ExecuteLoadItemsCommand2()
        //{
        //    if (IsBusy)
        //        return;

        //    IsBusy = true;
        //    //조회를 하면 선택값 초기화
        //    SelectedItem.IsSelected = false;
        //    try
        //    {
        //        Items.Clear();
        //        List<SendDataV2> list = new List<SendDataV2>();

        //        // 조회
        //        list.Add(new SendDataV2("MB_WorkData", new DataTable().RowAdd()
        //            .DataTableColumnInputData("R_CRUD", "R10")
        //            .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
        //            .DataTableColumnInputData("StartDt", SelectedItem.PDIR_STDT)
        //            .DataTableColumnInputData("EndDt", SelectedItem.PDIR_ENDT)
        //            .DataTableColumnInputData("ComYn", Selected_PROC_CD.SEQ)
        //        ));

        //        ReturnData rtn = DataCommon.ProcCall(list);
        //        if (rtn.success)
        //        {
        //            DataTable table = rtn.data.GetData(0);
        //            Items.SetDataTableModel<MB010100>(table);
        //            CntDBCOUNT = table.Rows.Count;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrMESSAGE = ex.Message;
        //    }
        //    finally
        //    {
        //        IsBusy = false;
        //    }
        //}
    }
}
