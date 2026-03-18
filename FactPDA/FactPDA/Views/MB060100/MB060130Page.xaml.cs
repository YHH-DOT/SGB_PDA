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
using Acr.UserDialogs;
using System.Threading.Tasks;

namespace FactPDA.Views
{
    /// <summary>
    /// 출고지시서조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 출고지시서조회 메인
    public partial class MB060130Page : BasePage
    {
        // 뷰모델 선언
        MB060130ViewModel viewModel;

        // 재조회방지
        string Runfile = "";

        //스캔여부
        bool isscan = false;

        // 생성자
        public MB060130Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB060130ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0];
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(2);
            // Picker 이벤트
            picCOM_YN.SelectedIndexChanged += PicCOM_YN_SelectedIndexChanged;

            picCOM_YN.SelectedIndex = 3;

        }

       

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            //viewModel.SelectedItem = listView.SelectedItem as MB060130;
            //foreach (var item in viewModel.Items)
            //{
            //    item.IsSelected = false;
            //}
            //// 단일선택
            //viewModel.SelectedItem.IsSelected = true;
        }

        //전주
        protected void btnDatePrv_Clicked(object sender, EventArgs e)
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

        // 완료여부팝업
        private void PicCOM_YN_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_COM_YN = picCOM_YN.SelectedItem as CODEHELP_CODE;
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
            //txtEDIR_NO.Focus();
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 출고등록
        protected void btnGenProc_Clicked(object sender, EventArgs e)
        {
            //if (!viewModel.SelectedItem.IsSelected)
            //{
            //    ShowErrBox("출고지시서를 선택하세요");
            //    return;
            //}
            //// 중복실행방지
            //if (Runfile != "")
            //{
            //    Task.Delay(1000);
            //    return;
            //}
            //Runfile = "read";

            Navigation.PushAsync(new MB060120Page());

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
                //viewModel.SelectedItem.FIND_VEND_NM = txtVEND_NM.Text;
                //viewModel.SelectedItem.EDIR_NO = txtEDIR_NO.Text;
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
                //txtEDIR_NO.Focus();
            }
        }

        private void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();
        }
    }
}
