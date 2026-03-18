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
    /// 생산실적등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 생산실적등록 메인
    public partial class MB050110Page : BasePage
    {
        // 뷰모델 선언
        MB050110ViewModel viewModel;

        // 생성자
        public MB050110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB050110ViewModel();

            // Picker 이벤트


        }


        public MB050110Page(MB050100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB050110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // Picker 이벤트
            picUSER_CD.SelectedIndexChanged += PicUSER_CD_SelectedIndexChanged;
            intINP_BQTY.TextChanged += BQTY_Changed;
            BadType.IsVisible = false;
            BadType.SelectedIndexChanged += BadType_SelectedIndexChanged;


        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        public void BQTY_Changed(object sender, TextChangedEventArgs e)
        {

            decimal bqty;
            decimal.TryParse(intINP_BQTY.Text, out bqty); ;

            if (bqty == 0)
            {
                BadType.IsVisible = false;
                viewModel.Selected_BADTYPE = null;
            }
            else
            {
                BadType.IsVisible = true;
            }



        }


        // 불량코드 팝업
        private void BadType_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_BADTYPE = BadType.SelectedItem as CODEHELP_CODE;
        }

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 입고그룹여부 팝업
        private void PicUSER_CD_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_USER_CD = picUSER_CD.SelectedItem as CODEHELP_TEAM;
            GroupNm.Value = viewModel.Selected_USER_CD.GR_NM;

        }

        // 주간야간구분 이벤트
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
        {
        }

        async void OnSaveClicked(object sender, EventArgs e)
        {
            var answer = await DisplayAlert("확인", "저장하시겠습니까?", "확인", "취소");
            if (answer)
            {
                btnSavProc_Clicked(sender, e);
            }
            else return;
        }
        // 실사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {                
                // 입력데이터 검증
                if (intINP_GQTY.Text == null)
                {
                    Toast.ShortMessage("수량을 입력하세요");
                    intINP_GQTY.Focus();
                    return;
                }


                viewModel.SelectedItem.POInDate = POInDate.Date.ToString("yyyy-MM-dd");

                viewModel.SelectedItem.QTY = Convert.ToDecimal(intINP_GQTY.Text) + Convert.ToDecimal(intINP_BQTY.Text);
                viewModel.SelectedItem.GQTY = Convert.ToDecimal(intINP_GQTY.Text);
                viewModel.SelectedItem.BQTY = Convert.ToDecimal(intINP_BQTY.Text);
                viewModel.SelectedItem.AMT = viewModel.SelectedItem.GQTY * viewModel.SelectedItemMaster.Price;
                //viewModel.SelectedItem.VAT = viewModel.SelectedItem.AMT * 0.1m;
                viewModel.SelectedItem.VAT = Convert.ToInt32(viewModel.SelectedItem.AMT * 0.1m);

                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();
                // 저장
                viewModel.SaveItemsCommand.Execute(null);

                if (viewModel.IsDBOK)
                {
                    MessagingCenter.Send<App>((App)Application.Current, "RefreshPageLoadSales");


                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();
                }
                else
                {
                    if (viewModel.msg != null)
                    {
                        ShowErrBox(viewModel.msg);
                    }
                    else
                    {
                        ShowErrBox("처리중 에러가 발생했습니다.");
                    }
                }
              
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }


        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
