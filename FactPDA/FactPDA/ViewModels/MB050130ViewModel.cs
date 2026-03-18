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
using static FactPDA.CodeHelp;


namespace FactPDA.ViewModels
{
    /// <summary>
    /// 발주조회
    /// </summary>
    public class MB050130ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB050130> Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_COM_YN_Items { get; set; }

        // 선택값 저장
        MB050130 _SelectedItem = new MB050130();
        public MB050130 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_COM_YN = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_COM_YN
        {
            get { return _Selected_COM_YN; }
            set { SetProperty(ref _Selected_COM_YN, value); }
        }

        // 생성자
        public MB050130ViewModel()
        {
            Title = "발주조회";

            // 코드헬프 처리
            CODEHELP_COM_YN_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPROC_CD = SGBCodeHelp.FindList("R00", GlobalVar.EmpNo, "완료여부"); //회사 코드
            CODEHELP_COM_YN_Items.SetDataTableModel<CODEHELP_CODE>(dtPROC_CD);

            // 데이터 조회
            Items = new ObservableCollection<MB050130>();
            SelectedItem = new MB050130();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());

            //MessagingCenter.Subscribe<App>((App)Application.Current, "RefreshPageLoadSales", (sender) =>
            //{
            //    ExecuteLoadItemsCommand();
            //});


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
                list.Add(new SendDataV2("MB_POInItemData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R14")
                    .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                    .DataTableColumnInputData("StartDt", SelectedItem.REQ_STDT)
                    .DataTableColumnInputData("EndDt", SelectedItem.REQ_ENDT)
                    .DataTableColumnInputData("ComYn", Selected_COM_YN.SEQ)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB050130>(table);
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
    }
}
