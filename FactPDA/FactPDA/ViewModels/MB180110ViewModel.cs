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
    /// 방충방서점검표등록
    /// </summary>
    public class MB180110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB180110> Items { get; set; }

        // 선택값 중요 (MB160100에서 선택한 값)
        //public MB180100 SelectedItemMaster { get; set; }
        // 매출담당자
        public ObservableCollection<CODEHELP_TEAM> CODEHELP_USER_LIST_Items { get; set; }

        // 설비코드
        public ObservableCollection<CODEHELP_EQUI> CODEHELP_EQUI_Items { get; set; }

        // 설비코드
        public ObservableCollection<CODEHELP_EQUI> CODEHELP_EQUI_Items2 { get; set; }

        // 설비코드
        public ObservableCollection<CODEHELP_EQUI> CODEHELP_EQUI_Items3 { get; set; }

        public string P_DocNo { get; set; }

        // 작업자선택값 저장
        MB180110 _SelectedItem = new MB180110();
        public MB180110 SelectedItem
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

        CODEHELP_EQUI _Selected_EQUICD = new CODEHELP_EQUI();
        public CODEHELP_EQUI Selected_EQUICD
        {
            get { return _Selected_EQUICD; }
            set { SetProperty(ref _Selected_EQUICD, value); }
        }

        CODEHELP_EQUI _Selected_EQUICD2 = new CODEHELP_EQUI();
        public CODEHELP_EQUI Selected_EQUICD2
        {
            get { return _Selected_EQUICD2; }
            set { SetProperty(ref _Selected_EQUICD2, value); }
        }

        CODEHELP_EQUI _Selected_EQUICD3 = new CODEHELP_EQUI();
        public CODEHELP_EQUI Selected_EQUICD3
        {
            get { return _Selected_EQUICD3; }
            set { SetProperty(ref _Selected_EQUICD3, value); }
        }



        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB180110ViewModel()
        {
            Title = "방충방서점검등록";
            Items = new ObservableCollection<MB180110>();
            SelectedItem = new MB180110();


            // 코드헬프 처리
            CODEHELP_EQUI_Items = new ObservableCollection<CODEHELP_EQUI>();
            DataTable dtPD_ITEM = SGBCodeHelp.GetEQUIItem("R00", GlobalVar.EmpNo, ""); //회사 코드
            CODEHELP_EQUI_Items.SetDataTableModel<CODEHELP_EQUI>(dtPD_ITEM);

            CODEHELP_EQUI_Items2 = new ObservableCollection<CODEHELP_EQUI>();
            DataTable dtPD_ITEM2 = SGBCodeHelp.GetEQUIItem("R01", GlobalVar.EmpNo, ""); //회사 코드
            CODEHELP_EQUI_Items2.SetDataTableModel<CODEHELP_EQUI>(dtPD_ITEM2);

            CODEHELP_EQUI_Items3 = new ObservableCollection<CODEHELP_EQUI>();
            DataTable dtPD_ITEM3 = SGBCodeHelp.GetEQUIItem("R02", GlobalVar.EmpNo, ""); //회사 코드
            CODEHELP_EQUI_Items3.SetDataTableModel<CODEHELP_EQUI>(dtPD_ITEM3);

            CODEHELP_USER_LIST_Items = new ObservableCollection<CODEHELP_TEAM>();
            DataTable dtPROC_CD = SGBCodeHelp.GetTeamCodeHelp("R01", GlobalVar.EmpNo); //회사 코드
            CODEHELP_USER_LIST_Items.SetDataTableModel<CODEHELP_TEAM>(dtPROC_CD);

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



            IsBusy = true;
            try
            {
                List<SendDataV2> mlist = new List<SendDataV2>();

                mlist.Add(new SendDataV2("MB_CescoData", new DataTable().RowAdd()
                .DataTableColumnInputData("R_CRUD", "I10")
                .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                //.DataTableColumnInputData("DocNo", SelectedItem.EQUI_CD)
                //.DataTableColumnInputData("Cause", SelectedItem.EQUI_CD)
                //.DataTableColumnInputData("Improvement", SelectedItem.EQUI_CD)
                .DataTableColumnInputData("ChkUserCd", Selected_USER_CD.US_ID)
                .DataTableColumnInputData("ChkDate", SelectedItem.CHEK_DT)
                .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                ));

                ReturnData rtn = DataCommon.ProcCall(mlist);
                if (rtn.success)
                {
                    P_DocNo = rtn.data.GetData(0).Rows[0]["RTN_KEY"].GetNullToEmpty();

                    List<SendDataV2> list2 = new List<SendDataV2>();

                    if (Selected_EQUICD.EquiNm != null)
                    {
                        // 디테일 인서트
                        list2.Add(new SendDataV2("MB_CescoData", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "I11")
                                .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                                .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                                .DataTableColumnInputData("DocNo", P_DocNo)
                                .DataTableColumnInputData("Equicd", Selected_EQUICD.EquiCd)
                                .DataTableColumnInputData("EquiNm", Selected_EQUICD.EquiNm)
                                .DataTableColumnInputData("EquiSet", Selected_EQUICD.EquiSet)
                                .DataTableColumnInputData("Fly", SelectedItem.BUG1)
                                .DataTableColumnInputData("MayFly", SelectedItem.BUG2)
                                .DataTableColumnInputData("Mosquito", SelectedItem.BUG3)
                                .DataTableColumnInputData("MothFly", SelectedItem.BUG4)
                                .DataTableColumnInputData("Moth", SelectedItem.BUG5)
                                .DataTableColumnInputData("FruitFly", SelectedItem.BUG6)
                                .DataTableColumnInputData("Chironomus", SelectedItem.BUG7)
                                .DataTableColumnInputData("FlyingFly", SelectedItem.BUG8)
                                .DataTableColumnInputData("Etc", SelectedItem.BUG9)
                                .DataTableColumnInputData("FlySum", SelectedItem.ALLBUG1)
                                ));
                    }

                    if(Selected_EQUICD2.EquiCd !=null)
                    {
                        // 디테일 인서트
                        list2.Add(new SendDataV2("MB_CescoData", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "I12")
                                .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                                .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                                .DataTableColumnInputData("DocNo", P_DocNo)
                                .DataTableColumnInputData("Equicd", Selected_EQUICD2.EquiCd)
                                .DataTableColumnInputData("EquiNm", Selected_EQUICD2.EquiNm)
                                .DataTableColumnInputData("EquiSet", Selected_EQUICD2.EquiSet)
                                .DataTableColumnInputData("Cricket", SelectedItem.BUG10)
                                .DataTableColumnInputData("Spider", SelectedItem.BUG11)
                                .DataTableColumnInputData("Ant", SelectedItem.BUG12)
                                .DataTableColumnInputData("WalkEtc", SelectedItem.BUG13)
                                .DataTableColumnInputData("WalkSum", SelectedItem.ALLBUG2)
                                ));
                    }

                    if(Selected_EQUICD3.EquiCd != null)
                    {
                        // 디테일 인서트
                        list2.Add(new SendDataV2("MB_CescoData", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "I13")
                                .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                                .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                                .DataTableColumnInputData("DocNo", P_DocNo)
                                .DataTableColumnInputData("Equicd", Selected_EQUICD3.EquiCd)
                                .DataTableColumnInputData("EquiNm", Selected_EQUICD3.EquiNm)
                                .DataTableColumnInputData("EquiSet", Selected_EQUICD3.EquiSet)
                                .DataTableColumnInputData("Rat", SelectedItem.BUG14)
                                .DataTableColumnInputData("RodentsEtc", SelectedItem.BUG15)
                                .DataTableColumnInputData("Category", SelectedItem.BUG16)
                                .DataTableColumnInputData("RodentsSum", SelectedItem.ALLBUG3)
                                ));
                    }

                    list2.Add(new SendDataV2("MB_CescoData", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I14")
                        .DataTableColumnInputData("CompCd", GlobalVar.CorpCd)
                        .DataTableColumnInputData("LoginId", GlobalVar.EmpNo)
                        .DataTableColumnInputData("DocNo", P_DocNo)
                        .DataTableColumnInputData("CockroachTrap", SelectedItem.TRAP1)
                        .DataTableColumnInputData("FlyPaper", SelectedItem.TRAP2)
                        .DataTableColumnInputData("LampChange", SelectedItem.TRAP3)
                        .DataTableColumnInputData("RatTrap", SelectedItem.LIGHT)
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

