namespace FactPDA.Models
{
    /// <summary>
    /// 설비점검
    /// </summary>
    public class MB160100 : BaseModel
    {
        // 기본영역
        //public string CORP_CD { get; set; } // 회사코드
        public string DocNo { get; set; } // 점검번호
        public string CHEK_CLS { get; set; } // 점검구분
        //public string CHEK_CLS_NM { get; set; } //점검구분명
        public string InsertDt { get; set; } // 점검일자
        //public string CHEK_EMP_NO { get; set; } // 점검자
        public string TeamMemberNm { get; set; } // 점검자명
        public string EDIR_STDT { get; set; } // 납기일자-시작
        public string EDIR_ENDT { get; set; } // 납기일자-종료

    }
}

