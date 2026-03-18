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
    /// 공정검사등록
    /// </summary>
    public class MB160110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB160110> Items { get; set; }

        // 선택값 중요 (MB160100에서 선택한 값)
        public MB160100 SelectedItemMaster { get; set; }

        // 점검구분
        public ObservableCollection<CODEHELP_CODE> CODEHELP_HYGIENE_CYCLE_Items { get; set; }

        CODEHELP_CODE _Selected_HYGIENE_CYCLE = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_HYGIENE_CYCLE
        {
            get { return _Selected_HYGIENE_CYCLE; }
            set { SetProperty(ref _Selected_HYGIENE_CYCLE, value); }
        }

        // 점검자
        public ObservableCollection<CODEHELP_TEAM> CODEHELP_USER_LIST_Items { get; set; }

        // 점검자선택값 저장
        CODEHELP_TEAM _Selected_USER_CD = new CODEHELP_TEAM();
        public CODEHELP_TEAM Selected_USER_CD
        {
            get { return _Selected_USER_CD; }
            set { SetProperty(ref _Selected_USER_CD, value); }
        }

        // 작업자선택값 저장
        MB160110 _SelectedItem = new MB160110();
        public MB160110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        public string P_DocNo { get; set; }

        // 생성자
        public MB160110ViewModel()
        {
            Title = "점검표등록";


            // 코드헬프 처리
            CODEHELP_HYGIENE_CYCLE_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtCHEK_CLS = SGBCodeHelp.GetHygieneCycleSelectList("R001", GlobalVar.EmpNo); //회사 코드
            CODEHELP_HYGIENE_CYCLE_Items.SetDataTableModel<CODEHELP_CODE>(dtCHEK_CLS);
        
            CODEHELP_USER_LIST_Items = new ObservableCollection<CODEHELP_TEAM>();
            DataTable dtPROC_CD = SGBCodeHelp.GetTeamCodeHelp("R01", GlobalVar.EmpNo); //회사 코드
            CODEHELP_USER_LIST_Items.SetDataTableModel<CODEHELP_TEAM>(dtPROC_CD);



            Items = new ObservableCollection<MB160110>();
            SelectedItem = new MB160110();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장


        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                Items.Clear();
                List<SendDataV2> list = new List<SendDataV2>();

                // 조회
                list.Add(new SendDataV2("MB_HygieneData", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R03")
                    .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                    .DataTableColumnInputData("CodeNm", Selected_HYGIENE_CYCLE.NM)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB160110>(table);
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

        // 자료저장
        public void ExecuteSaveItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                List<SendDataV2> mlist = new List<SendDataV2>();

                //for (int i = 0; i < Items.Count; i++)
                //{
                //    var detailresult = await _HygieneManager.InsertHygieneDetail(hygieneModels[i], masterModel, loginId);
                //}

                mlist.Add(new SendDataV2("MB_HygieneData", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                        .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                        .DataTableColumnInputData("InsertDt", SelectedItem.CHEK_DT)
                        .DataTableColumnInputData("TeamMemberCode", Selected_USER_CD.US_ID)
                        .DataTableColumnInputData("TeamMemberNm", Selected_USER_CD.US_NM)
                        .DataTableColumnInputData("Remk", SelectedItem.Remk)
                        .DataTableColumnInputData("Improvement", SelectedItem.Improvement)

                    ));

                ReturnData rtn = DataCommon.ProcCall(mlist);
                if (rtn.success)
                {
                    P_DocNo = rtn.data.GetData(0).Rows[0]["RTN_KEY"].GetNullToEmpty();
                    List<SendDataV2> list = new List<SendDataV2>();

                    foreach (var item in Items)
                    {
                        if (item.rdoCHEK_CLS_1.GetBoolNullToFalse())
                        {
                            list.Add(new SendDataV2("MB_HygieneData", new DataTable().RowAdd()
                           .DataTableColumnInputData("R_CRUD", "I20")
                           .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                           .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                           .DataTableColumnInputData("DocNo", P_DocNo)
                           .DataTableColumnInputData("HygieneCycle", item.CodeNm)
                           .DataTableColumnInputData("HygieneManage", item.CodeSubNm)
                           .DataTableColumnInputData("HygieneRemk", item.SubRemk)
                           .DataTableColumnInputData("HygieneLog", 1)
                           .DataTableColumnInputData("HygieneLogNm", "예")
                           ));
                        }

                        else if (item.rdoCHEK_CLS_2.GetBoolNullToFalse())
                        {
                            list.Add(new SendDataV2("MB_HygieneData", new DataTable().RowAdd()
                           .DataTableColumnInputData("R_CRUD", "I20")
                           .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                           .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                           .DataTableColumnInputData("DocNo", P_DocNo)
                           .DataTableColumnInputData("HygieneCycle", item.CodeNm)
                           .DataTableColumnInputData("HygieneManage", item.CodeSubNm)
                           .DataTableColumnInputData("HygieneRemk", item.SubRemk)
                           .DataTableColumnInputData("HygieneLog", 2)
                           .DataTableColumnInputData("HygieneLogNm", "아니오")
                           ));
                        }
                        //else
                        //{
                        //    //strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "90" + ':' + item.DEV_DATA.GetNullToEmpty() + ':' + item.IMP_DATA.GetNullToEmpty() + ':' + item.TEMP_DATA.GetNullToEmpty() + ':' + item.TIME_DATA.GetNullToEmpty() + ',';

                        //}


             
                    }


                    ReturnData rtn2 = DataCommon.ProcCall(list);
                    if (rtn2.success)
                    {
                        IsDBOK = true;
                    }
                    else
                    {
                        IsDBOK = false;
                        ErrMESSAGE = rtn2.errorMessage;
                    }
                }
                else
                {
                    IsDBOK = false;
                    ErrMESSAGE = rtn.errorMessage;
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

