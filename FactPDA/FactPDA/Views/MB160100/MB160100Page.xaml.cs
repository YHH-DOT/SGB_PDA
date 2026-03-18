using FactPOP.Models;
using FactPOP.Win.Utils;
using FactPDA.Models;
using FactPDA.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace FactPDA.Views
{
    /// <summary>
    /// 설비조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 설비조회 메인
    public partial class MB160100Page : BasePage
    {
        // 뷰모델 선언
        MB160100ViewModel viewModel;

        // 생성자
        public MB160100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB160100ViewModel();

            // Picker 이벤트
            picCHEK_CLS.SelectedIndexChanged += PicCHEK_CLS_SelectedIndexChanged;

            //초기값 설정
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0];
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(2);

            picCHEK_CLS.SelectedIndex = 0;
        }


        //점검구분 선택 이벤트
        private void PicCHEK_CLS_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_CHEK_CLS = picCHEK_CLS.SelectedItem as CODEHELP_CODE;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        //점검일자 버튼 이벤트


        // 폼 콘트롤 초기화
        public override void InitControlAsync()
        {
            base.InitControlAsync();
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
        }


        private void btnDatePrv_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0].AddDays(-7);
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(-5);
        }

        //금주
        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0];
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(2);
        }

        //차주
        protected void btnDateNxt_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0].AddDays(7);
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(9);
        }

        // 검사등록
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                //if (dteCHEK_YMD.GetNullToEmpty() == string.Empty)
                //{
                //    ShowErrBox("점검일자를 선택하세요");
                //    return;
                //}
                //if(picCHEK_CLS.SelectedItem == null)
                //{
                //    ShowErrBox("점검구분을 선택하세요");
                //}

                //viewModel.SelectedItem.CHEK_DT = .Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.CHEK_CLS = viewModel.Selected_CHEK_CLS.NM.ToString();
                //viewModel.SelectedItem.CHEK_CLS_NM = viewModel.Selected_CHEK_CLS.NM.ToString();

                var chek_cls = viewModel.Selected_CHEK_CLS.SEQ.ToString();

                switch (chek_cls)
                {
                    case "1":      //위생관리 점검표
                        Navigation.PushAsync(new MB160110Page(viewModel.SelectedItem));
                        break;
                    case "2":      //이물관리 점검표
                        Navigation.PushAsync(new MB160120Page(viewModel.SelectedItem));
                        break;
                    //case "3":      //중요관리점(CCP) 검증점검표
                    //    Navigation.PushAsync(new MB160130Page(viewModel.SelectedItem));
                        //break;
                    //case "40":      //중요관리점(CCP) 검증점검표
                    //    Navigation.PushAsync(new MB160140Page(viewModel.SelectedItem));
                    //    break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            // 점검구분
            if (viewModel.Selected_CHEK_CLS.ID == null || viewModel.Selected_CHEK_CLS.ID.GetNullToEmpty() == string.Empty)
            {
                Toast.ShortMessage("점검구분을 선택하세요");
                picCHEK_CLS.Focus();
                return;
            }
            
            if (dteEDIR_STDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteEDIR_STDT.Focus();
                return;
            }
            if (dteEDIR_ENDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteEDIR_ENDT.Focus();
                return;
            }

            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                viewModel.SelectedItem.EDIR_STDT = dteEDIR_STDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.EDIR_ENDT = dteEDIR_ENDT.Date.ToString("yyyy-MM-dd");
                //viewModel.SelectedItem.CHEK_DT = dteCHEK_YMD.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.CHEK_CLS = viewModel.Selected_CHEK_CLS.SEQ.ToString();
                //viewModel.SelectedItem.CHEK_CLS_NM = viewModel.Selected_CHEK_CLS.NM.ToString();

                viewModel.LoadItemsCommand.Execute(null);
                if (viewModel.CntDBCOUNT == 0)
                {
                    DisplayAlert("정보", "자료가 없습니다", "확인");
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("에러", ex.Message, "확인");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // 메인메뉴
        async void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                var result = await DisplayAlert("확인", "메인메뉴로 복귀하겠습니까?", "확인", "취소");
                if (result)
                {
                    Navigation.RemovePage(this);
                    await Navigation.PopAsync();
                    //await Navigation.PushAsync(new MainMenuPage());
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }
    }
}


