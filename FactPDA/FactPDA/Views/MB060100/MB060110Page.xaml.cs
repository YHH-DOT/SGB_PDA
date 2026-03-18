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
    public partial class MB060110Page : BasePage
    {
        // 뷰모델 선언
        MB060110ViewModel viewModel;
        // 생성자
        public MB060110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB060110ViewModel();
        }

        public MB060110Page(MB060100 TransedItem)
        {
            InitializeComponent();
            //bool isload = false;
            // 뷰-뷰모델 바인딩
            viewModel = new MB060110ViewModel();
            //txtlotno.Completed += Txtlotno_Completed;
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // Picker 이벤트
            picUSER_CD.SelectedIndexChanged += PicUSER_CD_SelectedIndexChanged;
            intINP_GQTY.Text = viewModel.SelectedItemMaster.NQty.ToString();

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
                if (intINP_GQTY.Text == null)
                {
                    Toast.ShortMessage("수량을 입력하세요");
                    intINP_GQTY.Focus();
                    return;
                }

                // 전달변수정리
                viewModel.SelectedItem.PayDt = PayDt.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.UseDt = UseDt.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItemMaster.NQty = Convert.ToDecimal(intINP_GQTY.Text);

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

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();
        }


    }
}
