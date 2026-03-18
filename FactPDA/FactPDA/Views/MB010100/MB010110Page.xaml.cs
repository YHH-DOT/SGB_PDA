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
    public partial class MB010110Page : BasePage
    {
        // 뷰모델 선언
        MB010110ViewModel viewModel;
        string strSHIF_CLS = "";

        // 생성자
        public MB010110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB010110ViewModel();

            // 뷰-뷰모델 바인딩
            viewModel = new MB010110ViewModel();
            BindingContext = viewModel;
            intGOD_QTY.TextChanged += QTY_Changed;
            intBAD_QTY.TextChanged += BQTY_Changed;
            //intGOD_QTY.Text = "0.00";
            //intBAD_QTY.Text = "0.00";
            BadType.IsVisible = false;
            BadType.SelectedIndexChanged += BadType_SelectedIndexChanged;
            Item_Cd.SelectedIndexChanged += Item_Cd_SelectedIndexChanged;
        }

        //public MB010110Page(MB010100 TransedItem)
        //{
        //    InitializeComponent();

        //    // 뷰-뷰모델 바인딩
        //    viewModel = new MB010110ViewModel();
        //    viewModel.SelectedItemMaster = TransedItem;
        //    BindingContext = viewModel;
        //    intGOD_QTY.TextChanged += QTY_Changed;
        //    intBAD_QTY.TextChanged += BQTY_Changed;
        //    //intGOD_QTY.Text = "0.00";
        //    //intBAD_QTY.Text = "0.00";
        //    BadType.IsVisible = false;
        //    BadType.SelectedIndexChanged += BadType_SelectedIndexChanged;


        //}

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();

        }

        // 공정 팝업
        private void BadType_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_BADTYPE = BadType.SelectedItem as CODEHELP_CODE;
        }

        // 공정 팝업
        private void Item_Cd_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_ITEMCD = Item_Cd.SelectedItem as CODEHELP_CODE;
        }

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        public  void QTY_Changed(object sender, TextChangedEventArgs e)
        {
            decimal qty;
            decimal gqty;
            decimal bqty;
            //qty = viewModel.SelectedItemMaster.WorkQTY;
            decimal.TryParse(intGOD_QTY.Text, out gqty);
            decimal.TryParse(intBAD_QTY.Text, out bqty); ;

            ALLQTY.Value =  gqty + bqty;

        }

        public void BQTY_Changed(object sender, TextChangedEventArgs e)
        {
            decimal qty;
            decimal gqty;
            decimal bqty;
            //qty = viewModel.SelectedItemMaster.WorkQTY;
            decimal.TryParse(intGOD_QTY.Text, out gqty);
            decimal.TryParse(intBAD_QTY.Text, out bqty); ;

            if(bqty == 0)
            {
                BadType.IsVisible = false;
                viewModel.Selected_BADTYPE = null;
            }
            else
            {
                BadType.IsVisible = true;
            }

            ALLQTY.Value =  gqty + bqty;

        }

        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
        }

        // 주간야간구분 이벤트
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
        {
            if (args.Value)
            {
                strSHIF_CLS = ((RadioButtonEx)sender).StyleId;
            }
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
        // 실적등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                // 입력데이터 검증
                if (Convert.ToDecimal(intGOD_QTY.Text.Replace(",", "")) == 0)
                {
                    ShowMsgBox("수량을 입력하세요");
                    intGOD_QTY.Focus();
                    return;
                }

                // 입력값 저장
                viewModel.SelectedItem = new MB010110();

                viewModel.SelectedItem.WORK_DT = dteProcData.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.QTY = Convert.ToDecimal(intGOD_QTY.Text) + Convert.ToDecimal(intBAD_QTY.Text);
                viewModel.SelectedItem.GOD_QTY = Convert.ToDecimal(intGOD_QTY.Text);
                viewModel.SelectedItem.BAD_QTY = Convert.ToDecimal(intBAD_QTY.Text);
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();


                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");                    
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();
                    //Navigation.PushAsync(new MB010100Page());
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
