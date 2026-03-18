using FactPDA.Models;
using FactPDA.ViewModels;
using System;
using System.Collections.Generic;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace FactPDA.Views
{
    /// <summary>
    /// 방충방서 점검 등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 방충방서 점검 등록 메인
    public partial class MB180110Page : BasePage
    {
        // 뷰모델 선언
        MB180110ViewModel viewModel;
        

        // 생성자
        public MB180110Page()
        {
            InitializeComponent();
            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB180110ViewModel();

            // Picker 이벤트
            picUSER_CD.SelectedIndexChanged += PicUSER_CD_SelectedIndexChanged;
            Equi_Cd1.SelectedIndexChanged += Equi_Cd1_SelectedIndexChanged;
            Equi_Cd2.SelectedIndexChanged += Equi_Cd2_SelectedIndexChanged;
            Equi_Cd3.SelectedIndexChanged += Equi_Cd3_SelectedIndexChanged;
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

        // 비래해충 설비 팝업
        private void Equi_Cd1_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_EQUICD = Equi_Cd1.SelectedItem as CODEHELP_EQUI;
        }

        // 보행해충 설비 팝업
        private void Equi_Cd2_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_EQUICD2 = Equi_Cd2.SelectedItem as CODEHELP_EQUI;
        }

        // 설치류 설비 팝업
        private void Equi_Cd3_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_EQUICD3 = Equi_Cd3.SelectedItem as CODEHELP_EQUI;
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
        }

        // 검사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            DateTime dteWORK_DT = new DateTime(dteCHEK_DT.Date.Year, dteCHEK_DT.Date.Month, dteCHEK_DT.Date.Day);

            try
            {

                // 입력값 저장
                viewModel.SelectedItem.CHEK_DT = dteWORK_DT.ToString("yyyy-MM-dd");

                if (viewModel.Selected_USER_CD.US_ID == null)
                {
                    Toast.ShortMessage("담당자를 입력하세요");
                    picUSER_CD.Focus();
                    return;
                }

                if (viewModel.Selected_EQUICD.EquiNm != null)
                {
                    viewModel.SelectedItem.BUG1 = intBUG1.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG2 = intBUG2.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG3 = intBUG3.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG4 = intBUG4.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG5 = intBUG5.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG6 = intBUG6.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG7 = intBUG7.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG8 = intBUG8.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG9 = intBUG9.Text.GetIntNullToZero();
                    viewModel.SelectedItem.ALLBUG1 = (viewModel.SelectedItem.BUG1 + viewModel.SelectedItem.BUG2 + viewModel.SelectedItem.BUG3 + viewModel.SelectedItem.BUG4 + viewModel.SelectedItem.BUG5 + viewModel.SelectedItem.BUG6 + viewModel.SelectedItem.BUG7 + viewModel.SelectedItem.BUG8 + viewModel.SelectedItem.BUG9);
                }

                if(viewModel.Selected_EQUICD2.EquiNm != null)
                {
                    viewModel.SelectedItem.BUG10 = intBUG10.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG11 = intBUG11.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG12 = intBUG12.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG13 = intBUG13.Text.GetIntNullToZero();

                    viewModel.SelectedItem.ALLBUG2 = (viewModel.SelectedItem.BUG10 + viewModel.SelectedItem.BUG11 + viewModel.SelectedItem.BUG12 + viewModel.SelectedItem.BUG13);
                }

                if(viewModel.Selected_EQUICD3.EquiNm != null)
                {
                    viewModel.SelectedItem.BUG14 = intBUG14.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG15 = intBUG15.Text.GetIntNullToZero();
                    viewModel.SelectedItem.BUG16 = intBUG16.Text.GetIntNullToZero();

                    viewModel.SelectedItem.ALLBUG3 = (viewModel.SelectedItem.BUG14 + viewModel.SelectedItem.BUG15 + viewModel.SelectedItem.BUG16);
                }

                viewModel.SelectedItem.TRAP1 = rdoCHEK_TRAP1_O.IsToggled ? "1" : rdoCHEK_TRAP1_X.IsToggled ? "2" : "";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면  저장
                viewModel.SelectedItem.TRAP2 = rdoCHEK_TRAP2_O.IsToggled ? "1" : rdoCHEK_TRAP2_X.IsToggled ? "2" : "";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면  저장
                viewModel.SelectedItem.TRAP3 = rdoCHEK_TRAP3_O.IsToggled ? "1" : rdoCHEK_TRAP3_X.IsToggled ? "2" : "";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면  저장

                viewModel.SelectedItem.LIGHT = rdoCHEK_LIGHT_O.IsToggled ? "1" : rdoCHEK_LIGHT_X.IsToggled ? "2" : "";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면  저장

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    //Navigation.PushAsync(new MB180100Page());
                }
                else
                {
                    ShowErrBox(viewModel.ErrMESSAGE);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }
        
        protected void OnRadioButtonToggled(object sender, EventArgs e)
        {
            RadioButtonEx radioButtonEx = sender as RadioButtonEx;
        }

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}

