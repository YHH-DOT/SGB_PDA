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
    public partial class MB050120Page : BasePage
    {
        // 뷰모델 선언
        MB050120ViewModel viewModel;

        // 생성자
        public MB050120Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB050120ViewModel();

            // Picker 이벤트
            picUSER_CD.SelectedIndexChanged += PicUSER_CD_SelectedIndexChanged;
            intINP_BQTY.TextChanged += BQTY_Changed;
            BadType.IsVisible = false;
            BadType.SelectedIndexChanged += BadType_SelectedIndexChanged;
            Item_Cd.SelectedIndexChanged += Item_Cd_SelectedIndexChanged;
            Customer_Cd.SelectedIndexChanged += Customer_Cd_SelectedIndexChanged;


        }


        public MB050120Page(MB050100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB050120ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // Picker 이벤트
            picUSER_CD.SelectedIndexChanged += PicUSER_CD_SelectedIndexChanged;
            intINP_BQTY.TextChanged += BQTY_Changed;
            BadType.IsVisible = false;
            BadType.SelectedIndexChanged += BadType_SelectedIndexChanged;
            Item_Cd.SelectedIndexChanged += Item_Cd_SelectedIndexChanged;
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

        // 품목코드 팝업
        private void Item_Cd_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_ITEMCD = Item_Cd.SelectedItem as CODEHELP_CODE;
            item_CODE.Value = viewModel.Selected_ITEMCD.ID;
        }

        // 거래처코드 팝업
        private void Customer_Cd_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_CUSTOMER = Customer_Cd.SelectedItem as CODEHELP_CODE;
        }

        // 완료여부 팝업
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
                if (viewModel.Selected_ITEMCD.ID == null)
                {
                    Toast.ShortMessage("품목을선택하세요");
                    Item_Cd.Focus();
                    return;
                }
                if (viewModel.Selected_CUSTOMER.ID == null)
                {
                    Toast.ShortMessage("입고업체를 선택하세요");
                    Customer_Cd.Focus();
                    return;
                }

                if (intINP_GQTY.Text == null)
                {
                    Toast.ShortMessage("수량을 입력하세요");
                    intINP_GQTY.Focus();
                    return;
                }

                if (intprice.Text == null)
                {
                    Toast.ShortMessage("단가를 입력하세요");
                    intprice.Focus();
                    return;
                }


                viewModel.SelectedItem.POInDate = POInDate.Date.ToString("yyyy-MM-dd");

                viewModel.SelectedItem.QTY = Convert.ToDecimal(intINP_GQTY.Text) + Convert.ToDecimal(intINP_BQTY.Text);
                viewModel.SelectedItem.GQTY = Convert.ToDecimal(intINP_GQTY.Text);
                viewModel.SelectedItem.BQTY = Convert.ToDecimal(intINP_BQTY.Text);
                viewModel.SelectedItem.AMT = viewModel.SelectedItem.GQTY * Convert.ToDecimal(intprice.Text);
                viewModel.SelectedItem.PRICE = Convert.ToDecimal(intprice.Text);
                //viewModel.SelectedItem.VAT = viewModel.SelectedItem.AMT * 0.1m;
                viewModel.SelectedItem.VAT = Convert.ToInt32(viewModel.SelectedItem.AMT * 0.1m);

                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();
                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    //MessagingCenter.Send<App>((App)Application.Current, "RefreshPageLoadSales");


                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();
                    //Navigation.PushAsync(new MB050100Page());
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

        //창고코드 선택 이벤트
        //private void PicWACD_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        viewModel.Selected_WACD = picWACD.SelectedItem as CODEHELP_CODE;
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex.Message);
        //    }
        //}

        //창고코드 선택 이벤트
        //private void PicWACD_SelectedIndexChanged2(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        viewModel.Selected_WACD2 = picWACD2.SelectedItem as CODEHELP_CODE;
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex.Message);
        //    }
        //}

        //운송방법 선택 이벤트
        //private void PicTRANS_CD_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        viewModel.Selected_TRANS_CD = picTRANS_CD.SelectedItem as CODEHELP_CODE;
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex.Message);
        //    }
        //}
        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
