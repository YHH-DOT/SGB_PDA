namespace FactPDA.Models
{
    /// <summary>
    /// 출고지시서조회
    /// </summary>
    public class MB060130 : BaseModel
    {
        // 추가영역
        public string EDIR_STDT { get; set; } // 납기일자-시작
        public string EDIR_ENDT { get; set; } // 납기일자-종료
        //public string EDIR_NO_SQ { get; set; } // 발주번호 + 순번 (조회용)
        //public string FIND_VEND_NM { get; set; } // 발주번호 + 순번 (조회용)
        //public decimal JAN { get; set; } // 미출고수량

        //public decimal  OUT_QTY { get; set; } // 출고수량

        //public string EIOB_DT { get; set; } // 전표일자

        // 기본영역
        public string AOrderNo { get; set; } // 수주번호
        public string ASeq { get; set; } // 수주번호
        public string OrderDt { get; set; } // 수주일자
        public string CustomerNm { get; set; } // 고객사명
        public string CustomerCd { get; set; } // 고객사코드
        public string ItemCd { get; set; } // 품번
        public string ItemNm { get; set; } // 품명
        public string Unit { get; set; } // 단위
        public string Size { get; set; } // 규격
        public decimal Qty { get; set; } // 수량
        public int Price { get; set; } // 단가
        public int VAT { get; set; } // 부가세
        public int Amt { get; set; } // 합계(부가세제외)
        public string ReqDelvDate { get; set; } // 납품구일자
        public decimal YQty { get; set; } // 출고예정수량
        public decimal NQty { get; set; } // 미출고수량
        public decimal DQty { get; set; } // 미출고수량
        public string DComYn { get; set; } // 완료여부
        public string PayDt { get; set; } // 완료여부

    }
}
