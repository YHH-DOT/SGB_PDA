namespace FactPDA.Models
{
    /// <summary>
    /// 방충방서점검 마스터
    /// </summary>
    public class MB180100 : BaseModel
    {
        // 기본영역


        public string EDIR_STDT { get; set; } // 납기일자-시작
        public string EDIR_ENDT { get; set; } // 납기일자-종료

        public string DocNo { get; set; } // 납기일자-종료
        public string ChkDate { get; set; } // 납기일자-종료
        public string ChkUserNm { get; set; } // 납기일자-종료


    }
}

