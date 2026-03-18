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
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace FactPDA.Views
{
    /// <summary>
    /// 생산실적등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 생산실적등록 메인
    public partial class MB060120Page : BasePage
    {
        // 뷰모델 선언
        MB060120ViewModel viewModel;
        // 생성자
        public MB060120Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB060120ViewModel();
            // Picker 이벤트
            picUSER_CD.SelectedIndexChanged += PicUSER_CD_SelectedIndexChanged;
            //intINP_GQTY.Text = viewModel.SelectedItemMaster.NQty.ToString();
            Customer_Cd.SelectedIndexChanged += Customer_Cd_SelectedIndexChanged;
            Item_Cd.SelectedIndexChanged += Item_Cd_SelectedIndexChanged;
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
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

        }

        // 품목코드 팝업
        private void Item_Cd_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_ITEMCD = Item_Cd.SelectedItem as CODEHELP_CODE;
            item_CODE.Value = viewModel.Selected_ITEMCD.ID;
        }

        //출하등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            //초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                // 입력데이터 검증
                if (intINP_QTY.Text == null)
                {
                    Toast.ShortMessage("수량을 입력하세요");
                    intINP_QTY.Focus();
                    return;
                }

                // 전달변수정리
                viewModel.SelectedItem.PayDt = PayDt.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.UseDt = UseDt.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.NQty = Convert.ToDecimal(intINP_QTY.Text);
                viewModel.SelectedItem.AMT = viewModel.SelectedItem.NQty * Convert.ToDecimal(intprice.Text);
                viewModel.SelectedItem.PRICE = Convert.ToDecimal(intprice.Text);
                viewModel.SelectedItem.VAT = Convert.ToInt32(viewModel.SelectedItem.AMT * 0.1m);

                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();

                // 저장
                viewModel.SaveItemsCommand.Execute(null);

                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();
                    Navigation.PushAsync(new MB060100Page());
                }
                else
                {
                    if (viewModel.Msg != "")
                    {
                        ShowErrBox(viewModel.Msg);
                        //txtLotNo.Focus();
                    }
                    else
                    {
                        ShowErrBox("처리중 에러가 발생했습니다.");
                        //txtLotNo.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }


        // 거래처코드 팝업
        private void Customer_Cd_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_CUSTOMER = Customer_Cd.SelectedItem as CODEHELP_CODE;
        }

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();
        }


    }
}
