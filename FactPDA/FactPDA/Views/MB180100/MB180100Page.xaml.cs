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
    /// 방충방서점검표 등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    //  방충방서점검표 등록 메인
    public partial class MB180100Page : BasePage
    {
        // 뷰모델 선언
        MB180100ViewModel viewModel;

        // 생성자
        public MB180100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB180100ViewModel();

            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0];
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(2);
        }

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

        //전주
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
            Navigation.PushAsync(new MB180110Page());
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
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


